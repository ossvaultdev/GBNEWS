using System.Buffers.Binary;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;

namespace MCPSoftMaker.Core.Secure;

/// <summary>
/// A small TCP client and server that work over IPv4 and IPv6 at once, with an optional secure mode (TLS).
/// Messages are framed with a four-byte length, so a read returns one whole message. Everything here uses the
/// networking built into the platform; no outside package is needed. Dispose a connection, a server or the client
/// when it is finished.
/// </summary>
public static class TcpChannel
{
    /// <summary>The largest message accepted, to stop a peer from asking for all the memory. Change it if you must.</summary>
    public const int MaxMessageSize = 64 * 1024 * 1024;

    /// <summary>One open connection: send and receive whole messages.</summary>
    public sealed class Connection : IDisposable
    {
        private readonly TcpClient _client;
        private readonly Stream _stream;

        internal Connection(TcpClient client, Stream stream)
        {
            _client = client;
            _stream = stream;
        }

        /// <summary>The address of the other end.</summary>
        public EndPoint? RemoteEndPoint => _client.Client.RemoteEndPoint;

        /// <summary>True when the exchange is protected by TLS.</summary>
        public bool IsSecure => _stream is SslStream;

        /// <summary>Sends one whole message.</summary>
        public async Task SendAsync(ReadOnlyMemory<byte> message, CancellationToken cancellationToken = default)
        {
            if (message.Length > MaxMessageSize) throw new ArgumentException($"A message is limited to {MaxMessageSize} bytes.", nameof(message));
            var header = new byte[4];
            BinaryPrimitives.WriteInt32BigEndian(header, message.Length);
            await _stream.WriteAsync(header, cancellationToken).ConfigureAwait(false);
            await _stream.WriteAsync(message, cancellationToken).ConfigureAwait(false);
            await _stream.FlushAsync(cancellationToken).ConfigureAwait(false);
        }

        /// <summary>Receives one whole message, or nothing when the other end has closed.</summary>
        public async Task<byte[]?> ReceiveAsync(CancellationToken cancellationToken = default)
        {
            var header = new byte[4];
            if (!await ReadExactlyAsync(header, cancellationToken).ConfigureAwait(false)) return null;
            var length = BinaryPrimitives.ReadInt32BigEndian(header);
            if (length < 0 || length > MaxMessageSize) throw new InvalidOperationException($"The announced length {length} is not between 0 and {MaxMessageSize}.");
            var message = new byte[length];
            if (length > 0 && !await ReadExactlyAsync(message, cancellationToken).ConfigureAwait(false))
                throw new EndOfStreamException("The connection closed in the middle of a message.");
            return message;
        }

        private async Task<bool> ReadExactlyAsync(Memory<byte> buffer, CancellationToken cancellationToken)
        {
            var read = 0;
            while (read < buffer.Length)
            {
                var count = await _stream.ReadAsync(buffer[read..], cancellationToken).ConfigureAwait(false);
                if (count == 0) return read != 0 ? throw new EndOfStreamException("The connection closed in the middle of a message.") : false;
                read += count;
            }
            return true;
        }

        public void Dispose()
        {
            _stream.Dispose();
            _client.Dispose();
        }
    }

    /// <summary>Connects to a server by host name or address, over IPv4 or IPv6. With a server name, the link is secured with TLS.</summary>
    /// <param name="serverName">The name on the server's certificate. When set, the connection uses TLS.</param>
    public static async Task<Connection> ConnectAsync(string host, int port, string? serverName = null, CancellationToken cancellationToken = default)
    {
        var client = new TcpClient();
        try
        {
            await client.ConnectAsync(host, port, cancellationToken).ConfigureAwait(false);
            Stream stream = client.GetStream();
            if (serverName is not null)
            {
                var secure = new SslStream(stream, leaveInnerStreamOpen: false);
                await secure.AuthenticateAsClientAsync(serverName).ConfigureAwait(false);
                stream = secure;
            }
            return new Connection(client, stream);
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    /// <summary>A server that accepts connections over IPv4 and IPv6 at once.</summary>
    public sealed class Server : IDisposable
    {
        private readonly TcpListener _listener;
        private readonly X509Certificate2? _certificate;

        private Server(TcpListener listener, X509Certificate2? certificate)
        {
            _listener = listener;
            _certificate = certificate;
        }

        /// <summary>The port the server listens on, useful when it was asked to choose one (port 0).</summary>
        public int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;

        /// <summary>Waits for the next connection. When a certificate was given, the TLS handshake is done here.</summary>
        public async Task<Connection> AcceptAsync(CancellationToken cancellationToken = default)
        {
            var client = await _listener.AcceptTcpClientAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                Stream stream = client.GetStream();
                if (_certificate is not null)
                {
                    var secure = new SslStream(stream, leaveInnerStreamOpen: false);
                    await secure.AuthenticateAsServerAsync(_certificate).ConfigureAwait(false);
                    stream = secure;
                }
                return new Connection(client, stream);
            }
            catch
            {
                client.Dispose();
                throw;
            }
        }

        public void Dispose()
        {
            _listener.Dispose();
            _certificate?.Dispose();
        }

        internal static Server Start(int port, X509Certificate2? certificate)
        {
            // An IPv6 socket in dual mode also answers IPv4 clients, so one server serves both.
            var listener = new TcpListener(IPAddress.IPv6Any, port);
            listener.Server.DualMode = true;
            listener.Start();
            return new Server(listener, certificate);
        }
    }

    /// <summary>Opens a plain server on the port (0 lets the system choose one).</summary>
    public static Server Listen(int port) => Server.Start(port, null);

    /// <summary>Opens a secure (TLS) server on the port, with the certificate that proves its identity.</summary>
    public static Server ListenSecure(int port, X509Certificate2 certificate) => Server.Start(port, certificate);
}

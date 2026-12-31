using System.Buffers.Binary;
using OmniAI.Core.Localization;

namespace OmniAI.Core.Audio;

/// <summary>
/// Reads the WAV files of the usual recorders and prepares the sound for Whisper,
/// which only understands one channel at 16 kHz.
/// </summary>
public sealed class WaveFile
{
    public const int WhisperSampleRate = 16000;

    private readonly long _dataStart;
    private readonly long _dataLength;
    private readonly string _path;
    private readonly bool _isFloat;

    private WaveFile(string path, int channels, int sampleRate, int bits, bool isFloat, long dataStart, long dataLength)
    {
        (_path, Channels, SampleRate, BitsPerSample, _isFloat, _dataStart, _dataLength) =
            (path, channels, sampleRate, bits, isFloat, dataStart, dataLength);
    }

    public int Channels { get; }

    public int SampleRate { get; }

    public int BitsPerSample { get; }

    private int FrameSize => Channels * BitsPerSample / 8;

    public TimeSpan Duration => TimeSpan.FromSeconds((double)(_dataLength / FrameSize) / SampleRate);

    public static WaveFile Open(string path)
    {
        using var stream = File.OpenRead(path);
        Span<byte> header = stackalloc byte[12];
        if (stream.ReadAtLeast(header, 12, throwOnEndOfStream: false) < 12
            || !header[..4].SequenceEqual("RIFF"u8)
            || !header[8..].SequenceEqual("WAVE"u8))
        {
            throw Unsupported();
        }

        int channels = 0, sampleRate = 0, bits = 0, format = 0;
        Span<byte> chunk = stackalloc byte[8];
        while (stream.ReadAtLeast(chunk, 8, throwOnEndOfStream: false) == 8)
        {
            long length = BinaryPrimitives.ReadUInt32LittleEndian(chunk[4..]);
            var next = stream.Position + length + (length & 1);
            if (chunk[..4].SequenceEqual("fmt "u8) && length >= 16)
            {
                var details = new byte[Math.Min(length, 40)];
                stream.ReadExactly(details);
                format = BinaryPrimitives.ReadUInt16LittleEndian(details);
                channels = BinaryPrimitives.ReadUInt16LittleEndian(details.AsSpan(2));
                sampleRate = BinaryPrimitives.ReadInt32LittleEndian(details.AsSpan(4));
                bits = BinaryPrimitives.ReadUInt16LittleEndian(details.AsSpan(14));
                if (format == 0xFFFE && details.Length >= 26)
                {
                    // The extensible header keeps the real format further.
                    format = BinaryPrimitives.ReadUInt16LittleEndian(details.AsSpan(24));
                }
            }
            else if (chunk[..4].SequenceEqual("data"u8))
            {
                var isFloat = format == 3 && bits == 32;
                if (channels is < 1 or > 32
                    || sampleRate is < 1000 or > 768000
                    || !(isFloat || (format == 1 && bits is 8 or 16 or 24 or 32)))
                {
                    throw Unsupported();
                }

                // A recorder that was interrupted leaves a wrong length.
                return new WaveFile(
                    path, channels, sampleRate, bits, isFloat, stream.Position,
                    Math.Min(length, stream.Length - stream.Position));
            }

            if (next >= stream.Length)
            {
                break;
            }

            stream.Position = next;
        }

        throw Unsupported();
    }

    /// <summary>The sound with one channel, at 16 kHz, between -1 and 1.</summary>
    public float[] ReadForWhisper(CancellationToken cancellationToken = default)
    {
        var frames = _dataLength / FrameSize;
        var ratio = (double)SampleRate / WhisperSampleRate;
        var result = new float[(int)Math.Min(Array.MaxLength, frames / ratio)];
        using var stream = File.OpenRead(_path);
        stream.Position = _dataStart;
        var buffer = new byte[FrameSize * 16384];
        long frame = 0;
        var target = 0;
        var previous = 0f;
        double sum = 0;
        var count = 0;
        int read;
        while (target < result.Length
               && (read = stream.ReadAtLeast(buffer, buffer.Length, throwOnEndOfStream: false)) >= FrameSize)
        {
            cancellationToken.ThrowIfCancellationRequested();
            for (var offset = 0; offset + FrameSize <= read && target < result.Length; offset += FrameSize, frame++)
            {
                var value = 0f;
                for (var channel = 0; channel < Channels; channel++)
                {
                    value += Sample(buffer.AsSpan(offset + channel * BitsPerSample / 8));
                }

                value /= Channels;
                if (ratio > 1)
                {
                    // The mean of the samples that share a place also removes most of the high frequencies.
                    sum += value;
                    count++;
                    if (frame + 1 >= (target + 1) * ratio)
                    {
                        result[target++] = (float)(sum / count);
                        (sum, count) = (0, 0);
                    }
                }
                else
                {
                    while (target < result.Length && target * ratio <= frame)
                    {
                        var part = (float)(target * ratio - (frame - 1));
                        result[target++] = frame == 0 ? value : previous + (value - previous) * part;
                    }

                    previous = value;
                }
            }
        }

        return result;
    }

    private float Sample(ReadOnlySpan<byte> bytes) => BitsPerSample switch
    {
        8 => (bytes[0] - 128) / 128f,
        16 => BinaryPrimitives.ReadInt16LittleEndian(bytes) / 32768f,
        24 => ((bytes[0] << 8 | bytes[1] << 16 | bytes[2] << 24) >> 8) / 8388608f,
        _ => _isFloat
            ? BinaryPrimitives.ReadSingleLittleEndian(bytes)
            : BinaryPrimitives.ReadInt32LittleEndian(bytes) / 2147483648f
    };

    private static InvalidDataException Unsupported() =>
        new(UiText.T("This file is not a WAV recording that the program can read (PCM or 32-bit float)."));
}

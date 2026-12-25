"""Checks a program installed by install.sh: its MCP server answers, then its window opens and a second start gives way to it."""
import json
import os
import subprocess
import sys
import tempfile
import time

home = os.path.expanduser("~")
start = home + ("/Applications/MCPSoftMaker.app/Contents/MacOS/start" if sys.platform == "darwin" else "/.local/bin/mcpsoftmaker")
# As when it is started from its icon: without the folders of the terminal, nor the variable of .NET.
environment = {"HOME": home, "PATH": "/usr/bin:/bin", "MCPSOFTMAKER_DB": tempfile.mkdtemp() + "/softmaker.db"}

server = subprocess.Popen([start, "--mcp"], env=environment, stdin=subprocess.PIPE, stdout=subprocess.PIPE, text=True)


def ask(number, method, parameters):
    server.stdin.write(json.dumps({"jsonrpc": "2.0", "id": number, "method": method, "params": parameters}) + "\n")
    server.stdin.flush()
    answer = json.loads(server.stdout.readline())
    assert answer["id"] == number, answer
    return answer["result"]


ask(1, "initialize", {"protocolVersion": "2025-06-18", "capabilities": {}, "clientInfo": {"name": "check", "version": "1"}})
server.stdin.write('{"jsonrpc": "2.0", "method": "notifications/initialized"}\n')
tools = [tool["name"] for tool in ask(2, "tools/list", {})["tools"]]
assert "create_project" in tools, tools
options = ask(3, "tools/call", {"name": "list_options", "arguments": {}})["content"][0]["text"]
assert "rust" in options, options
server.stdin.close()
assert server.wait(20) == 0
print(f"The MCP server answers: {len(tools)} tools.")

command = [start]
if sys.platform != "darwin":
    display = subprocess.Popen(["Xvfb", ":77", "-screen", "0", "1600x1000x24"])
    environment["DISPLAY"] = ":77"
    time.sleep(2)
window = subprocess.Popen(command, env=environment)
time.sleep(12)
assert window.poll() is None, f"The window closed with the code {window.returncode}."
assert subprocess.run(command, env=environment, timeout=30).returncode == 0
assert window.poll() is None
window.terminate()
window.wait(20)
if sys.platform != "darwin":
    display.terminate()
print("The window opens, once.")

---
description: Opens MCPSoftMaker, or processes the requests left in it with "/softmaker work"
argument-hint: "[work]"
---

Argument: "$ARGUMENTS"

- Without an argument, open the interface with the `open_interface` tool of the `softmaker` MCP server and confirm in one sentence.
- With `work`, take each request with `get_next_request`, do the work in its project folder, build and test it, then call
  `complete_request`. Continue until no request is waiting.

If the `softmaker` server is missing, tell the user to run
`dotnet build MCPSoftMaker/src/MCPSoftMaker -c Release`, then to restart Claude Code and approve the server.

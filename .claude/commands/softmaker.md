---
description: Opens MCPSoftMaker, or processes the requests left in it with "/softmaker work"
argument-hint: "[work]"
---

Argument: "$ARGUMENTS"

- Without an argument, open the interface with the `open_interface` tool of the `softmaker` MCP server and confirm in one sentence.
- With `work`, take each request with `get_next_request`, do the work in its project folder, build and test it, then call
  `complete_request`. Continue until no request is waiting.

If the `softmaker` server is missing, tell the user to connect the installed program to Claude Code, as in chapter 2.5 of
`MCPSoftMaker/Documents/UserGuide.md`, then to restart Claude Code.

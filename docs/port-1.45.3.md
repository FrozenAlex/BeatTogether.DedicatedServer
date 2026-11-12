## Published branch status — 12 November 2026

This `1.45.3` branch targets Beat Saber **1.45.3_30054**. PC and Quest have
been tested together on the updated LAN UnifiedServer: both join a lobby,
start a Standard custom song, and show the failed screen. The user also tested
Quest MultiplayerExtensions. Full-song completion, late joins, reconnects and
all per-player options are not individually verified.

Runtime fixes include PC menu activation, Quest network configuration setup,
Quest platform identity injection, nonvirtual beatmap-view base calls, dedicated
server state flags, and a results window when all players fail. Validation passed:
19 dedicated-server tests, 10 HTTP tests, 7 PC tests, PC hook/signature audits,
Quest ARM64 builds, QMOD checks, and installed-library hash/load checks.

The PC BSML, SiraUtil and SongCore dependency ports are intentionally **not
published** with these branches. Reproducing the PC test requires compatible
versions of those dependencies. Quest's core pack is likewise separate; use the
versions declared by each QMOD/QPM manifest. Public BeatTogether service and
external credential verification were not validated: the LAN server disabled
authentication for the test. No general production-readiness claim is made.

The notes below preserve the port investigation/build history. Statements there
about pending tests or uncommitted changes describe earlier stages; the verified
scope above is current. The combined repository/build guide is available at
https://github.com/FrozenAlex/BeatTogether.UnifiedServer/blob/1.45.3/docs/crossplay-1.45.3.md.

---

# Beat Saber 1.45.3 server port

Base: `dev-1.42.0` at `754a67c86debb617748a3a228552092742e319eb`.

This branch implements the inspected Quest `1.45.3_30054` wire schema. It accepts
the compatibility identifier `A31AF687`; older/mismatched layouts are rejected
before a player is registered. It does not implement mixed-version translation.
The transport protocol number is still 9, so that number alone is insufficient.

Changes:

- GameLift connection requests read/write the appended compatibility string.
- All player announcements, including the server peer and late joins, include it.
- Identity game data writes avatars followed by the active-hand byte and restores
  both from the latest cached player state when another player joins.
- Outer message 12 dispatches avatar subtype 0 and controller subtype 1.
- Controller updates are cached by their handler and forwarded by the existing
  routing path. Avatar updates now reach their existing handler through subtype 0.
- Failed pending-session validation no longer leaves a registered ghost player.

Build and verification:

```sh
dotnet build BeatTogether.DedicatedServer.sln -c Release
dotnet test BeatTogether.DedicatedServer.Tests -c Release
```

Tests cover manually authored byte fixtures, registry framing, variable-size
encryption arrays, incompatible/truncated requests, missing pending sessions,
and the real join/late-join announcement flow with a mocked transport dispatcher.
Fixtures follow the inspected native serializer order; they are not packet captures.

Deployment also requires a compatible authenticated master-server request path
and a Quest client port. Restrict master matchmaking/version routing to the
supported clients. Do not advertise compatibility with other PC/Quest versions
until their schemas and interoperability have been checked. No live server or
headset test has been performed at this stage.

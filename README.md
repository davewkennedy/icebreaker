# IceBreaker (2008 capstone, revived in 2026)

IceBreaker is a 3D action game that a small team of us built in 2008 as
our college capstone project, using Microsoft XNA 2.0. It was inspired by
the 1995 game of the same name: you steer a ship around a grid of
pyramids, break them, and avoid the "seekers" that chase you.

In 2026 I got it running again on modern Windows with the help of an AI
coding agent (Claude Code). You can read the story, and see it in action,
here: https://davidwkennedy.com/blog/icebreaker/

## What's in this repo

The history is split in two on purpose, so it's clear what was ours in
2008 and what the AI did in 2026:

1. **Original 2008 source** (`original/`): the team's code and content as
   submitted, byte-identical to the archive, except for two files
   that weren't ours to share (see below).
2. **The 2026 port** (`port/`, `tools/`): the same game moved to MonoGame
   3.8 on .NET 10, plus fixes for modern hardware and a new set of levels.
   This work was done by Claude Code under my direction.

### Left out of the original

- `LEVEL.GRD`, the level set from the 1995 game. It isn't our work, so
  it isn't shared here. The port uses a new, original level set instead
  (`tools/levels/capstone-levels.txt`).
- `IceCaps.ttf`, a third-party font. The game only uses bitmaps rendered
  from it, and those are included.

## Building and running the port

Windows only (it uses MonoGame's DirectX backend). You need the .NET 10
SDK.

    cd port
    dotnet tool restore
    dotnet build Capstone.sln
    dotnet run --project Game

There's no sound; the 2008 game never had any.

## Credits

The 2008 game was a team effort, and one teammate carried more of it than
anyone. If you were on that team and want your name here (or a link to
your own page), please get in touch and I'll add it.

## Rights

There's no open-source license here. The 2008 code belongs to the whole
team, and I can't grant rights on everyone's behalf. It's shared so
people can read it and see how it was made, not for reuse. All rights
reserved by the original authors.

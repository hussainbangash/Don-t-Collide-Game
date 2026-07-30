# Don't Collide

A small Unity game: a ball rolls forward down a corridor and has to get past
walls closing in from the sides. Touching a wall ends the run and sends you back
to the start of the level. Clearing all five levels finishes the game, and you
can then quit or restart.

Built in Unity with gameplay scripted in C#, so it builds for Windows, macOS,
Linux, and Android from the same project.

> An early university project (2017), kept here as-is. It predates the rest of
> the work on this account and is not representative of it.

## The scripts

| Script | Role |
|---|---|
| [`Playercontroller.cs`](Scripts/Playercontroller.cs) | Ball movement, input, and collision handling |
| [`Camerafollow.cs`](Scripts/Camerafollow.cs) | Keeps the camera tracking the ball |
| [`Play.cs`](Scripts/Play.cs) | Starts a run from the menu |
| [`Homescreen.cs`](Scripts/Homescreen.cs) | Title screen |
| [`Levelwon.cs`](Scripts/Levelwon.cs) | Level-complete flow and progression |
| [`Gameover.cs`](Scripts/Gameover.cs) | Collision / restart flow |

Only the gameplay scripts are in this repository - the Unity scenes, prefabs,
and assets are not included, so it is source to read rather than a project to
open and run.

### A note on the file layout

The scripts were originally committed as `.ipynb` files, because they were
exported through Jupyter. Those files are still here for history, but each one
is really a C# source file, so the code is also checked in under
[`Scripts/`](Scripts/) with the correct extension. A `.gitattributes` marks the
notebooks as documentation, so the repository is reported as C# rather than
Jupyter Notebook.

## Credits

Built with Syed Hussain Ibne Hassan Raza, for a course taught by Ammar Ajmal.

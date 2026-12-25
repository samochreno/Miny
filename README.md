# Miny

Neon Minesweeper. Tiles grow in row by row, numbers glow through a dark blue board, and one wrong click folds the whole thing into a magenta "YOU LOST".

![Losing a round and starting again](docs/media/loss.webp)

**Unity 2021.1.7f1 · C# · September 2021** · [Download for Windows](../../releases/tag/windows-build)

## About

*Míny* is Slovak for mines. The rules are the classic ones, so the work went into how the board moves: every tile overshoots its size and settles, rows arrive in waves, and the result card opens and closes with its own animation. Your first click is always safe.

| | |
|---|---|
| ![A finished Beginner board](docs/media/win.webp) | ![Intermediate board](docs/media/intermediate.jpg) |
| Winning on Beginner (9×9, 10 mines) | Intermediate (16×16, 40 mines) |

## Controls

| Input | Action |
|---|---|
| Left click | Reveal a tile |
| Right click | Place or remove a flag |
| <kbd>F11</kbd> | Fullscreen |

To win, reveal every safe tile and flag every mine.

## Videos

GitHub can't play larger videos in the browser. Open one and choose **View raw** to download it.

| Video | Length | What it shows |
|---|---|---|
| [Loss and retry](docs/videos/01-beginner-loss-and-retry.mp4) | 0:29 | Menu, flags, a mine and a new board |
| [A full win](docs/videos/02-beginner-win.mp4) | 0:42 | A complete Beginner board, played by a small helper program |
| [Intermediate](docs/videos/03-intermediate.mp4) | 0:25 | The larger board |
| [Unity editor tour](docs/videos/04-unity-tour.mp4) | 1:44 | Scene, prefabs, animations and bloom |
| [Code tour](docs/videos/05-code-tour.mp4) | 1:05 | From a click to a revealed area |

## Artwork

| | |
|---|---|
| ![Tiles](docs/media/concepts/tiles.png) | ![Result card](docs/media/concepts/result-card.png) |
| Tiles, before the glow is added | Result card |
| ![Animator](docs/media/unity-animator.jpg) | ![Bloom settings](docs/media/unity-bloom.jpg) |
| Menu animations in Unity | Bloom gives the game its neon look |

## Code worth a look

- [`GameScript.cs`](Project/Assets/Scripts/GameScript.cs#L81-L154): opening an empty tile spreads to its neighbours.
- [`GameScript.cs`](Project/Assets/Scripts/GameScript.cs#L302-L356): rows animate in, then the first click places the mines.
- [`PolickoSpawnAnimation.cs`](Project/Assets/Scripts/PolickoSpawnAnimation.cs#L21-L60): the overshoot on each tile. *Políčko* means a small square.

<details>
<summary><b>How it fits together</b></summary>

```mermaid
flowchart TB
    Scene["SampleScene / GameManager object"]
    Menus["Play, difficulty and result buttons"]
    Input["EventSystem → ClickablePolicko"]
    Round["GameScript: round state and input"]
    Cells["Cell grid: mine, flag and reveal state"]
    Counts["visualGrid: nearby mine counts"]
    Tiles["Policko grid: Images and tile animations"]
    HUD["TextMesh Pro: clock, flags, result"]
    Animators["Menu, BG and WinBox animators"]
    Camera["Camera-space canvas and post-processing"]
    Audio["AudioManager: click1 and click2 AudioSources"]
    Window["GameManager: F11 and screen resolution"]

    Scene --> Round
    Scene --> Audio
    Scene --> Window
    Menus -->|difficulty, retry or menu| Round
    Input -->|button and grid coordinate| Round
    Round -->|place mines, flag or reveal| Cells
    Cells -->|count nearby mines| Counts
    Counts -->|flood through zeroes| Round
    Cells -->|choose covered, flag or mine sprite| Tiles
    Counts -->|choose revealed number sprite| Tiles
    Round -->|stage row growth or shrink| Tiles
    Round -->|write time, flags and result| HUD
    Round -->|trigger view transitions| Animators
    Round -->|set startup focus distance| Camera
    Menus -->|ButtonSound| Audio
    Input -->|eligible click| Audio
```

</details>

## Open the project

1. Clone with [Git LFS](https://git-lfs.com) installed.
2. Open the `Project` folder in Unity **2021.1.7f1**.
3. Open `Assets/Scenes/SampleScene.unity` and press Play.

<sub>Restored from a dated 2021 backup. See [project history](docs/HISTORY.md).</sub>

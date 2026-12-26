# Pinnable

> This branch is the version that plays on [oliverneal.dev/pinnable.html](https://oliverneal.dev/pinnable.html), by mouse or by touch. The game as released on itch.io is on `main`.

Catch the marbles, dodge the pins, and see how long you last.

**[Play in your browser](https://olivernealdev.itch.io/pinnable)** · [Read more on my site](https://oliverneal.dev/pinnable.html)

<picture><source media="(prefers-reduced-motion: reduce)" srcset=".github/media/pinnable.webp"><source type="image/avif" srcset=".github/media/pinnable.avif"><img src=".github/media/pinnable.webp" width="846" alt="Pinnable being played: a one-eyed bucket on a wheel catching marbles under three moving rows of pins"></picture>

Made alone in Unity and released in March 2024. The bucket follows your mouse.

## How it works

**Every new hazard gets an entrance.** Each pin picks its own kind from a weighted draw. A hazard stays out of the draw until you’ve lasted long enough, then turns up more often the more you score. The first time one is allowed in, its weight jumps so high that it’s all but certain to come next.

**Hazards with habits.** A homing pin waits until a marble knocks it, then turns to face you and speeds up. A drill drops when a marble hits it, or when you stay underneath too long.

## Code to start with

- [How a pin picks its kind](Assets/Scripts/Pin/PinScript.cs#L200-L299) in `PinScript.cs`
- [How a homing pin and a drill attack](Assets/Scripts/Pin/PinScript.cs#L133-L189) in `PinScript.cs`

## What I’d change

Every hazard repeats the same block with its own numbers typed in. One table, with an unlock time and a score step for each, would replace all the copies.

## Opening it

Unity 2022.3 (2022.3.10f1). Start from `Assets/Scenes/InitialiserScene.unity`. The licence is [MIT](LICENSE).

Made by [Oliver Neal](https://oliverneal.dev).

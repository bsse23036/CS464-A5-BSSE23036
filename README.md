# CS464 Assignment 05 - Mustafa Fawwaz - BSSE23036

**Video (90-180 s):** https://drive.google.com/file/d/1OG0wjeJOSywc0PlCt_IM89OqPZCRKqo7/view?usp=sharing

<p>
<img src="Docs/level-01.png" width="320" alt="Level 1 in its own light">
<img src="Docs/level-04.png" width="320" alt="Level 4 in its own light">
<img src="Docs/profiler.png" width="240" alt="FrameStats on the HUD of a build">
</p>

## The lights

| Level    | Mood                      | Sun - intensity | Ambient | Fog - density   | Lamps - range | Lamp mode | Why                                                                                                         |
| -------- | ------------------------- | --------------- | ------- | --------------- | ------------- | --------- | ----------------------------------------------------------------------------------------------------------- |
| Menu (0) | a room with the lights on | #FFFFFF - 0.60  | #4A5568 | none            | -             | -         | Neutral, even illumination keeps UI typography and menu previews readable without shadow overhead           |
| 1        | morning                   | #FFF3D6 - 1.10  | #7A8FA6 | #C9D8E8 - 0.002 | 1 - 6 m       | baked     | Warm low-angle sunlight and baked shadows establish clear courtyard sightlines at minimal draw cost         |
| 2        | afternoon                 | #FFE4B5 - 0.95  | #6E7F91 | #B8C4D0 - 0.005 | 2 - 5, 4 m    | mixed     | Slightly cooler sun and mixed local accent lamps separate terrace elevations without realtime shadow spikes |
| 3        | night fire                | #3B4D7A - 0.28  | #1E2638 | #161D2E - 0.012 | 1 - 9 m       | realtime  | Dim moonlight makes the warm realtime campfire point light act as a natural landmark for the arc wave       |
| 4        | ice cavern                | #AEE2FF - 0.55  | #3A546E | #7BA7C7 - 0.018 | 1 - 7 m       | baked     | Cool cyan lighting and denser fog emphasize vertical climb depth while baked bounce keeps ledges readable   |
| 5        | the storm                 | #526173 - 0.50  | #252E3A | #3A4452 - 0.025 | 1 - 12 m      | realtime  | Heavy overcast fog and a wide realtime beacon light heighten tension across the final S-curve platform      |

## The door

|                     | Value                                                                                                           | Why                                                                                                             |
| ------------------- | --------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------- |
| Clips - swing       | DoorClosed, DoorOpen, DoorClose - 1.0 s - 90°                                                                   | Separate open and close clips let each swing use distinct easing and audio/collider events                      |
| The curve           | Ease with overshoot on `DoorHinge`: 0° at 0.0 s, -18° at 0.20 s, peak -102° at 0.70 s, settles at -90° at 1.0 s | Slight overshoot past -90° gives the heavy door physical weight instead of a robotic linear stop                |
| Close delay - range | Immediate on `OnTriggerExit` - 4 × 4 × 6 m BoxCollider                                                          | Trigger zone spans both sides of the threshold so the door stays open until the player clears the leaf          |
| Blend - exit time   | 0.05 s - `Has Exit Time` unchecked                                                                              | Instant trigger transitions allow `DoorClose` to interrupt into `DoorOpen` cleanly if the player steps back     |
| Animation Events    | `DoorOpen` 0.033 s `OnDoorOpenStart`, 0.75 s `OnDoorOpened` - `DoorClose` 0.083 s `OnDoorCloseStart`            | Syncs 3D `AudioSource.PlayOneShot` and toggles `doorLeafCollider.enabled` only once the leaf clears the doorway |

## The pickup

| Spin - bob                                                   | Phase across a row                                   | Pooled                                                             | Why                                                                                                                                                      |
| ------------------------------------------------------------ | ---------------------------------------------------- | ------------------------------------------------------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 120° a second - 0.22 m amplitude at 2.6 rad/s (~0.41 bobs/s) | `bobPhase` 0.0, 0.75, 1.5, 2.25, 3.0, 3.75 (radians) | Pooled via `CoinPool` (12 prewarmed, `SetActive(false)` on pickup) | Single `Coin.cs` drives an arithmetic sine-wave ripple across `Line`, `Arc`, and `SCurve` spawners with zero runtime `Destroy`/`Instantiate` allocations |

## The frame, in a development build

| Reading               | Before                                               | After                                    | Cause                                                                                                                                              |
| --------------------- | ---------------------------------------------------- | ---------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------- |
| Average frame         | 36.5 ms (27.4 FPS; 9.5 ms render thread)             | 32.7 ms (30.5 FPS; 5.5 ms render thread) | Static Batching on `Level0X_Environment` cut render thread time by 42% even with more visible geometry (`14.7k` vs `10.9k` tris)                   |
| Worst frame           | 39.4 ms (25.4 FPS)                                   | 32.7 ms (30.5 FPS)                       | Unbatched static meshes + live Profiler/Editor overhead on initial level load; resolved via Static Batching and prewarmed `CoinPool`               |
| Batches               | 121 (`Saved by batching: 0`)                         | 103 (`Saved by batching: 81-83`)         | `Level0X_Environment` Static Batching + SRP Batcher across 3 shared materials (`Mat_CourtyardStone`, `Mat_ShadowWall`, `Mat_GoalTrim`)             |
| GC Allocated In Frame | ~1.2 KB (per `Instantiate` / `Destroy` pickup event) | 0 B                                      | `CoinPool` prewarms 12 coins in `Awake()` and recycles them via `gameObject.SetActive(false)` (verified flat `GarbageCollector` track in Profiler) |

## Answers

1. **Which mode my sun and one lamp use, and what that costs me:** My directional sun uses **Mixed** lighting (`Realtime Direct` + `Baked Indirect`) so the player and dynamic `EntranceDoor` cast crisp realtime shadows while static courtyard walls receive baked bounce light, whereas my Level 3 campfire lamp uses **Realtime** mode to cast flickering point illumination onto the nearby coin arc-costing extra per-pixel lighting passes and shadow-map rendering within its 9 m range compared to baked lamps.
2. **What my Animator Controller's parameter does, and why the swing is not in the script:** `AnimatedDoor.cs` uses two Trigger parameters (`Open` and `Close`, hashed via `Animator.StringToHash`) to switch states in `EntranceDoor.controller` when the player enters or exits the doorway trigger; keeping the rotation keyframes inside `DoorOpen.anim` and `DoorClose.anim` instead of `Update()` lets us author nonlinear overshoot curves visually and fire frame-accurate `AnimationEvents` (`OnDoorOpenStart`, `OnDoorOpened`, `OnDoorCloseStart`) without polling timers in C#.
3. **What allocated in my Update, and what the fix was:** Originally, spawning coin waves dynamically and calling `Destroy(gameObject)` on pickup (plus any per-frame string/component lookups) caused `GC.Alloc` spikes when coins were collected or waves respawned; replacing `Destroy` with `gameObject.SetActive(false)` inside `Coin.cs`, prewarming 12 instances in `CoinPool.Awake()`, and caching hashed Animator IDs (`Animator.StringToHash`) reduced per-frame gameplay allocations to `0 B`.
4. **My worst frame before the fix: what it was, what caused it, what it became:** Before batching and pooling, my worst frame spiked to **39.4 ms (25.4 FPS)** with **121 batches (`Saved by batching: 0`)** and a **9.5 ms** render thread because unbatched static environment meshes issued separate draw calls (`115` shadow casters) and runtime coin instantiation allocated memory on the main thread; enabling Static Batching on `Level0X_Environment` (`Saved by batching: 81-83`), consolidating onto three shared URP materials, and prewarming `CoinPool` dropped batches to **103**, cut the render thread to **5.5 ms**, and stabilized frame time at **32.7 ms (30.5 FPS)**.
5. **What I cut, and why (Part D):** I intentionally cut separate per-bus SFX and Ambient UI sliders in the Pause Menu (keeping a single HUD `Music` volume slider while balancing `SFX`, `Music`, and `Ambient` bus attenuation directly on `MainMixer`) so I could focus polish time on the 2-second `IntroRevealCamera` smooth handoff to `CameraFollow`, 3D spatial audio falloff on `EntranceDoor`, and Light Probe baking across all five levels.

## Credits

- **Sound Effects (`Digital Audio`, `Interface Sounds`, `Sci-Fi Sounds`, `Impact Sounds`)** - Kenney - https://kenney.nl/assets - CC0 1.0 (Public Domain)
- **Basic Platformer music** - Vircon32 (Carra), composed by Sebastian F. (`@fraynvgm`) - https://opengameart.org - CC-BY 4.0

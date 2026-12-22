# SpriteSheet Online — Atlas Loaders (Unity, Godot 4 & Phaser 3)

**English** | [🇯🇵 日本語 (README.ja.md)](./README.ja.md) | [🇰🇷 한국어 (README.ko.md)](./README.ko.md)

Drop-in loader scripts and CC0 sample 32-bit transparent RGBA PNG sprite sheets for **[SpriteSheet Online](https://spritesheetonline.com/?utm_source=github.com)**.

- **Online AI Sprite Sheet Maker**: [https://spritesheetonline.com/?utm_source=github.com](https://spritesheetonline.com/?utm_source=github.com)
- **Free GIF to Sprite Sheet Converter** *(browser-local GIF89a, preserves per-frame `durationMs`, JSON Atlas & CSS `steps()`)*: [https://spritesheetonline.com/gif-to-sprite-sheet?utm_source=github.com](https://spritesheetonline.com/gif-to-sprite-sheet?utm_source=github.com)
- **Free Sprite Sheet Cutter & Splitter** *(Grid, Tile px & Alpha Auto-Detect, foot-pivot align & lossless PNG ZIP)*: [https://spritesheetonline.com/sprite-sheet-cutter?utm_source=github.com](https://spritesheetonline.com/sprite-sheet-cutter?utm_source=github.com)
- **Free Video to Sprite Sheet Converter** *(MP4 / WebM / MOV, 0 MB WASM native decode, clip trimmer, Green/Black VFX chroma-key & Engine JSON)*: [https://spritesheetonline.com/video-to-sprite-sheet?utm_source=github.com](https://spritesheetonline.com/video-to-sprite-sheet?utm_source=github.com)
- **Free Sprite Sheet Packer & Texture Atlas Maker** *(MaxRects BSSF tight packing, Alpha Trim, 1–2px Edge Extrude, POT, Foot Align, $0 commercial OK)*: [https://spritesheetonline.com/sprite-sheet-packer?utm_source=github.com](https://spritesheetonline.com/sprite-sheet-packer?utm_source=github.com)
- **Free Pixel Art Converter & AI Pixel Sprite Generator** *(16×16–128×128 nearest-neighbor, Game Boy / PICO-8 / Endesga 32 palettes, Bayer/Floyd/Atkinson dithering, Aseprite `.gpl` export)*: [https://spritesheetonline.com/pixel-art-sprite-generator?utm_source=github.com](https://spritesheetonline.com/pixel-art-sprite-generator?utm_source=github.com)
- **Free 2D Parallax Background Maker & Pixel Background Generator** *(60 FPS multi-layer preview, Repeat/Mirror seamless tiling, playable character runner, Godot 4 `Parallax2D` / Unity C# / Phaser 3 `TileSprite` code + 4s WebM)*: [https://spritesheetonline.com/2d-parallax-background?utm_source=github.com](https://spritesheetonline.com/2d-parallax-background?utm_source=github.com)
- **Step-by-Step Engine Import Guide**: [Unity, Godot & Phaser Sprite Sheet Import Guide](https://spritesheetonline.com/guides/unity-godot-phaser-sprite-sheet-import?utm_source=github.com)

## What is included

| Folder | Contents |
| :--- | :--- |
| `phaser/HeroScene.ts` | Phaser 3 / PixiJS loader for `atlas-phaser.json` (TexturePacker JSON Hash) with `(0.5, 1.0)` foot origin |
| `godot/sprite_atlas_loader.gd` | Godot 4 `AnimatedSprite2D` GDScript loader for `atlas-godot.json` (`godot-spriteframes-v1`) with Nearest filtering |
| `unity/Editor/SpriteSheetOnlineImporter.cs` | Unity 2D Editor script using `ISpriteEditorDataProvider` to apply bottom-left `atlas-unity.json` slices & `(0.5, 0.0)` pivots in one click |
| `parallax/godot/parallax_scroller.gd` | Godot 4.3+ `Parallax2D` multi-layer scroller (`scroll_scale` & `repeat_size`) with Nearest pixel-art setup |
| `parallax/unity/ParallaxBackgroundController.cs` | Unity 2D C# multi-layer UV parallax scroller (`Point` filter & Repeat/Mirror setup) |
| `parallax/phaser/ParallaxScene.js` | Phaser 3 runnable `add.tileSprite` + `tilePositionX` multi-layer parallax scene |
| `parallax/samples/` | 3 CC0 multi-layer 32-bit transparent RGBA PNG parallax scenes (`neon-cyber-city`, `sunset-forest`, `starry-desert-ruins`) + `parallax.json` |
| `samples/ninja-cat-walk/` | CC0 4-frame transparent RGBA PNG walk sheet + individual frames + all 3 JSON atlases |
| `samples/ninja-cat-attack/` | CC0 4-frame transparent RGBA PNG katana slash sheet + individual frames + all 3 JSON atlases |
| `samples/red-cape-knight-pack/` | CC0 16-frame 4×4 transparent RGBA PNG action pack + individual frames + all 3 JSON atlases |

## Free Browser-Local Sprite Sheet Tools ($0 · Commercial OK · No Sign-Up · Zero Uploads)

- **[GIF to Sprite Sheet Converter](https://spritesheetonline.com/gif-to-sprite-sheet?utm_source=github.com)** — Decode animated GIFs 100% locally in your browser with proper GIF89a disposal compositing, arrange horizontal/vertical/grid layouts, preserve per-frame `durationMs` and FPS metadata in Phaser/Godot/Unity JSON, extract individual frame PNGs, or copy CSS `steps()` animation code.
- **[Sprite Sheet Cutter & Splitter](https://spritesheetonline.com/sprite-sheet-cutter?utm_source=github.com)** — Split PNG, WebP, or JPEG sprite sheets into individual lossless 32-bit RGBA PNG frames (or ZIP) via automatic grid detection, Grid (Cols × Rows), exact Tile Size (32/64/128/256px), or connected-component Alpha Auto-Detect, with bottom-center foot-pivot alignment and live 2–24 FPS loop preview.
- **[Video to Sprite Sheet Converter](https://spritesheetonline.com/video-to-sprite-sheet?utm_source=github.com)** — Extract frames from MP4 (H.264), WebM, or MOV videos directly in the browser with native HTML5 decoding (0 MB WASM, works on desktop & mobile). Trim exact start/end seconds (up to 10s / 64 frames), remove Green Screen (with despill) or Black VFX backgrounds, skip duplicate frames, and export transparent RGBA PNG + Phaser 3 / Godot 4 / Unity 2D JSON + CSS `steps()`.
- **[Sprite Sheet Packer & Texture Atlas Maker](https://spritesheetonline.com/sprite-sheet-packer?utm_source=github.com)** — Combine up to 128 loose PNG, WebP, or JPEG sprites into a single lossless transparent PNG texture atlas with **MaxRects BSSF** tight packing (live fill efficiency % & area saved %), Horizontal Strip, or Uniform Grid. Includes Auto Alpha Trim (preserving `sourceSize` & `spriteSourceSize`), 1–2px Edge Extrude anti-bleed, Power-of-Two (POT) sizing, bottom-center foot-baseline alignment, and free Phaser 3 / Godot 4 / Unity 2D JSON + CSS exports.

## Atlas coordinate systems at a glance

| Engine | File | Origin `(0, 0)` | Foot Pivot |
| :--- | :--- | :--- | :--- |
| Phaser 3 / PixiJS | `atlas-phaser.json` | Top-left | `(0.5, 1.0)` |
| Godot 4 | `atlas-godot.json` | Top-left | Centred + foot-aligned cell |
| Unity 2D | `atlas-unity.json` | Bottom-left (auto-flipped Y) | `(0.5, 0.0)` |

## Quick start

1. Create or prepare your 2D sprite sheet using **[AI Sprite Sheet Maker](https://spritesheetonline.com/?utm_source=github.com)**, **[GIF to Sprite Sheet](https://spritesheetonline.com/gif-to-sprite-sheet?utm_source=github.com)**, **[Video to Sprite Sheet](https://spritesheetonline.com/video-to-sprite-sheet?utm_source=github.com)**, **[Sprite Sheet Packer](https://spritesheetonline.com/sprite-sheet-packer?utm_source=github.com)**, or **[Sprite Sheet Cutter](https://spritesheetonline.com/sprite-sheet-cutter?utm_source=github.com)**.
2. Copy the loader for your engine (`phaser/`, `godot/`, or `unity/Editor/`) into your project.
3. Follow the full troubleshooting checklist (crisp pixel filtering, anti-jitter pivot alignment, clean alpha edges) in the **[Unity, Godot & Phaser Import Guide](https://spritesheetonline.com/guides/unity-godot-phaser-sprite-sheet-import?utm_source=github.com)**.

## License

- Loader code (`phaser/`, `godot/`, `unity/`): **MIT License**
- Sample sprite sheets (`samples/`): **CC0 1.0 Public Domain** (free for personal and commercial games)

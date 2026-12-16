# SpriteSheet Online — Atlas Loaders (Unity, Godot 4 & Phaser 3)

Drop-in loader scripts and CC0 sample 32-bit transparent RGBA PNG sprite sheets for **[SpriteSheet Online](https://spritesheetonline.com/?utm_source=github.com)**.

- **Online AI Sprite Sheet Maker & Free Browser Workbench**: [https://spritesheetonline.com/?utm_source=github.com](https://spritesheetonline.com/?utm_source=github.com)
- **Step-by-Step Engine Import Guide**: [Unity, Godot & Phaser Sprite Sheet Import Guide](https://spritesheetonline.com/guides/unity-godot-phaser-sprite-sheet-import?utm_source=github.com)

## What is included

| Folder | Contents |
| :--- | :--- |
| `phaser/HeroScene.ts` | Phaser 3 / PixiJS loader for `atlas-phaser.json` (TexturePacker JSON Hash) with `(0.5, 1.0)` foot origin |
| `godot/sprite_atlas_loader.gd` | Godot 4 `AnimatedSprite2D` GDScript loader for `atlas-godot.json` (`godot-spriteframes-v1`) with Nearest filtering |
| `unity/Editor/SpriteSheetOnlineImporter.cs` | Unity 2D Editor script using `ISpriteEditorDataProvider` to apply bottom-left `atlas-unity.json` slices & `(0.5, 0.0)` pivots in one click |
| `samples/ninja-cat-walk/` | CC0 4-frame transparent RGBA PNG walk sheet + individual frames + all 3 JSON atlases |
| `samples/ninja-cat-attack/` | CC0 4-frame transparent RGBA PNG katana slash sheet + individual frames + all 3 JSON atlases |
| `samples/red-cape-knight-pack/` | CC0 16-frame 4×4 transparent RGBA PNG action pack + individual frames + all 3 JSON atlases |

## Atlas coordinate systems at a glance

| Engine | File | Origin `(0, 0)` | Foot Pivot |
| :--- | :--- | :--- | :--- |
| Phaser 3 / PixiJS | `atlas-phaser.json` | Top-left | `(0.5, 1.0)` |
| Godot 4 | `atlas-godot.json` | Top-left | Centred + foot-aligned cell |
| Unity 2D | `atlas-unity.json` | Bottom-left (auto-flipped Y) | `(0.5, 0.0)` |

## Quick start

1. Generate your own transparent 2D sprite sheet—or slice, align & export an existing PNG for free without signing up—at **[spritesheetonline.com](https://spritesheetonline.com/?utm_source=github.com)**.
2. Copy the loader for your engine (`phaser/`, `godot/`, or `unity/Editor/`) into your project.
3. Follow the full troubleshooting checklist (crisp pixel filtering, anti-jitter pivot alignment, clean alpha edges) in the **[Unity, Godot & Phaser Import Guide](https://spritesheetonline.com/guides/unity-godot-phaser-sprite-sheet-import?utm_source=github.com)**.

## License

- Loader code (`phaser/`, `godot/`, `unity/`): **MIT License**
- Sample sprite sheets (`samples/`): **CC0 1.0 Public Domain** (free for personal and commercial games)

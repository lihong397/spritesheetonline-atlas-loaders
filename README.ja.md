# SpriteSheet Online — アトラスローダー集（Unity 2D・Godot 4・Phaser 3）

[English](./README.md) | **🇯🇵 日本語** | [🇰🇷 한국어 (README.ko.md)](./README.ko.md)

**[SpriteSheet Online（AI スプライトシート作成ツール）](https://spritesheetonline.com/ja?utm_source=github.com)** 向けのコピペ対応ゲームエンジン導入スクリプト（MIT）＆ CC0 透過32-bit RGBA PNG サンプル集です。

- **AI スプライトシート作成ツール（立ち絵・テキストから透過PNG自動生成）**: [https://spritesheetonline.com/ja?utm_source=github.com](https://spritesheetonline.com/ja?utm_source=github.com)
- **無料 GIF スプライトシート変換・GIF分解サイト** *（ブラウザ完結 GIF89a、残像ゼロ、`durationMs` 保持、エンジン用 JSON & CSS `steps()`）*: [https://spritesheetonline.com/ja/gif-to-sprite-sheet?utm_source=github.com](https://spritesheetonline.com/ja/gif-to-sprite-sheet?utm_source=github.com)
- **無料 スプライトシート分割・切り出し（Sprite Sheet Cutter）** *（グリッド / ピクセルサイズ / Alpha 自動検出、足元揃え、連番PNG ZIP）*: [https://spritesheetonline.com/ja/sprite-sheet-cutter?utm_source=github.com](https://spritesheetonline.com/ja/sprite-sheet-cutter?utm_source=github.com)
- **無料 動画フレーム抽出・動画連番画像変換（Video to Sprite Sheet）** *（MP4 / WebM / MOV、0 MB WASM、グリーンバック/黒背景自動透過 & ドット絵変換）*: [https://spritesheetonline.com/ja/video-to-sprite-sheet?utm_source=github.com](https://spritesheetonline.com/ja/video-to-sprite-sheet?utm_source=github.com)
- **無料 テクスチャアトラス作成・Texture Packer 代替（Sprite Sheet Packer）** *（MaxRects BSSF 高密度配置、余白トリム、1〜2px Extrude、POT、商用無料）*: [https://spritesheetonline.com/ja/sprite-sheet-packer?utm_source=github.com](https://spritesheetonline.com/ja/sprite-sheet-packer?utm_source=github.com)
- **無料 ドット絵メーカー・画像ドット絵変換** *（16×16〜128×128、Game Boy / PICO-8 / ファミコン減色、ディザリング、Aseprite `.gpl` 出力、サーバー送信ゼロ）*: [https://spritesheetonline.com/ja/pixel-art-sprite-generator?utm_source=github.com](https://spritesheetonline.com/ja/pixel-art-sprite-generator?utm_source=github.com)
- **無料 ドット絵背景作成・2Dパララックス背景メーカー** *（60FPS多層スクロール試走、Repeat/Mirrorシームレス結合、自作キャラ試走、Godot 4 `Parallax2D` / Unity C# / Phaser 3 `TileSprite` コード＆4秒WebM出力）*: [https://spritesheetonline.com/ja/2d-parallax-background?utm_source=github.com](https://spritesheetonline.com/ja/2d-parallax-background?utm_source=github.com)
- **Unity スプライトシートの作り方＆導入ガイド（Godot・Phaser対応）**: [導入ガイド全文を見る](https://spritesheetonline.com/ja/guides/unity-godot-phaser-sprite-sheet-import?utm_source=github.com)

## 収録ファイル

| パス | 内容 |
| :--- | :--- |
| `phaser/HeroScene.ts` | Phaser 3 / PixiJS 用ローダー（`atlas-phaser.json`・TexturePacker JSON Hash・足元原点 `(0.5, 1.0)`） |
| `godot/sprite_atlas_loader.gd` | Godot 4 `AnimatedSprite2D` / `SpriteFrames` 用 GDScript ローダー（`atlas-godot.json`・`Nearest` フィルタ適用） |
| `unity/Editor/SpriteSheetOnlineImporter.cs` | Unity 2D 用 Editor スクリプト（`ISpriteEditorDataProvider` で左下原点 `atlas-unity.json` を自動スライス＆足元ピボット `(0.5, 0.0)` 一括設定） |
| `parallax/godot/parallax_scroller.gd` | Godot 4.3+ `Parallax2D` 多層スクロール用 GDScript（`scroll_scale`・`repeat_size`・`Nearest`補間） |
| `parallax/unity/ParallaxBackgroundController.cs` | Unity 2D 用 C# 多層パララックス制御スクリプト（`Point` フィルタ・Repeat/Mirror対応） |
| `parallax/phaser/ParallaxScene.js` | Phaser 3 そのまま動く `add.tileSprite` ＋ `tilePositionX` 多層背景シーン |
| `parallax/samples/` | CC0 3シーン×4枚の独立32-bit透過RGBA PNG背景レイヤー（`neon-cyber-city`・`sunset-forest`・`starry-desert-ruins`）＋ `parallax.json` |
| `samples/ninja-cat-walk/` | CC0 4コマ透過 RGBA PNG 歩行シート＋個別フレームPNG＋3エンジン用 JSON アトラス |
| `samples/ninja-cat-attack/` | CC0 4コマ透過 RGBA PNG 斬撃シート＋個別フレームPNG＋3エンジン用 JSON アトラス |
| `samples/red-cape-knight-pack/` | CC0 16コマ（4×4）透過 RGBA PNG アクションパック＋個別フレームPNG＋3エンジン用 JSON アトラス |

## 無料・登録不要・サーバー送信ゼロのブラウザ完結ツール一覧（商用利用OK）

- **[テクスチャアトラス作成（Texture Packer 無料代替）](https://spritesheetonline.com/ja/sprite-sheet-packer?utm_source=github.com)** — 最大128枚の透過PNG/WebPをブラウザ内で結合。MaxRects BSSF（充填率・面積削減率リアルタイム表示）、透明余白トリム（`sourceSize`/`spriteSourceSize`保持）、1〜2px Extrude にじみ防止、POT（2のべき乗）サイズ、足元基準揃え、Phaser 3・Godot 4（`AtlasTexture`/`SpriteFrames`）・Unity 2D用 JSON＆CSS を商用無料で書き出せます。
- **[GIF スプライトシート変換・GIF分解サイト](https://spritesheetonline.com/ja/gif-to-sprite-sheet?utm_source=github.com)** — GIF89a のディスポーザル合成で残像（ゴースト）なく透過分解。元のフレーム遅延（`durationMs`）を保持した 3 エンジン用 JSON・連番 PNG ZIP・CSS `steps()` コードを出力します。
- **[動画フレーム抽出・動画連番画像変換](https://spritesheetonline.com/ja/video-to-sprite-sheet?utm_source=github.com)** — WASM ダウンロード不要の HTML5 ネイティブ処理で MP4/WebM/MOV から開始・終了秒を指定してフレーム抽出。グリーンバック・黒背景（VFX）自動透過とドット絵縮小（最近傍補間）に対応。
- **[スプライトシート分割ツール（Sprite Sheet Cutter）](https://spritesheetonline.com/ja/sprite-sheet-cutter?utm_source=github.com)** — 既存の透過 PNG スプライトシートをグリッド・ピクセルサイズ・Alpha 連結領域自動検出で切り出し、足元中央揃え＆2〜24 FPS ループ確認後に連番 PNG ZIP を保存できます。

## 3大エンジンの座標系・ピボット早見表

| エンジン | JSON ファイル | 座標原点 `(0, 0)` | 足元ピボット |
| :--- | :--- | :--- | :--- |
| Phaser 3 / PixiJS | `atlas-phaser.json` | 左上 | `(0.5, 1.0)` |
| Godot 4 | `atlas-godot.json` | 左上 | セル中央＋足元整列 |
| Unity 2D | `atlas-unity.json` | 左下（Y座標自動反転済み） | `(0.5, 0.0)` |

## クイックスタート

1. **[AI スプライトシート作成ツール](https://spritesheetonline.com/ja?utm_source=github.com)**・**[GIF変換](https://spritesheetonline.com/ja/gif-to-sprite-sheet?utm_source=github.com)**・**[動画フレーム抽出](https://spritesheetonline.com/ja/video-to-sprite-sheet?utm_source=github.com)**・**[テクスチャアトラス作成](https://spritesheetonline.com/ja/sprite-sheet-packer?utm_source=github.com)**・**[スプライトシート分割](https://spritesheetonline.com/ja/sprite-sheet-cutter?utm_source=github.com)** で透過 PNG と JSON を書き出します。
2. 利用するエンジンのローダー（`phaser/`・`godot/`・`unity/Editor/`）をプロジェクトへコピーします。
3. ドット絵のぼやけ防止（Unity `Point` / `Pixel Perfect Camera`・Godot `Nearest`）、白フチ対策、Aseprite 連携トラブルの解決法は **[Unity スプライトシートの作り方＆導入ガイド](https://spritesheetonline.com/ja/guides/unity-godot-phaser-sprite-sheet-import?utm_source=github.com)** をご覧ください。

## ライセンス

- ローダーコード（`phaser/`・`godot/`・`unity/`）：**MIT License**
- サンプルスプライト（`samples/`）：**CC0 1.0 Public Domain**（個人・商用ゲーム問わずクレジット表記不要で利用可能）

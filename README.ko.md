# SpriteSheet Online — 아틀라스 로더 모음 (Unity 2D · Godot 4 · Phaser 3)

[English](./README.md) | [🇯🇵 日本語](./README.ja.md) | **🇰🇷 한국어**

**[SpriteSheet Online (AI 스프라이트 시트 만들기)](https://spritesheetonline.com/ko?utm_source=github.com)** 에서 내보낸 투명 PNG와 JSON 아틀라스를 바로 적용할 수 있는 엔진별 로더 스크립트(MIT) 및 CC0 32-bit 투명 RGBA PNG 샘플 팩입니다.

- **AI 스프라이트 시트 생성기 (캐릭터 이미지·텍스트로 투명 PNG 자동 생성)**: [https://spritesheetonline.com/ko?utm_source=github.com](https://spritesheetonline.com/ko?utm_source=github.com)
- **무료 GIF 프레임 추출 · GIF to Sprite Sheet 변환기** *(브라우저 로컬 GIF89a Disposal 0~3 합성, 잔상 없음, 프레임별 `durationMs` 보존, 3엔진 JSON & CSS `steps()`)*: [https://spritesheetonline.com/ko/gif-to-sprite-sheet?utm_source=github.com](https://spritesheetonline.com/ko/gif-to-sprite-sheet?utm_source=github.com)
- **무료 스프라이트 시트 자르기 (Sprite Sheet Cutter)** *(그리드 / 타일 크기 px / Alpha 자동 감지, RPG Maker 지원, 발끝 중앙 정렬, 개별 PNG ZIP)*: [https://spritesheetonline.com/ko/sprite-sheet-cutter?utm_source=github.com](https://spritesheetonline.com/ko/sprite-sheet-cutter?utm_source=github.com)
- **무료 동영상 프레임 추출 · Video to Sprite Sheet** *(MP4 / WebM / MOV, 0 MB WASM 네이티브 디코딩, 크로마키·블랙 VFX 자동 투명화 & 도트 픽셀 축소)*: [https://spritesheetonline.com/ko/video-to-sprite-sheet?utm_source=github.com](https://spritesheetonline.com/ko/video-to-sprite-sheet?utm_source=github.com)
- **무료 텍스처 아틀라스 생성기 · Texture Packer 대안 (Sprite Sheet Packer)** *(MaxRects BSSF 고밀도 패킹, 투명 여백 Trim, 1–2px Extrude, POT, 발끝 정렬, 상업용 무료)*: [https://spritesheetonline.com/ko/sprite-sheet-packer?utm_source=github.com](https://spritesheetonline.com/ko/sprite-sheet-packer?utm_source=github.com)
- **무료 픽셀아트 변환 사이트 · AI 픽셀 스프라이트 생성기** *(16×16–128×128 최근접 이웃, Game Boy / PICO-8 / Endesga 32 팔레트, 디더링, Aseprite `.gpl` 내보내기)*: [https://spritesheetonline.com/ko/pixel-art-sprite-generator?utm_source=github.com](https://spritesheetonline.com/ko/pixel-art-sprite-generator?utm_source=github.com)
- **무료 도트 배경 만들기 · 2D 시차 스크롤 배경 생성기** *(60 FPS 다층 레이어 미리보기, Repeat/Mirror 심리스 타일링, 캐릭터 키보드 시운전, Godot 4 `Parallax2D` / Unity C# / Phaser 3 `TileSprite` 코드 & 4초 WebM)*: [https://spritesheetonline.com/ko/2d-parallax-background?utm_source=github.com](https://spritesheetonline.com/ko/2d-parallax-background?utm_source=github.com)
- **유니티 스프라이트 자르기 및 유니티 2D 애니메이션 가이드 (Godot · Phaser 대응)**: [전체 엔진 도입 가이드 보기](https://spritesheetonline.com/ko/guides/unity-godot-phaser-sprite-sheet-import?utm_source=github.com)

## 포함 파일 목록

| 경로 | 설명 |
| :--- | :--- |
| `phaser/HeroScene.ts` | Phaser 3 / PixiJS용 로더 (`atlas-phaser.json` · TexturePacker JSON Hash · 발끝 원점 `(0.5, 1.0)`) |
| `godot/sprite_atlas_loader.gd` | Godot 4 `AnimatedSprite2D` / `SpriteFrames`용 GDScript 로더 (`atlas-godot.json` · `Nearest` 필터 적용) |
| `unity/Editor/SpriteSheetOnlineImporter.cs` | Unity 2D 에디터 스크립트 (`ISpriteEditorDataProvider`로 좌하단 원점 `atlas-unity.json` 자동 슬라이스 & `(0.5, 0.0)` 발끝 피벗 일괄 적용) |
| `parallax/godot/parallax_scroller.gd` | Godot 4.3+ `Parallax2D` 다층 스크롤 GDScript (`scroll_scale` · `repeat_size` · `Nearest` 필터) |
| `parallax/unity/ParallaxBackgroundController.cs` | Unity 2D C# 다층 패럴랙스 스크롤 컨트롤러 (`Point` 필터 · Repeat/Mirror 지원) |
| `parallax/phaser/ParallaxScene.js` | Phaser 3 바로 실행 가능한 `add.tileSprite` + `tilePositionX` 다층 배경 씬 |
| `parallax/samples/` | CC0 3종 씬 × 4장 독립 32-bit 투명 RGBA PNG 패럴랙스 레이어 (`neon-cyber-city`, `sunset-forest`, `starry-desert-ruins`) + `parallax.json` |
| `samples/ninja-cat-walk/` | CC0 4프레임 투명 RGBA PNG 걷기 시트 + 개별 프레임 PNG + 3엔진 JSON 아틀라스 |
| `samples/ninja-cat-attack/` | CC0 4프레임 투명 RGBA PNG 공격 시트 + 개별 프레임 PNG + 3엔진 JSON 아틀라스 |
| `samples/red-cape-knight-pack/` | CC0 16프레임(4×4) 투명 RGBA PNG 액션 팩 + 개별 프레임 PNG + 3엔진 JSON 아틀라스 |

## 무료 · 회원가입 없음 · 서버 업로드 제로 브라우저 도구 (상업용 게임 OK)

- **[텍스처 아틀라스 생성기 (무료 Texture Packer 대안)](https://spritesheetonline.com/ko/sprite-sheet-packer?utm_source=github.com)** — 최대 128장의 투명 PNG·WebP를 브라우저 로컬에서 합칩니다. MaxRects BSSF(채움률·면적 절감률 실시간 표시), 투명 여백 Trim(`sourceSize`·`spriteSourceSize` 유지), 1–2px Extrude 색 번짐 방지, POT(2의 거듭제곱), 발끝 기준 정렬, Phaser 3·Godot 4·Unity 2D JSON 및 CSS `background-position` / `steps()` 코드를 상업용 무료로 출력합니다.
- **[GIF 프레임 추출 · GIF to Sprite Sheet](https://spritesheetonline.com/ko/gif-to-sprite-sheet?utm_source=github.com)** — GIF89a Disposal 0~3 전체 프레임 합성으로 잔상 없이 투명 RGBA 분해. 원본 프레임별 `durationMs`를 유지한 3엔진 JSON, 개별 프레임 PNG ZIP, CSS `steps()` 코드를 한 번에 추출합니다.
- **[동영상 프레임 추출 · Video to Sprite Sheet](https://spritesheetonline.com/ko/video-to-sprite-sheet?utm_source=github.com)** — WASM 다운로드 없는 HTML5 네이티브 디코딩으로 MP4/WebM/MOV의 원하는 구간에서 프레임을 추출하고, 그린스크린(크로마키)·검정 VFX 배경 제거 및 최근접 이웃 픽셀 축소를 지원합니다.
- **[스프라이트 시트 자르기 (Sprite Sheet Cutter)](https://spritesheetonline.com/ko/sprite-sheet-cutter?utm_source=github.com)** — 기존 투명 PNG 스프라이트 시트(RPG Maker 3×4/12×8 포함)를 그리드·타일 크기·Alpha 자동 감지로 분할하고 발끝 중앙 정렬과 2–24 FPS 루프 미리보기 후 개별 PNG ZIP으로 저장합니다.

## 3대 게임 엔진 좌표계 · 피벗 한눈에 보기

| 엔진 | JSON 파일 | 좌표 원점 `(0, 0)` | 발끝 피벗 (Pivot) |
| :--- | :--- | :--- | :--- |
| Phaser 3 / PixiJS | `atlas-phaser.json` | 좌상단 (Top-left) | `(0.5, 1.0)` |
| Godot 4 | `atlas-godot.json` | 좌상단 (Top-left) | 셀 중앙 + 발끝 정렬 |
| Unity 2D | `atlas-unity.json` | 좌하단 (Y좌표 자동 반전: `textureHeight - y - height`) | `(0.5, 0.0)` |

## 빠른 시작

1. **[AI 스프라이트 시트 생성기](https://spritesheetonline.com/ko?utm_source=github.com)**, **[GIF 변환기](https://spritesheetonline.com/ko/gif-to-sprite-sheet?utm_source=github.com)**, **[동영상 프레임 추출](https://spritesheetonline.com/ko/video-to-sprite-sheet?utm_source=github.com)**, **[텍스처 아틀라스 생성기](https://spritesheetonline.com/ko/sprite-sheet-packer?utm_source=github.com)** 또는 **[스프라이트 시트 자르기](https://spritesheetonline.com/ko/sprite-sheet-cutter?utm_source=github.com)** 에서 투명 PNG와 JSON 아틀라스를 내보냅니다.
2. 사용하는 게임 엔진의 로더 파일(`phaser/`, `godot/`, `unity/Editor/`)을 프로젝트 폴더에 복사합니다.
3. 픽셀 아트 번짐 방지(Unity `Point` / `Pixel Perfect Camera`, Godot `Nearest`), 흰 테두리·프린지 제거, Aseprite 연동 팁은 **[유니티 스프라이트 자르기 및 3엔진 도입 가이드](https://spritesheetonline.com/ko/guides/unity-godot-phaser-sprite-sheet-import?utm_source=github.com)** 에서 확인하세요.

## 라이선스

- 로더 코드 (`phaser/`, `godot/`, `unity/`, `parallax/`): **MIT License**
- 샘플 스프라이트 및 패럴랙스 배경 (`samples/`, `parallax/samples/`): **CC0 1.0 Public Domain** (개인·상업용 게임 모두 출처 표기 없이 무료 사용 가능)

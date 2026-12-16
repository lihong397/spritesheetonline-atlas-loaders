# Godot 4.x GDScript loader for SpriteSheet Online (atlas-godot.json)
# Full guide: https://spritesheetonline.com/guides/unity-godot-phaser-sprite-sheet-import?utm_source=github.com
extends AnimatedSprite2D

@export_file("*.json") var atlas_json_path := "res://samples/ninja-cat-attack/atlas-godot.json"

func _ready() -> void:
	texture_filter = CanvasItem.TEXTURE_FILTER_NEAREST
	sprite_frames = load_sprite_frames(atlas_json_path)
	centered = true
	play("default")

static func load_sprite_frames(json_path: String) -> SpriteFrames:
	var raw := FileAccess.get_file_as_string(json_path)
	var data: Dictionary = JSON.parse_string(raw)
	var dir := json_path.get_base_dir()
	var sheet: Texture2D = load(dir.path_join(str(data.get("image", "spritesheet.png"))))

	var frames := SpriteFrames.new()
	if frames.has_animation("default"):
		frames.remove_animation("default")

	var anims: Dictionary = data.get("animations", {})
	for anim_name in anims.keys():
		var cfg: Dictionary = anims[anim_name]
		frames.add_animation(anim_name)
		frames.set_animation_speed(anim_name, float(cfg.get("fps", data.get("fps", 10))))
		frames.set_animation_loop(anim_name, bool(cfg.get("loop", true)))
		for item in cfg.get("frames", []):
			var r: Dictionary = item["region"]
			var atlas := AtlasTexture.new()
			atlas.atlas = sheet
			atlas.region = Rect2(r["x"], r["y"], r["w"], r["h"])
			frames.add_frame(anim_name, atlas)
	return frames

# Godot 4.3+ Parallax2D Multi-Layer Scroller (MIT License)
# Generated & maintained by SpriteSheet Online
# Online Maker & 60 FPS Playable Preview: https://spritesheetonline.com/2d-parallax-background?utm_source=github.com
#
# Scene Tree Setup (set CanvasItem Texture Filter -> Nearest for crisp pixel art):
#   ParallaxStage (Node2D — attach this script)
#   ├── Layer_sky    (Parallax2D: scroll_scale = Vector2(0.06, 1.0), repeat_size = Vector2(960, 0))
#   │   └── Sprite2D (texture = sky.png, centered = false)
#   ├── Layer_far    (Parallax2D: scroll_scale = Vector2(0.24, 1.0), repeat_size = Vector2(960, 0))
#   │   └── Sprite2D (texture = far.png, centered = false)
#   ├── Layer_mid    (Parallax2D: scroll_scale = Vector2(0.60, 1.0), repeat_size = Vector2(960, 0))
#   │   └── Sprite2D (texture = mid.png, centered = false)
#   └── Layer_ground (Parallax2D: scroll_scale = Vector2(1.00, 1.0), repeat_size = Vector2(960, 0))
#       └── Sprite2D (texture = ground.png, centered = false)

extends Node2D

@export var base_scroll_speed: float = 160.0
@export var auto_scroll: bool = true

@onready var parallax_layers: Array[Parallax2D] = [
	$Layer_sky,
	$Layer_far,
	$Layer_mid,
	$Layer_ground,
]

func _process(delta: float) -> void:
	if not auto_scroll:
		return
	for layer in parallax_layers:
		if layer != null:
			layer.scroll_offset.x -= base_scroll_speed * layer.scroll_scale.x * delta

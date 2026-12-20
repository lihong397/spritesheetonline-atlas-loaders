// Unity 2D Multi-Layer Parallax Scroller (MIT License)
// Generated & maintained by SpriteSheet Online
// Online Maker & 60 FPS Playable Preview: https://spritesheetonline.com/2d-parallax-background?utm_source=github.com
//
// Texture Import Settings (for crisp pixel art PNG layers):
//   - Texture Type: Default (for RawImage UV scrolling) or Sprite (2D and UI)
//   - Wrap Mode: Repeat (or Mirror for non-seamless sky backdrops)
//   - Filter Mode: Point (no filter)
//   - Compression: None, Generate Mip Maps: Off

using UnityEngine;
using UnityEngine.UI;

public class ParallaxBackgroundController : MonoBehaviour
{
    [System.Serializable]
    public struct ParallaxLayer
    {
        public string name;
        public RawImage image;
        [Range(0f, 1.5f)] public float speedMultiplier;
    }

    [Tooltip("Base horizontal UV scroll speed per second")]
    public float baseScrollSpeed = 0.16f;

    [Tooltip("Assign sky (0.06), far (0.24), mid (0.60), ground (1.00)")]
    public ParallaxLayer[] layers;

    void Update()
    {
        float dt = Time.deltaTime;
        for (int i = 0; i < layers.Length; i++)
        {
            var layer = layers[i];
            if (layer.image == null) continue;
            Rect uv = layer.image.uvRect;
            uv.x += baseScrollSpeed * layer.speedMultiplier * dt;
            layer.image.uvRect = uv;
        }
    }
}

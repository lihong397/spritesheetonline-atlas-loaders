// Phaser 3 / PixiJS loader for SpriteSheet Online (atlas-phaser.json)
// Full guide: https://spritesheetonline.com/guides/unity-godot-phaser-sprite-sheet-import?utm_source=github.com
import Phaser from 'phaser';

export class HeroScene extends Phaser.Scene {
  preload() {
    this.load.atlas(
      'ninja_cat_attack',
      'samples/ninja-cat-attack/spritesheet.png',
      'samples/ninja-cat-attack/atlas-phaser.json'
    );
  }

  create() {
    this.anims.create({
      key: 'attack',
      frames: this.anims.generateFrameNames('ninja_cat_attack', {
        prefix: 'frame_',
        start: 1,
        end: 4,
        zeroPad: 3,
        suffix: '.png',
      }),
      frameRate: 10,
      repeat: -1,
    });

    // Bottom-center origin (0.5, 1.0) locks feet to the ground with zero jitter.
    const hero = this.add.sprite(320, 240, 'ninja_cat_attack', 'frame_001.png');
    hero.setOrigin(0.5, 1.0);
    hero.play('attack');
  }
}

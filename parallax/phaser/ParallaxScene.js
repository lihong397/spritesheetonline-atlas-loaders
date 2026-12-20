// Phaser 3 Multi-Layer Parallax TileSprite Scene (MIT License)
// Generated & maintained by SpriteSheet Online
// Online Maker & 60 FPS Playable Preview: https://spritesheetonline.com/2d-parallax-background?utm_source=github.com

export class ParallaxBackgroundScene extends Phaser.Scene {
  constructor() {
    super('ParallaxBackgroundScene');
    this.baseSpeed = 160; // pixels per second
  }

  preload() {
    const basePath = 'assets/parallax/neon-cyber-city';
    this.load.image('bg_sky', `${basePath}/sky.png`);
    this.load.image('bg_far', `${basePath}/far.png`);
    this.load.image('bg_mid', `${basePath}/mid.png`);
    this.load.image('bg_ground', `${basePath}/ground.png`);
  }

  create() {
    const { width, height } = this.scale;
    this.layers = [
      { sprite: this.add.tileSprite(0, 0, width, height, 'bg_sky').setOrigin(0, 0), speed: 0.06 },
      { sprite: this.add.tileSprite(0, 0, width, height, 'bg_far').setOrigin(0, 0), speed: 0.24 },
      { sprite: this.add.tileSprite(0, 0, width, height, 'bg_mid').setOrigin(0, 0), speed: 0.60 },
      { sprite: this.add.tileSprite(0, 0, width, height, 'bg_ground').setOrigin(0, 0), speed: 1.00 },
    ];
  }

  update(_time, delta) {
    const dt = delta / 1000;
    for (const layer of this.layers) {
      layer.sprite.tilePositionX += this.baseSpeed * layer.speed * dt;
    }
  }
}

using BulletHellProject.Behaviors;
using BulletHellProject.Graphics;
using BulletHellProject.Management;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Entities
{
    internal class Player : ITargetable
    {
        // Visual parameters
        private Sprite _sprite;
        private enum States { LEFT, RIGHT, UP, DOWN};
        private States _state = States.UP; // Default state is looking up
        private List<List<Sprite>> _characterSprites;
        private float _animationPeriod = 0.1f;
        private int _animationIndex = 0;
        private float _animationTimer = 0f;
        private float _scale = 0.25f;
        private float _opacity = 1f;
        public Vector2 Position { get; set; }

        // Character state
        public bool IsHit { get; set; } = false;
        public bool IsAlive { get; set; } = true;

        // Character timers
        private float _invicibilityOnHitTimer = 3f;
        private float _hitTimer = 0f;
        private float _blinkTimer = 0f;
        private float _blinkPeriod = 0.15f;

        // Character components
        public Rectangle Hitbox { get; set; }

        private float _speed = 300;

        public Player(TextureAtlas atlas)
        {
            this._characterSprites = new List<List<Sprite>>();
            List<Sprite> animList = new List<Sprite>();
            animList.Add(atlas.CreateSprite("character_left_0"));
            animList.Add(atlas.CreateSprite("character_left_1"));
            animList.Add(atlas.CreateSprite("character_left_2"));
            animList.Add(atlas.CreateSprite("character_left_3"));
            this._characterSprites.Add(animList);

            animList = new List<Sprite>();
            animList.Add(atlas.CreateSprite("character_right_0"));
            animList.Add(atlas.CreateSprite("character_right_1"));
            animList.Add(atlas.CreateSprite("character_right_2"));
            animList.Add(atlas.CreateSprite("character_right_3"));
            this._characterSprites.Add(animList);

            animList = new List<Sprite>();
            animList.Add(atlas.CreateSprite("character_up_0"));
            animList.Add(atlas.CreateSprite("character_up_1"));
            animList.Add(atlas.CreateSprite("character_up_2"));
            animList.Add(atlas.CreateSprite("character_up_3"));
            this._characterSprites.Add(animList);

            animList = new List<Sprite>();
            animList.Add(atlas.CreateSprite("character_down_0"));
            animList.Add(atlas.CreateSprite("character_down_1"));
            animList.Add(atlas.CreateSprite("character_down_2"));
            animList.Add(atlas.CreateSprite("character_down_3"));
            this._characterSprites.Add(animList);

            // Scale the sprites
            foreach (List<Sprite> list in this._characterSprites)
            {
                foreach (Sprite sprite in list)
                {
                    sprite.Scale = Vector2.One * this._scale;
                }
            }

            this._sprite = this._characterSprites[(int) this._state][this._animationIndex];
            this._sprite.Scale = Vector2.One * this._scale;

            this.Position = new Vector2(BulletHell.WindowsWidth/2, 3*BulletHell.WindowsHeight/4);

            this.Hitbox = new Rectangle((int) this.Position.X-5, (int) this.Position.Y-5, 10, 10);
        }

        public bool CanMoveUp()
        {
            return this.Position.Y - this._sprite.Height / 2 > 0;
        }
        public bool CanMoveDown()
        {
            return this.Position.Y + this._sprite.Height / 2 < BulletHell.WindowsHeight;
        }
        public bool CanMoveLeft()
        {
            return this.Position.X - this._sprite.Width / 2 > 0;
        }
        public bool CanMoveRight()
        {
            return this.Position.X + this._sprite.Height / 2 < BulletHell.WindowsWidth;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            this._sprite.Draw(spriteBatch, this.Position, 0f, this._opacity, Color.White, 1f);

            // To draw hitbox
            Texture2D hitboxTexture = new Texture2D(spriteBatch.GraphicsDevice, 1, 1);
            hitboxTexture.SetData(new Color[] { Color.Gray });
            spriteBatch.Draw(hitboxTexture, this.Hitbox, Color.White);
        }

        public void Update(float dt)
        {
            this._animationTimer += dt;

            // If hit, make the sprite blink by changing its opacity
            if (this.IsHit)
            {
                this._blinkTimer += dt;
                this._hitTimer += dt;

                if (this._hitTimer < this._invicibilityOnHitTimer)
                {
                    if(this._blinkTimer > this._blinkPeriod)
                    {
                        this._opacity = this._opacity == 0.75f ? 1f : 0.75f;
                        this._blinkTimer = 0f;
                    }
                }
                else
                {
                    this._opacity = 1f;
                    this.IsHit = false;
                    this._hitTimer = 0f;
                    this._blinkTimer = 0f;
                }
            }

            if (this._animationTimer > this._animationPeriod)
            {
                this._animationIndex = (this._animationIndex + 1)%4;
                this._animationTimer = 0;
            }

            if (InputManager.IsMovingRight())
            {
                if (this.CanMoveRight())
                {
                    Vector2 direction = new Vector2(1, 0);
                    this.Position += direction * this._speed * dt;
                }

                this._state = States.RIGHT;
            }

            if (InputManager.IsMovingLeft())
            {
                if (this.CanMoveLeft())
                {
                    Vector2 direction = new Vector2(-1, 0);
                    this.Position += direction * this._speed * dt;
                }
                this._state = States.LEFT;
            }

            if (InputManager.IsMovingUp())
            {
                if (this.CanMoveUp())
                {
                    Vector2 direction = new Vector2(0, -1);
                    this.Position += direction * this._speed * dt;
                }

                if (!InputManager.IsMovingLeft() && !InputManager.IsMovingRight())
                {
                    this._state = States.UP;
                }
            }

            if(InputManager.IsMovingDown())
            {
                if (this.CanMoveDown())
                {
                    Vector2 direction = new Vector2(0, 1);
                    this.Position += direction * this._speed * dt;
                }

                if (!InputManager.IsMovingLeft() && !InputManager.IsMovingRight())
                {
                    this._state = States.DOWN;
                }
            }

            if(!InputManager.IsMovingLeft() && !InputManager.IsMovingRight())
            {
                this._state = States.UP;
            }

            this._sprite = this._characterSprites[(int) this._state][this._animationIndex];

            this.Hitbox = new Rectangle((int)this.Position.X - 5, (int)this.Position.Y - 5, 10, 10);
        }

        public void OnHit()
        {
            this.IsHit = true;
        }
    }
}

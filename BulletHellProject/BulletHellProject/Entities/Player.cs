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
        private Sprite _sprite;

        private enum States { LEFT, RIGHT, UP, DOWN};

        private States _state = States.UP; // Default state is looking up

        private List<Sprite> _characterSprites;

        public Vector2 Position { get; set; }

        private float _speed = 300;

        public Player(TextureAtlas atlas)
        {
            this._characterSprites = new List<Sprite>();
            this._characterSprites.Add(atlas.CreateSprite("character_left_0"));
            this._characterSprites.Add(atlas.CreateSprite("character_right_0"));
            this._characterSprites.Add(atlas.CreateSprite("character_up_0"));
            this._characterSprites.Add(atlas.CreateSprite("character_down_0"));

            this._sprite = this._characterSprites[(int) this._state];

            this.Position = new Vector2(BulletHell.WindowsWidth/2, 3*BulletHell.WindowsHeight/4);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            this._sprite.Draw(spriteBatch, this.Position, 0f, 1f, Color.White, 0.25f);
        }

        public void Update(float dt)
        {
            if (InputManager.IsMovingRight())
            {
                Vector2 direction = new Vector2(1,0);
                this.Position += direction * this._speed * dt;
                this._state = States.RIGHT;
            }

            if (InputManager.IsMovingLeft()) 
            {
                Vector2 direction = new Vector2(-1, 0);
                this.Position += direction * this._speed * dt;
                this._state = States.LEFT;
            }

            if (InputManager.IsMovingUp())
            {
                Vector2 direction = new Vector2(0, -1);
                this.Position += direction * this._speed * dt;

                if (!InputManager.IsMovingLeft() && !InputManager.IsMovingRight())
                {
                    this._state = States.UP;
                }
            }

            if(InputManager.IsMovingDown())
            {
                Vector2 direction = new Vector2(0, 1);
                this.Position += direction * this._speed * dt;
                ;
                if (!InputManager.IsMovingLeft() && !InputManager.IsMovingRight())
                {
                    this._state = States.DOWN;
                }
            }

            if(!InputManager.IsMovingLeft() && !InputManager.IsMovingRight())
            {
                this._state = States.UP;
            }

            this._sprite = this._characterSprites[(int) this._state];
        }
    }
}

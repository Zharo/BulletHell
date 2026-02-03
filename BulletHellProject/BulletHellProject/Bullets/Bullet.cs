using BulletHellProject.Behaviors;
using BulletHellProject.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Bullets
{
    /// <summary>
    /// Base class for bullets containing bullet properties and rendering methods
    /// </summary>
    internal class Bullet
    {
        public Sprite Sprite {  get; set; }
        public Sprite HaloSprite { get; set; }
        public Vector2 Position { get; set; }
        public Vector2 HaloPosition { get; set; }
        public float Angle { get; set; } = 0.0f;
        public float SpriteAngle { get; set; } = 0.0f;    // We differentiate sprite angle with movement angle
        public float Radius { get; set; } = 0.0f;         // Distance from emitter (initially 0)
        public float RadialSpeed { get; set; } = 100.0f;  
        public float AngularSpeed { get; set; } = 0.0f;    
        public float HaloSpeed { get; set; } = 1.0f;
        public Rectangle Hitbox { get; set; }             
        public bool Active { get; set; } = true;
        
        private float _timer = 0.0f;                      // Bullets have an internal timer

        private float _lifespan = 6.0f;

        public IMoveBehavior Behavior { get; set; }

        // Bullet regions in the sprite sheet xml have name patterns like <bullet_type><color>. These variables will determine the sprite used
        public string Type { get; set; }
        public string Color { get; set; }
        public Bullet() { }

        public Bullet(Sprite sprite, string bulletType, string color, float posx, float posy, float angle)
        {
            Sprite = sprite;
            Type = bulletType;
            Color = color;
            Position = new Vector2(posx, posy);
            Hitbox = new Rectangle((int)posx, (int)posy, (int)Sprite.Width, (int)Sprite.Height);
            Angle = angle;
        }

        public Bullet(Sprite sprite, string bulletType, string color, float posx, float posy, float angle, IMoveBehavior behavior)
        {
            Sprite = sprite;
            Type = bulletType;
            Color = color;
            Position = new Vector2(posx, posy);
            Hitbox = new Rectangle((int)posx, (int)posy, (int)Sprite.Width, (int)Sprite.Height);
            Angle = angle;
            Behavior = behavior;
        }

        public Bullet(Sprite sprite, string bulletType, string color, float posx, float posy, float angle, float spriteAngle, IMoveBehavior behavior)
        {
            Sprite = sprite;
            Type = bulletType;
            Color = color;
            Position = new Vector2(posx, posy);
            Hitbox = new Rectangle((int)posx, (int)posy, (int)Sprite.Width, (int)Sprite.Height);
            Angle = angle;
            SpriteAngle = spriteAngle;
            Behavior = behavior;
        }

        public Bullet(Sprite sprite, string bulletType, string color, float posx, float posy, float angle, float angularSpeed, float spriteAngle, IMoveBehavior behavior)
        {
            Sprite = sprite;
            Type = bulletType;
            Color = color;
            Position = new Vector2(posx, posy);
            Hitbox = new Rectangle((int)posx, (int)posy, (int)Sprite.Width, (int)Sprite.Height);
            Angle = angle;
            AngularSpeed = angularSpeed;
            SpriteAngle = spriteAngle;
            Behavior = behavior;
        }

        public bool IsOutOfBound()
        {
            return (Position.X > BulletHell.WindowsWidth || Position.X < 0 || Position.Y > BulletHell.WindowsHeight || Position.Y < 0);
        }

        /// <summary>
        /// Used to redraw the bullet anytime
        /// </summary>
        /// <param name="spriteBatch"></param>
        public void Draw(SpriteBatch spriteBatch)
        {         
            Sprite.Draw(spriteBatch, Position, SpriteAngle);
            HaloSprite.Draw(spriteBatch, HaloPosition, SpriteAngle, 0.5f);
        }

        /// <summary>
        /// We update the bullet components based on the new values for position, etc... 
        /// </summary>
        public void Update(float dt)
        {
            _timer += dt;

            if (_timer > _lifespan)
            {
                this.Active = false;
            }
            //HaloPosition = Position;
            float dampingForce = -0.01f * HaloSpeed;
            HaloSpeed +=  ((-0.1f*(HaloPosition.X-Position.X)) + dampingForce)*dt;
            HaloPosition = new Vector2(Position.X + HaloSpeed * dt , Position.Y);

            Hitbox = new Rectangle((int)Position.X, (int)Position.Y, (int)Sprite.Width, (int)Sprite.Height);

            Behavior.Update(this, dt);
        }
    }
}

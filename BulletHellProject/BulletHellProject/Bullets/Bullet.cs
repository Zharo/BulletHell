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
        public float RenderScale { get; set; } = 1.0f; // Adapt to draw smaller bullets
        public float Angle { get; set; } = 0.0f;
        public float SpriteAngle { get; set; } = 0.0f;    // We differentiate sprite angle with movement angle
        public float Radius { get; set; } = 0.0f;         // Distance from emitter (initially 0)
        public float RadialSpeed { get; set; } = 100.0f;  
        public float AngularSpeed { get; set; } = 0.0f;
        public float Scale = 1.0f;
        public Vector2 Speed { get; set; } = Vector2.Zero; // The vectorial speed
        public Vector2 HaloSpeed { get; set; } = Vector2.Zero;
        public Rectangle Hitbox { get; set; }             
        public bool Active { get; set; } = true;
        
        private float _timer = 0.0f;                      // Bullets have an internal timer

        private float _lifespan = 15.0f;

        public IMoveBehavior Behavior { get; set; }

        // Bullet regions in the sprite sheet xml have name patterns like <bullet_type><color>. These variables will determine the sprite used
        public string Type { get; set; }
        public Color CoreColor { get; set; } = Color.White;
        public Color HaloColor { get; set; }
        public Bullet() { }

        public Bullet(Sprite sprite, string bulletType, Color coreColor, float posx, float posy, float angle)
        {
            this.Sprite = sprite;
            this.Type = bulletType;
            this.CoreColor = coreColor;
            this.Position = new Vector2(posx, posy);
            this.HaloPosition = this.Position;
            this.Hitbox = new Rectangle((int)posx, (int)posy, (int)Sprite.Width, (int)Sprite.Height);
            this.Angle = angle;
        }

        public Bullet(Sprite sprite, string bulletType, Color coreColor, Color haloColor, float posx, float posy, float angle)
        {
            this.Sprite = sprite;
            this.Type = bulletType;
            this.CoreColor = coreColor;
            this.HaloColor = haloColor;
            this.Position = new Vector2(posx, posy);
            this.HaloPosition = this.Position;
            this.Hitbox = new Rectangle((int)posx, (int)posy, (int)Sprite.Width, (int)Sprite.Height);
            this.Angle = angle;
        }

        public Bullet(Sprite sprite, string bulletType, Color coreColor, float posx, float posy, float angle, IMoveBehavior behavior)
        {
            this.Sprite = sprite;
            this.Type = bulletType;
            this.CoreColor = coreColor;
            this.Position = new Vector2(posx, posy);
            this.HaloPosition = this.Position;
            this.Hitbox = new Rectangle((int)posx, (int)posy, (int)Sprite.Width, (int)Sprite.Height);
            this.Angle = angle;
            this.Behavior = behavior;
        }

        public Bullet(Sprite sprite, string bulletType, Color coreColor, Color haloColor, float posx, float posy, float angle, IMoveBehavior behavior)
        {
            this.Sprite = sprite;
            this.Type = bulletType;
            this.CoreColor = coreColor;
            this.HaloColor = haloColor;
            this.Position = new Vector2(posx, posy);
            this.HaloPosition = this.Position;
            this.Hitbox = new Rectangle((int)posx, (int)posy, (int)Sprite.Width, (int)Sprite.Height);
            this.Angle = angle;
            this.Behavior = behavior;
        }

        public Bullet(Sprite sprite, string bulletType, Color coreColor, float posx, float posy, float angle, float spriteAngle, IMoveBehavior behavior)
        {
            this.Sprite = sprite;
            this.Type = bulletType;
            this.CoreColor = coreColor;
            this.Position = new Vector2(posx, posy);
            this.HaloPosition = this.Position;
            this.Hitbox = new Rectangle((int)posx, (int)posy, (int)Sprite.Width, (int)Sprite.Height);
            this.Angle = angle;
            this.SpriteAngle = spriteAngle;
            this.Behavior = behavior;
        }

        public Bullet(Sprite sprite, string bulletType, Color coreColor, float posx, float posy, float angle, float spriteAngle, float scale, IMoveBehavior behavior)
        {
            this.Sprite = sprite;
            this.Type = bulletType;
            this.CoreColor = coreColor;
            this.Position = new Vector2(posx, posy);
            this.HaloPosition = this.Position;
            this.Hitbox = new Rectangle((int)posx, (int)posy, (int)Sprite.Width, (int)Sprite.Height);
            this.Angle = angle;
            this.SpriteAngle = spriteAngle;
            this.Behavior = behavior;
            this.Scale = scale;
            this.Sprite.Scale = new Vector2(scale,scale);
        }

        public Bullet(Sprite sprite, string bulletType, Color coreColor, Color haloColor, float posx, float posy, float angle, float spriteAngle, IMoveBehavior behavior)
        {
            this.Sprite = sprite;
            this.Type = bulletType;
            this.CoreColor = coreColor;
            this.HaloColor = haloColor;
            this.Position = new Vector2(posx, posy);
            this.HaloPosition = this.Position;
            this.Hitbox = new Rectangle((int)posx, (int)posy, (int)Sprite.Width, (int)Sprite.Height);
            this.Angle = angle;
            this.SpriteAngle = spriteAngle;
            this.Behavior = behavior;
        }

        /*
        public Vector2 computeCartesianSpeed()
        {
            float r = (float)Math.Sqrt(Math.Pow(Position.X, 2) + Math.Pow(Position.Y, 2));
            return new Vector2(RadialSpeed * (float)Math.Cos(Angle) - r * AngularSpeed * (float)Math.Sin(Angle), RadialSpeed * (float)Math.Sin(Angle) + r * AngularSpeed * (float)Math.Cos(Angle));
        }*/

        public bool IsOutOfBound()
        {
            return (Position.X-this.Sprite.Width/2 > BulletHell.WindowsWidth || Position.X+this.Sprite.Width/2 < 0 || Position.Y-this.Sprite.Height/2 > BulletHell.WindowsHeight || Position.Y+this.Sprite.Height/2 < 0);
        }

        /// <summary>
        /// Used to draw the bullet coreanytime
        /// </summary>
        /// <param name="spriteBatch"></param>
        public void DrawCore(SpriteBatch spriteBatch)
        {         
            Sprite.Draw(spriteBatch, this.Position, this.SpriteAngle, this.CoreColor);
        }

        /// <summary>
        /// Used to redraw the bullet halo anytime
        /// </summary>
        /// <param name="spriteBatch"></param>
        public void DrawHalo(SpriteBatch spriteBatch)
        {
            if (this.HaloSprite != null)
            {
                HaloSprite.Draw(spriteBatch, this.HaloPosition, this.SpriteAngle, 1f, this.HaloColor);
            }
        }

        /// <summary>
        /// We update the bullet components based on the new values for position, etc... 
        /// </summary>
        public void Update(float dt)
        {
            _timer += dt;

            // Check if the bullet is expired
            if (_timer > _lifespan)
            {
                this.Active = false;
            }          

            // The MoveBehavior updates the bullet coordinates itself
            Behavior.Update(this, dt);

            // The halo (if any) follows the position of the bullet
            this.UpdateHalo(dt);

            // TODO
            Hitbox = new Rectangle((int)Position.X, (int)Position.Y, (int)Sprite.Width, (int)Sprite.Height);
        }

        /// <summary>
        /// The halo behaves as a spring
        /// </summary>
        /// <param name="dt"></param>
        public void UpdateHalo(float dt)
        {
            float k = 150.00f;
            float m = 0.05f;
            float alpha = 0.175f;

            Vector2 springForce = -k * (this.HaloPosition - this.Position);
            Vector2 frictionForce = -alpha * this.HaloSpeed;
            Vector2 acceleration = springForce + frictionForce / m;

            this.HaloSpeed += acceleration * dt;
            this.HaloPosition += this.HaloSpeed * dt;
        }
    }
}

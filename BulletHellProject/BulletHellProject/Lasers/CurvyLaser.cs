using BulletHellProject.Bullets;
using BulletHellProject.Entities;
using BulletHellProject.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BulletHellProject.Lasers
{    
    internal class CurvyLaser
    {
        private Sprite _sprite;
        private Queue<Vector2> _trail;

        private float _trailElementLifespan = 2f;
        private float _launchPeriod = 1f;
        private float _startDequeuingPeriod = 2f;

        public ITargetable Target;

        public Vector2 Position;
        public float Speed = 300f;
        public float Angle;
        public float TurningSpeed = 30f;

        private float _maxElementsInQueue = 100;

        private float _trailPeriod = 0.1f;
        private float _timer = 0f;

        public bool Active;

        public CurvyLaser(Sprite sprite, Vector2 position, ITargetable target)
        {
            this.Active = true;
            this._sprite = sprite;
            this.Position = position;
            this.Target = target;
            if (this.Target != null)
            {
                this.Angle = (this.Position.X - this.Target.Position.X) > 0 ? (float)(-Math.PI / 4) : (float)(-3 * Math.PI / 4);
            }
            else
            {
                this.Angle = (float)(-Math.PI / 2);
            }
                this._trailPeriod = 1 / this.Speed;
            this._maxElementsInQueue = 50000 * this._trailPeriod;
            this._trail = new Queue<Vector2>();
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (Vector2 pos in this._trail)
            {
                this._sprite.Draw(spriteBatch, pos, this.Angle, 1f, Color.White, 0.5f);
            }
        }
        public void Update(float dt)
        {
            this._timer += dt;

            float distanceToTarget = (float) Math.Sqrt(Math.Pow(this.Position.X - this.Target.Position.X, 2) + Math.Pow(this.Position.Y - this.Target.Position.Y, 2));

            if(this._timer >= this._launchPeriod && this._timer < 3f && distanceToTarget > 60)
            {
                // Position update here
                float targetAngle = (float)Math.Atan2(this.Target.Position.Y - this.Position.Y, this.Target.Position.X - this.Position.X);

                float turnRamp = (float) Math.Clamp(this._timer / 0.6f, 0f, 1f);
                float smoothRamp = turnRamp * turnRamp * (3f - 2f * turnRamp);
                float currentTurnSpeed = this.TurningSpeed * smoothRamp;

                float diff = MathHelper.WrapAngle(targetAngle - this.Angle); // Shortest angular difference between the two elements

                this.Angle += Math.Clamp(diff, -currentTurnSpeed * dt, currentTurnSpeed * dt); // The angle is limited by the turning speed of the laser
            }

            Vector2 direction = new Vector2((float)Math.Cos(this.Angle), (float)Math.Sin(this.Angle));
            this.Position += direction * this.Speed * dt;

            // Add element to trail periodically
            if (this.Active && this._timer > this._trailPeriod)
            {
                this._timer += 0;
                this._trail.Enqueue(this.Position);
                
                // Limit the number of elements in the trail
                if(this._trail.Count > this._maxElementsInQueue)
                {
                    this._trail.Dequeue(); // Remove the first entry each time so the trail il moving
                }
            }

            if (this.IsOutOfBound())
            {
                this.Active = false;
            }
        }

        /// <summary>
        /// Checks if the last element of the trail is out of bounds
        /// </summary>
        /// <returns></returns>
        public bool IsOutOfBound()
        {
            return (this._trail.Peek().X - this._sprite.Width / 2 > BulletHell.WindowsWidth || this._trail.Peek().X + this._sprite.Width / 2 < 0 || this._trail.Peek().Y - this._sprite.Height / 2 > BulletHell.WindowsHeight || this._trail.Peek().Y + this._sprite.Height / 2 < 0);
        }
    }
}

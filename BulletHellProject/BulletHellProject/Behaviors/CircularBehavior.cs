using BulletHellProject.Bullets;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Behaviors
{
    internal abstract class CircularBehavior : IMoveBehavior
    {
        protected int RotatingWay;
        protected float RotationSpeed;
        protected Vector2 InitialPosition;      

        /// <summary>
        /// Here the bullet moves circularly
        /// </summary>
        /// <param name="bullet"></param>
        /// <param name="dt"></param>
        /// 
        public void Update(Bullet bullet, float dt)
        {
            bullet.AngularSpeed = this.RotationSpeed; 

            bullet.Angle += RotatingWay * bullet.AngularSpeed * dt;
            bullet.Radius += bullet.RadialSpeed * dt;

            float x = InitialPosition.X + bullet.Radius * (float)Math.Cos(bullet.Angle);
            float y = InitialPosition.Y + bullet.Radius * (float)Math.Sin(bullet.Angle);
            bullet.Position = new Vector2(x, y);
        }
    }
}

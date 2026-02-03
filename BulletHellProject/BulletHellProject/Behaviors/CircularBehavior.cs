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
        protected float Timer;
        protected float RotationSpeed = (float)Math.PI/4;
        protected Vector2 InitialPosition;
        /// <summary>
        /// Here the bullet moves circularly
        /// </summary>
        /// <param name="bullet"></param>
        /// <param name="dt"></param>
        /// 
        public void Update(Bullet bullet, float dt)
        {
            Timer += dt;
            bullet.Angle += RotatingWay * RotationSpeed * dt;
            Vector2 correctedPos = new Vector2(bullet.Speed * dt * (float)Math.Cos(bullet.Angle), bullet.Speed * dt * (float)Math.Sin(bullet.Angle));
            bullet.Position = InitialPosition + correctedPos;
        }
    }
}

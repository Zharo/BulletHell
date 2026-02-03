using BulletHellProject.Bullets;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Behaviors
{
    /// <summary>
    /// The bullet will just follow their course at constant speed
    /// </summary>
    internal class ConstantBehavior : IMoveBehavior
    {
        
        public void Update(Bullet bullet, float dt)
        {
            float x = bullet.Position.X + bullet.RadialSpeed * dt * (float)Math.Cos(bullet.Angle);
            float y = bullet.Position.Y + bullet.RadialSpeed * dt * (float)Math.Sin(bullet.Angle);
            bullet.Position = new Vector2(x, y);
            // Nothing else to do here
        }
    }
}

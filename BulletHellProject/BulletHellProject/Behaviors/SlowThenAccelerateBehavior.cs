using BulletHellProject.Bullets;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Behaviors
{
    internal class SlowThenAccelerateBehavior : IMoveBehavior
    {
        private float _timer;
        private bool _accelerationPhase = false;
        public void Update(Bullet bullet, float dt)
        {
            _timer += dt;

            if ( bullet.RadialSpeed < 10.0f )
            {
                _accelerationPhase = true;
            }

            if (_accelerationPhase)
            {
                bullet.RadialSpeed += _timer;
            }
            else
            {
                bullet.RadialSpeed /= (1 + _timer * 0.005f);
            }
            float x = bullet.Position.X + bullet.RadialSpeed * dt * (float)Math.Cos(bullet.Angle);
            float y = bullet.Position.Y + bullet.RadialSpeed * dt * (float)Math.Sin(bullet.Angle);
            bullet.Position = new Vector2(x, y);
        }
    }
}

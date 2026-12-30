using BulletHellProject.Bullets;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using System.Threading;

namespace BulletHellProject.Behaviors
{
    internal class SlowThenVanishBehavior : IMoveBehavior
    {
        private float _timer;
        private bool _waitPhase = false;

        public void Update(Bullet bullet, float dt)
        {
            _timer += dt;

            if (bullet.RadialSpeed < 50.0f && !_waitPhase)
            {
                _waitPhase = true;
                _timer = 0.0f;
            }

            if (_waitPhase)
            {
                //bullet.RadialSpeed = 0.0f;
            }
            else
            {
                bullet.RadialSpeed /= (1 + _timer * 0.0007f);
            }
            float x = bullet.Position.X + bullet.RadialSpeed * dt * (float)Math.Cos(bullet.Angle);
            float y = bullet.Position.Y + bullet.RadialSpeed * dt * (float)Math.Sin(bullet.Angle);
            bullet.Position = new Vector2(x, y);
        }
    }
}

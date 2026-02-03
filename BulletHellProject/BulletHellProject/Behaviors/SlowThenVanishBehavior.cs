using BulletHellProject.Bullets;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace BulletHellProject.Behaviors
{
    internal class SlowThenVanishBehavior : IMoveBehavior
    {
        private float _timer;
        private float _waitingTime = 0.5f;
        private bool _waitPhase = false;

        public void Update(Bullet bullet, float dt)
        {
            _timer += dt;

            if (bullet.Speed < 10.0f && !_waitPhase)
            {
                _waitPhase = true;
                _timer = 0.0f;
            }

            if (_waitPhase)
            {
                bullet.Speed = 0.0f;

                if (_timer > _waitingTime)
                {
                    bullet.Active = false; // We deactivate the bullet, will be removed by the emitter
                }
            }
            else
            {
                bullet.Speed /= (1 + _timer * 0.0015f);
            }
        }
    }
}

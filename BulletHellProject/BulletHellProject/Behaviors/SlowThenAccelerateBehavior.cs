using BulletHellProject.Bullets;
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

            if ( bullet.Speed < 10.0f )
            {
                _accelerationPhase = true;
            }

            if (_accelerationPhase)
            {
                bullet.Speed += _timer;
            }
            else
            {
                bullet.Speed /= (1 + _timer * 0.005f);
            }
        }
    }
}

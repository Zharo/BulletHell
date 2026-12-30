using BulletHellProject.Emitters;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace BulletHellProject.Patterns
{
    internal class CrossLaserPattern : IPattern
    {
        internal float _timer = 0.0f;
        internal int _parityCheck = 0;
        internal float _fireInterval = 2f;
      
        void IPattern.Fire(Emitter emitter)
        {
            for(int i = 0; i < 4; i++)
            {
                float angle = (float) (2 * i * Math.PI / 4) + _parityCheck * (float) Math.PI/4;
                Vector2 direction = new Vector2((float) Math.Cos(angle), (float) Math.Sin(angle));

                emitter.SpawnLaser(emitter, angle, _parityCheck % 2 == 0 ? Color.Red : Color.Blue, 1f, 450);
            }
        }

        public void Update(float dt, Emitter emitter)
        {
            _timer += dt;

            if (_timer > _fireInterval)
            {
                _timer = 0f;
                _parityCheck = _parityCheck % 2 == 0 ? 1 : 0;
            }
        }

        void IPattern.Update(float dt)
        {
            _timer += dt;

            if (_timer > _fireInterval)
            {
                _timer = 0f;
                _parityCheck = _parityCheck % 2 == 0 ? 1 : 0;
            }
        }
    }
}

using BulletHellProject.Emitters;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Patterns
{
    internal class RandomBallPattern : IPattern
    {
        public void Fire(Emitter emitter)
        {
            // We fire big balls at random distance, angle and random color
        }

        public void Update(float dt)
        {
            throw new NotImplementedException();
        }

        public void Update(float dt, Emitter emitter)
        {
            throw new NotImplementedException();
        }
    }
}

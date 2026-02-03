using BulletHellProject.Emitters;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Patterns
{
    internal class RandomBallPattern : IBulletPattern
    {
        public void Fire(Emitter emitter)
        {
            // We fire big balls at random distance, angle and random color
        }

        public void Update(float dt)
        {
            throw new NotImplementedException();
        }
    }
}

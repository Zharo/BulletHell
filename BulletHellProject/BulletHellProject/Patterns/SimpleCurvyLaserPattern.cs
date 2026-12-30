using BulletHellProject.Emitters;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Patterns
{
    internal class SimpleCurvyLaserPattern : IPattern
    {
        public void Fire(Emitter emitter)
        {
            emitter.SpawnCurvyLaser(emitter, emitter.Target);
        }

        public void Update(float dt)
        {

        }

        public void Update(float dt, Emitter emitter)
        {
            
        }
    }
}

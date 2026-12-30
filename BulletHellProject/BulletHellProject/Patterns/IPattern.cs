using BulletHellProject.Bullets;
using BulletHellProject.Emitters;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Patterns
{
    internal interface IPattern
    {
        public void Fire(Emitter emitter);

        public void Update(float dt);

        public void Update(float dt, Emitter emitter);
    }
}

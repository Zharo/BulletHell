using BulletHellProject.Emitters;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Behaviors
{
    internal interface IMoveEmitterBehavior
    {
        
        public void Update(Emitter emitter, float dt);
    }
}

using BulletHellProject.Bullets;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Behaviors
{
    /// <summary>
    /// The bullet will just follow their course at constant speed
    /// </summary>
    internal class ConstantBehavior : IMoveBehavior
    {
        
        public void Update(Bullet bullet, float dt)
        {
            // Nothing else to do here
        }
    }
}

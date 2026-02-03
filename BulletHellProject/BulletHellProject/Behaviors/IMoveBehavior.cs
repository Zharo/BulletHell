using BulletHellProject.Bullets;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Behaviors
{
    /// <summary>
    /// Interface for many bullet behaviors
    /// It prevents putting to many behavioral parameters in the bullet class which should be restricted to the state of the object
    /// </summary>
    internal interface IMoveBehavior
    {
        public void Update(Bullet bullet, float dt); 
    }
}

using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Behaviors
{
    internal class LeftCircularBehavior : CircularBehavior
    {
        public LeftCircularBehavior() : base() 
        {
            this.RotatingWay = -1;
        }

        public LeftCircularBehavior(float rotationSpeed, Vector2 initialPosition) : base()
        {
            this.RotatingWay = -1;
            this.RotationSpeed = rotationSpeed;
            this.InitialPosition = initialPosition;
        }
    }
}

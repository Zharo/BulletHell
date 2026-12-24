using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Behaviors
{
    internal class RightCircularBehavior : CircularBehavior
    {
        public RightCircularBehavior() : base() 
        {
            this.RotatingWay = 1;
        }

        public RightCircularBehavior(float rotationSpeed, Vector2 initialPosition) : base()
        {
            this.RotatingWay = 1;
            this.RotationSpeed = rotationSpeed;
            this.InitialPosition = initialPosition;
        }
    }
}

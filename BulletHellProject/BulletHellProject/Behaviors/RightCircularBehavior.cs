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
            RotatingWay = 1;
        }

        public RightCircularBehavior(float rotationSpeed, Vector2 initialPosition) : base()
        {
            RotatingWay = 1;
            RotationSpeed = rotationSpeed;
            InitialPosition = initialPosition;
        }
    }
}

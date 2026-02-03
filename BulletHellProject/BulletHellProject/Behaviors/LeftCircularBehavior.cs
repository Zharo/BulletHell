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
            RotatingWay = -1;
        }

        public LeftCircularBehavior(float rotationSpeed, Vector2 initialPosition) : base()
        {
            RotatingWay = -1;
            RotationSpeed = rotationSpeed;
            InitialPosition = initialPosition;
        }
    }
}

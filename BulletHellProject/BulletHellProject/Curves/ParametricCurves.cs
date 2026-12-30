using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Curves
{
    /// <summary>
    /// Contains various parametric curves for fancy movements
    /// </summary>
    internal static class ParametricCurves
    {
        public static Func<float, Vector2> myCurve()
        {
            return t => { return Vector2.One; };
        }
    }
}

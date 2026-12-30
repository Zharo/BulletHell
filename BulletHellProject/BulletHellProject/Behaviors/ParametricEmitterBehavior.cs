using BulletHellProject.Bullets;
using BulletHellProject.Emitters;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace BulletHellProject.Behaviors
{
    internal class ParametricEmitterBehavior : IMoveEmitterBehavior
    {
        private Vector2 _origin;
        private float _duration;
        private float _timer;
        private bool _loop; // If the movement should loop
        private Func<float, Vector2> _curve;

        public ParametricEmitterBehavior(Vector2 origin, float duration, Func<float, Vector2> curve, bool loop = false) 
        {
            this._origin = origin;
            this._duration = duration;
            this._curve = curve;
            this._loop = loop;
        }
        public void Update(Emitter emitter, float dt)
        {
            this._timer += dt;
            float t = this._timer / this._duration;

            if (this._loop)
            {
                t = t % 1;
            }
            else
            {
                t = Math.Clamp(t, 0f, 1f);
            }

            emitter.Position = _origin + this._curve(t);
        }
    }
}

using BulletHellProject.Emitters;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BulletHellProject.Behaviors
{
    internal class EasedEmitterBehavior : IMoveEmitterBehavior
    {
        private float _timer;
        private float _duration;

        public EasedEmitterBehavior(float duration) 
        {
            this._timer = 0;
            this._duration = duration;
        }
        public void Update(Emitter emitter, float dt)
        {
            this._timer += dt;

            if (emitter.Destination != default(Vector2))
            {
                Vector2 directionVector = emitter.Destination - emitter.StartPosition;
                float t = Math.Min(this._timer / this._duration, 1.0f);

                float easedT = (t * t * (3 - 2 * t));

                if (this._timer < this._duration)
                {
                    emitter.Position = emitter.StartPosition + (emitter.Destination - emitter.StartPosition) * easedT;
                }
            }
        }
    }
}

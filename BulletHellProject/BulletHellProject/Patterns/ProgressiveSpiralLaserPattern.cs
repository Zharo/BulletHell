using BulletHellProject.Emitters;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Patterns
{
    internal class ProgressiveSpiralLaserPattern : IPattern
    {
        private int _nbLasers = 20;
        private int _increment = 0;
        private float _timer = 0;
        private float _firingInterval = 0.5f;
        private bool _loop = false;

        public ProgressiveSpiralLaserPattern(bool loop = false)
        {
            this._loop = loop;
        }

        public void Fire(Emitter emitter)
        {
        }

        public void Update(float dt) {}

        public void Update(float dt, Emitter emitter)
        {
            this._timer += dt;
            while(emitter != default(Emitter) && this._increment < this._nbLasers && this._timer > this._firingInterval)
            {
                float angle = (float)(2 * this._increment * Math.PI / this._nbLasers);

                Vector2 direction = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
                Vector2 positionOffset = 50 * direction;

                emitter.SpawnLaser(emitter, angle, Color.DarkViolet, 0.7f, 550, positionOffset);
                   
                this._timer = 0;
                this._increment = this._loop ? (this._increment + 1) % this._nbLasers : (this._increment + 1);
            }
        }
    }
}

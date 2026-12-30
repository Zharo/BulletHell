using BulletHellProject.Behaviors;
using BulletHellProject.Emitters;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Patterns
{
    /// <summary>
    /// Here we alternate with ball and kunai circle all around the emitter
    /// </summary>
    internal class CircularWavesPattern : IPattern
    {
        private float _timer;
        private int _parityChecker = 0;
        private int _bulletsPerWave = 32;

        public void Fire(Emitter emitter)
        {          
            for(int i = 0; i < _bulletsPerWave; i++)
            {
                emitter.SpawnBullet(emitter.Position, (float)(2 * Math.PI / _bulletsPerWave)*i + (float)(Math.PI / _bulletsPerWave)*_parityChecker, (float)(2 * Math.PI / _bulletsPerWave) * i + (float)(Math.PI / _bulletsPerWave) - (float)(Math.PI/4) * _parityChecker + (float)Math.PI/2, _parityChecker == 0 ? "ball" : "kunai", _parityChecker == 0 ? Color.Pink : Color.DarkBlue, _parityChecker == 0 ? 1.0f : 0.3f, new SlowThenVanishBehavior());
            }
            UpdateParityChecker();
        }

        public void Update(float dt)
        {
            _timer += dt;
        }

        public void Update(float dt, Emitter emitter)
        {
            
        }

        /// <summary>
        /// Everytime we fire a bullet, it is either an even or an odd one, and we have to increment to modify the pattern behavior. Even waves are balls, odds are kunai
        /// </summary>
        public void UpdateParityChecker()
        {
            _parityChecker = (_parityChecker + 1) % 2;
        }
    }
}

using BulletHellProject.Behaviors;
using BulletHellProject.Emitters;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Patterns
{
    internal class CircularRotatingWavesPattern : IPattern
    {
        private float _timer;
        private int _parityChecker = 0;
        private int _bulletsPerWave = 16;

        /// <summary>
        /// We fire waves of big ball rotating clockwise or anti clockwise depending on parity checker
        /// </summary>
        /// <param name="emitter"></param>
        public void Fire(Emitter emitter)
        {
            for (int i = 0; i < _bulletsPerWave; i++)
            {
                //emitter.SpawnBullet(emitter.Position, (float)(2 * Math.PI / _bulletsPerWave) * i + (float)(Math.PI / _bulletsPerWave) * _parityChecker, (float)(2 * Math.PI / _bulletsPerWave) * i + (float)(Math.PI / _bulletsPerWave) * _parityChecker + (float)Math.PI / 2, "bigball", _parityChecker == 0 ? Color.Red : Color.Orange, _parityChecker == 0 ? new LeftCircularBehavior((float)Math.PI/4, emitter.Position) : new RightCircularBehavior((float)Math.PI / 4, emitter.Position));
                emitter.SpawnBullet(emitter.Position, (float)(2 * Math.PI / _bulletsPerWave) * i + (float)(Math.PI / _bulletsPerWave) * _parityChecker, "bigball", Color.White, _parityChecker == 0 ? Color.Red : Color.Orange, _parityChecker == 0 ? new LeftCircularBehavior((float)Math.PI / 8, emitter.Position) : new RightCircularBehavior((float)Math.PI / 8, emitter.Position));
            }
            UpdateParityChecker();
        }

        public void Update(float dt)
        {
            _timer += dt;
        }

        public void Update(float dt, Emitter emitter)
        {
            throw new NotImplementedException();
        }

        public void UpdateParityChecker()
        {
            _parityChecker = (_parityChecker + 1) % 2;
        }
    }
}

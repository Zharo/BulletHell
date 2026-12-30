using BulletHellProject.Behaviors;
using BulletHellProject.Bullets;
using BulletHellProject.Emitters;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace BulletHellProject.Patterns
{
    internal class SpiralPattern : IPattern
    {
        private float _timer;

        private float _backwardsTimer;

        private float _backwardsStartAngle;

        private int _parityChecker;

        private Color[] _colors;

        private float _angularSpeed;

        private float _angle;

        public SpiralPattern() 
        {
            _timer = 0.0f;
            _backwardsTimer = 2.5f;
            _angularSpeed = (float)Math.PI;
            _backwardsStartAngle = 0.0f;
            _parityChecker = 0;
            _colors = new Color[7] { Color.Red, Color.Orange, Color.Yellow, Color.Green, Color.LightBlue, Color.DarkBlue, Color.Pink};
            _angle = _backwardsStartAngle + (_timer * _angularSpeed);
        }

        public void Fire(Emitter emitter)
        {
            // Angle towards which the bullet will be thrown
            _angle = _backwardsStartAngle + (_timer * _angularSpeed);

            emitter.SpawnBullet(emitter.Position, _angle, "ball", Color.White, _colors[_parityChecker], new SlowThenAccelerateBehavior());

            // We shoot a bullet on the opposite side aswell (more BULLETS)
            emitter.SpawnBullet(emitter.Position, _angle + (float)Math.PI, "ball", Color.White, _colors[(_parityChecker + 3) % 7], new SlowThenAccelerateBehavior());

            UpdateParityChecker();
        }

        public void UpdateParityChecker()
        {
            _parityChecker = (_parityChecker + 1) % 7;
        }

        public void Update(float dt)
        {
            _timer += dt;

            if(_timer > _backwardsTimer)
            {
                if(_backwardsStartAngle == 0.0f)
                {
                    _backwardsStartAngle = _angle;
                }
                else
                {
                    _backwardsStartAngle = 0.0f;
                }
                _angularSpeed *= -1;
                _timer = 0.0f;
            }
        }

        public void Update(float dt, Emitter emitter)
        {
            throw new NotImplementedException();
        }
    }
}

using BulletHellProject.Behaviors;
using BulletHellProject.Bullets;
using BulletHellProject.Patterns;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace BulletHellProject.Emitters
{
    internal class Emitter
    {
        private IBulletPattern _bulletPattern;

        private BulletFactory _bulletFactory;

        public Vector2 Position { get; }

        private List<Bullet> _bulletPool;

        private float _timer;

        private float _interval;

        public Emitter() { }

        public Emitter(Vector2 position, BulletFactory bulletFactory) 
        {
            _bulletPattern = new SpiralPattern();
            _timer = 0.0f;
            _interval = 0.1f;
            _bulletPool = new List<Bullet>();
            _bulletFactory = bulletFactory;
            Position = position;
        }

        public Emitter(Vector2 position, BulletFactory bulletFactory, float fireRate)
        {
            _bulletPattern = new SpiralPattern();
            _timer = 0.0f;
            _interval = 1/fireRate;
            _bulletPool = new List<Bullet>();
            _bulletFactory = bulletFactory;
            Position = position;
        }

        /// <summary>
        /// Spawns a bullet at the given position with the given angle
        /// </summary>
        /// <param name="position"></param>
        /// <param name="angle"></param>
        /// <param name="type"></param>
        /// <param name="color"></param>
        /// <param name="behavior"></param>
        public void SpawnBullet(Vector2 position, float angle, string type, Color coreColor, IMoveBehavior behavior)
        {
            Bullet bullet = _bulletFactory.Create(type, coreColor, position, angle, behavior);
            _bulletPool.Add(bullet);
        }

        public void SpawnBullet(Vector2 position, float angle, string type, Color coreColor, Color haloColor, IMoveBehavior behavior)
        {
            Bullet bullet = _bulletFactory.Create(type, coreColor, haloColor, position, angle, behavior);
            _bulletPool.Add(bullet);
        }

        /// <summary>
        /// Spawns a bullet at the given position with the given angle and sprite angle
        /// </summary>
        /// <param name="position"></param>
        /// <param name="angle"></param>
        /// <param name="spriteAngle"></param>
        /// <param name="type"></param>
        /// <param name="color"></param>
        /// <param name="behavior"></param>
        public void SpawnBullet(Vector2 position, float angle, float spriteAngle, string type, Color coreColor, IMoveBehavior behavior)
        {
            Bullet bullet = _bulletFactory.Create(type, coreColor, position, angle, spriteAngle, behavior);
            _bulletPool.Add(bullet);
        }

        public void SpawnBullet(Vector2 position, float angle, float spriteAngle, string type, Color coreColor, Color haloColor, IMoveBehavior behavior)
        {
            Bullet bullet = _bulletFactory.Create(type, coreColor, haloColor, position, angle, spriteAngle, behavior);
            _bulletPool.Add(bullet);
        }

        /// <summary>
        /// Allows to remove all bullets from the screen when needed
        /// </summary>
        public void ClearBullets()
        {
            _bulletPool.Clear();
        }

        /// <summary>
        /// Update bullets behavior and create a new bullet every _interval 
        /// </summary>
        /// <param name="dt"></param>
        public void Update(float dt)
        {
            _timer += dt;

            if(_timer > _interval)
            {
                // Fire a bullet at the emitter position intially
                _bulletPattern.Fire(this);

                // Reset timer
                _timer = 0;
            }

            _bulletPattern.Update(dt);

            for(int i = _bulletPool.Count-1; i >= 0; i--)
            {
                _bulletPool[i].Update(dt);
                if(_bulletPool[i].IsOutOfBound() || !_bulletPool[i].Active)
                    _bulletPool.RemoveAt(i);
            }
        }

        /// <summary>
        /// Draws the core of the bullet
        /// </summary>
        /// <param name="spriteBatch"></param>
        public void DrawCore(SpriteBatch spriteBatch)
        {
            foreach (Bullet bullet in _bulletPool)
            {
                bullet.DrawCore(spriteBatch);
            }
        }

        /// <summary>
        /// Draws the halo of the bullet
        /// </summary>
        /// <param name="spriteBatch"></param>
        public void DrawHalo(SpriteBatch spriteBatch)
        {
            foreach (Bullet bullet in _bulletPool)
            {
                bullet.DrawHalo(spriteBatch);
            }
        }
    }
}

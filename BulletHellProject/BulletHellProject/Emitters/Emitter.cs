using BulletHellProject.Behaviors;
using BulletHellProject.Bullets;
using BulletHellProject.Lasers;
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

        private LaserFactory _laserFactory;

        public Vector2 Position { get; }

        private List<Bullet> _bulletPool;

        private List<Laser> _laserPool;

        private float _timer;

        private float _interval;

        public Emitter() {}

        public Emitter(Vector2 position, BulletFactory bulletFactory, LaserFactory laserFactory, float fireRate)
        {
            this._bulletPattern = new SpiralPattern();
            this._timer = 0.0f;
            this._interval = 1 / fireRate;
            this._bulletPool = new List<Bullet>();
            this._bulletFactory = bulletFactory;
            this._laserPool = new List<Laser>();
            this._laserFactory = laserFactory;
            this.Position = position;
        }

        public Emitter(Vector2 position, BulletFactory bulletFactory, LaserFactory laserFactory) : this(position, bulletFactory, laserFactory, 10) {}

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
            this._bulletPool.Add(bullet);
        }

        public void SpawnBullet(Vector2 position, float angle, string type, Color coreColor, Color haloColor, IMoveBehavior behavior)
        {
            Bullet bullet = _bulletFactory.Create(type, coreColor, haloColor, position, angle, behavior);
            this._bulletPool.Add(bullet);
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
            this._bulletPool.Add(bullet);
        }

        public void SpawnBullet(Vector2 position, float angle, float spriteAngle, string type, Color coreColor, Color haloColor, IMoveBehavior behavior)
        {
            Bullet bullet = _bulletFactory.Create(type, coreColor, haloColor, position, angle, spriteAngle, behavior);
            this._bulletPool.Add(bullet);
        }

        public void SpawnLaser(Vector2 position, float angle, Color color, float scale, float maxLength)
        {
            Laser laser = _laserFactory.Create(color, position, angle, scale, maxLength);
            this._laserPool.Add(laser);
        }

        /// <summary>
        /// Allows to remove all bullets from the screen when needed
        /// </summary>
        public void ClearBullets()
        {
            this._bulletPool.Clear();
        }

        public void ClearLasers()
        {
            this._laserPool.Clear();
        }

        /// <summary>
        /// Update bullets behavior and create a new bullet every _interval 
        /// </summary>
        /// <param name="dt"></param>
        public void Update(float dt)
        {
            this._timer += dt;

            if(this._timer > this._interval)
            {
                // Fire a bullet at the emitter position intially
                this._bulletPattern.Fire(this);

                // Reset timer
                this._timer = 0;
            }

            // TODO : Remove
            if(this._timer > this._interval/2 && this._timer < this._interval/2 + 0.001f)
            {
                this.SpawnLaser(this.Position, (float)Math.PI * Random.Shared.Next() / 8, Random.Shared.Next()%2 == 0 ? Color.Cyan : Color.Red, 1f, 600);
            }

            this._bulletPattern.Update(dt);

            for(int i = this._bulletPool.Count-1; i >= 0; i--)
            {
                this._bulletPool[i].Update(dt);
                if(this._bulletPool[i].IsOutOfBound() || !this._bulletPool[i].Active)
                    this._bulletPool.RemoveAt(i);
            }

            for(int j = this._laserPool.Count-1; j >= 0; j--)
            {
                this._laserPool[j].Update(dt);
                if (!this._laserPool[j].Active)
                {
                    this._laserPool.RemoveAt(j);
                }
            }
        }

        /// <summary>
        /// Draws the core of the bullet
        /// </summary>
        /// <param name="spriteBatch"></param>
        public void DrawCore(SpriteBatch spriteBatch)
        {
            foreach (Bullet bullet in this._bulletPool)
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
            foreach (Bullet bullet in this._bulletPool)
            {
                bullet.DrawHalo(spriteBatch);
            }
        }

        public void DrawLasers(SpriteBatch spriteBatch, float time)
        {
            foreach (Laser laser in this._laserPool)
            {
                laser.Draw(spriteBatch, time);
            }
        }
    }
}

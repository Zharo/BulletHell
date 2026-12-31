using BulletHellProject.Behaviors;
using BulletHellProject.Bullets;
using BulletHellProject.Emitters;
using BulletHellProject.Entities;
using BulletHellProject.Lasers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace BulletHellProject.Management
{
    /// <summary>
    /// Global pool for all projectiles (laser, curvy lasers, bullet)
    /// </summary>
    internal class ProjectileManager
    {
        private List<Bullet> _bulletPool;
        private List<Laser> _laserPool;
        private List<CurvyLaser> _curvyLaserPool;

        private BulletFactory _bulletFactory;
        private LaserFactory _laserFactory;
        private CurvyLaserFactory _curvyLaserFactory;

        public ProjectileManager(BulletFactory bulletFactory, LaserFactory laserFactory, CurvyLaserFactory curvyLaserFactory)
        {
            this._bulletFactory = bulletFactory;
            this._laserFactory = laserFactory;
            this._curvyLaserFactory = curvyLaserFactory;

            this._bulletPool = new List<Bullet>();
            this._laserPool = new List<Laser>();
            this._curvyLaserPool = new List<CurvyLaser>();
        }

        public void Update(float dt)
        {
            for (int i = this._bulletPool.Count - 1; i >= 0; i--)
            {
                this._bulletPool[i].Update(dt);
                if (this._bulletPool[i].IsOutOfBound() || !this._bulletPool[i].Active)
                    this._bulletPool.RemoveAt(i);
            }

            for (int j = this._laserPool.Count - 1; j >= 0; j--)
            {
                this._laserPool[j].Update(dt);
                if (!this._laserPool[j].Active)
                {
                    this._laserPool.RemoveAt(j);
                }
            }

            for (int j = this._curvyLaserPool.Count - 1; j >= 0; j--)
            {
                this._curvyLaserPool[j].Update(dt);
                if (!this._curvyLaserPool[j].Active)
                {
                    this._curvyLaserPool.RemoveAt(j);
                }
            }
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
            this._bulletPool.Add(bullet);
        }
        public void SpawnBullet(Vector2 position, float angle, string type, Color coreColor, float scale, IMoveBehavior behavior)
        {
            Bullet bullet = _bulletFactory.Create(type, coreColor, position, angle, scale, behavior);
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

        public void SpawnBullet(Vector2 position, float angle, float spriteAngle, string type, Color coreColor, float scale, IMoveBehavior behavior)
        {
            Bullet bullet = _bulletFactory.Create(type, coreColor, position, angle, spriteAngle, scale, behavior);
            this._bulletPool.Add(bullet);
        }

        public void SpawnBullet(Vector2 position, float angle, float spriteAngle, string type, Color coreColor, Color haloColor, IMoveBehavior behavior)
        {
            Bullet bullet = _bulletFactory.Create(type, coreColor, haloColor, position, angle, spriteAngle, behavior);
            this._bulletPool.Add(bullet);
        }

        public void SpawnLaser(Vector2 position, float angle, Color color, float scale, float maxLength, float lifespan)
        {
            Laser laser = _laserFactory.Create(color, position, angle, scale, maxLength, lifespan);
            this._laserPool.Add(laser);
        }

        public void SpawnLaser(Vector2 position, float angle, Color color, float scale, float maxLength)
        {
            Laser laser = _laserFactory.Create(color, position, angle, scale, maxLength);
            this._laserPool.Add(laser);
        }

        public void SpawnLaser(Emitter referenceEmitter, float angle, Color color, float scale, float maxLength, bool active = true)
        {
            Laser laser = _laserFactory.Create(color, referenceEmitter, angle, scale, maxLength, active);
            this._laserPool.Add(laser);
        }

        public void SpawnLaser(Emitter referenceEmitter, float angle, Color color, float scale, float maxLength, Vector2 positionOffset, bool active = true)
        {
            Laser laser = _laserFactory.Create(color, referenceEmitter, angle, scale, maxLength, positionOffset, active);
            this._laserPool.Add(laser);
        }

        public void SpawnCurvyLaser(Emitter referenceEmitter, ITargetable target)
        {
            CurvyLaser curvyLaser = _curvyLaserFactory.Create(referenceEmitter.Position, target);
            this._curvyLaserPool.Add(curvyLaser);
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

        public void ClearCurvyLasers()
        {
            this._curvyLaserPool.Clear();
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

            foreach(CurvyLaser curvyLaser in this._curvyLaserPool)
            {
                curvyLaser.Draw(spriteBatch);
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

        /// <summary>
        /// Checks if a player touched any projectile in the game
        /// </summary>
        /// <param name="position"></param>
        /// <param name="hitbox"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        internal bool CheckEnemyProjectileHit(Vector2 playerPosition, Rectangle playerHitbox)
        {
            bool isHit = false;

            foreach (Bullet bullet in this._bulletPool)
            {
                if (bullet.Hitbox.Intersects(playerHitbox))
                {
                    isHit = true;
                    break;
                }
            }
            
            // TODO : Manage the Laser collisions (project the player position as if it was in the laser basis, so the laser can have a rectangle hitbox)
            
            // TODO : Manage the CurvyLasers collisions

            return isHit;
        }
    }
}

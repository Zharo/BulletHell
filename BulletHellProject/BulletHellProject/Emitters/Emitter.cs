using BulletHellProject.Behaviors;
using BulletHellProject.Bullets;
using BulletHellProject.Entities;
using BulletHellProject.Lasers;
using BulletHellProject.Management;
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
        // Patterns 
        private IPattern _bulletPattern;
        private IPattern _laserPattern;
        private IPattern _curvyLaserPattern;

        // Target
        public ITargetable Target;

        // Emitter behavior
        private IMoveEmitterBehavior _emitterBehavior;

        // Physical properties
        public Vector2 Position;
        public float Angle = 0f;
        public float AngularSpeed = 0f;
        public float Radius; // Distance from parent if any
        public float MovementDuration; // Duration of the movement of the emitter

        // States 
        private bool _isFiring = false;
        private bool _isSpinning = false;

        // References
        public Vector2 Destination;
        public Vector2 StartPosition;

        // Projectile manager
        private readonly ProjectileManager _projectileManager;

        // Time properties
        private float _bulletTimer;
        private float _laserTimer;
        private float _curvyLaserTimer;
        private float _movementTimer;
        private float _laserInterval = 2f;
        private float _bulletInterval;
        private float _curvyLaserInterval = 2f;

        public Emitter() {}
        public Emitter(Vector2 position, ProjectileManager projectileManager, float fireRate, ITargetable target, IPattern bulletPattern, IPattern laserPattern, IPattern curvyLaserPattern)
        {
            this._bulletPattern = bulletPattern;
            this._laserPattern = laserPattern;
            this._curvyLaserPattern = curvyLaserPattern;
            this._bulletTimer = 0.0f;
            this._bulletInterval = 1 / fireRate;
            this._projectileManager = projectileManager;
            this.Position = position;

            this.Target = target;
        }

        public Emitter(Vector2 position, ProjectileManager projectileManager, float fireRate, IPattern bulletPattern, IPattern laserPattern)
        {
            this._bulletPattern = bulletPattern;
            this._laserPattern = laserPattern;
            this._bulletTimer = 0.0f;
            this._bulletInterval = 1 / fireRate; 
            this._projectileManager = projectileManager;
            this.Position = position;
        }

        public Emitter(Vector2 position, ProjectileManager projectileManager, float fireRate) : this(position, projectileManager, fireRate, new CircularWavesPattern(), new CrossLaserPattern()) {}

        public Emitter(Vector2 position, ProjectileManager projectileManager) : this(position, projectileManager, 10) {}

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
            this._projectileManager.SpawnBullet(position, angle, type, coreColor, behavior);
        }
        public void SpawnBullet(Vector2 position, float angle, string type, Color coreColor, float scale, IMoveBehavior behavior)
        {
            this._projectileManager.SpawnBullet(position, angle, type, coreColor, scale, behavior);
        }
        public void SpawnBullet(Vector2 position, float angle, string type, Color coreColor, Color haloColor, IMoveBehavior behavior)
        {
            this._projectileManager.SpawnBullet(position, angle, type, coreColor, haloColor, behavior);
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
            this._projectileManager.SpawnBullet(position, angle, spriteAngle, type, coreColor, behavior);  
        }

        public void SpawnBullet(Vector2 position, float angle, float spriteAngle, string type, Color coreColor, float scale, IMoveBehavior behavior)
        {
            this._projectileManager.SpawnBullet(position, angle, spriteAngle, type, coreColor, scale, behavior);
        }

        public void SpawnBullet(Vector2 position, float angle, float spriteAngle, string type, Color coreColor, Color haloColor, IMoveBehavior behavior)
        {
            this._projectileManager.SpawnBullet(position, angle, spriteAngle, type, coreColor,haloColor, behavior);
        }

        public void SpawnLaser(Vector2 position, float angle, Color color, float scale, float maxLength, float lifespan)
        {
            this._projectileManager.SpawnLaser(position, angle, color, scale, maxLength, lifespan);
        }

        public void SpawnLaser(Vector2 position, float angle, Color color, float scale, float maxLength)
        {
            this._projectileManager.SpawnLaser(position, angle, color, scale, maxLength);
        }

        public void SpawnLaser(Emitter referenceEmitter, float angle, Color color, float scale, float maxLength, bool active = true)
        {
            this._projectileManager.SpawnLaser(referenceEmitter, angle, color, scale, maxLength, active);
        }

        public void SpawnLaser(Emitter referenceEmitter, float angle, Color color, float scale, float maxLength, Vector2 positionOffset, bool active = true)
        {
            this._projectileManager.SpawnLaser(referenceEmitter, angle, color, scale, maxLength, positionOffset, active);
        }
        
        public void SpawnCurvyLaser(Emitter referenceEmitter, ITargetable target)
        {
            this._projectileManager.SpawnCurvyLaser(referenceEmitter, target);
        }

        public void StartFiring()
        {
            this._isFiring = true;
        }

        public void StopFiring()
        {
            this._isFiring = false;
        }

        /// <summary>
        /// Move the emitter to the given position in the required duration using the given movement behavior
        /// </summary>
        /// <param name="position"></param>
        public void MoveTo(Vector2 position, float duration, IMoveEmitterBehavior behavior)
        {
            this._movementTimer = 0;
            this.StartPosition = this.Position;
            this.Destination = position;
            this.MovementDuration = duration;
            this._emitterBehavior = behavior;
        }

        public void StartSpinning(float angularSpeed, bool clockWise = true)
        {
            this._isSpinning = true;
            this.AngularSpeed = angularSpeed * (clockWise ? 1 : -1);
        }

        public void StopSpinning()
        {
            this._isSpinning = false;
            this.AngularSpeed = 0f;
        }

        /// <summary>
        /// Update bullets behavior and create a new bullet every _interval 
        /// </summary>
        /// <param name="dt"></param>
        public void Update(float dt)
        {
            this._bulletTimer += dt;
            this._laserTimer += dt;
            this._curvyLaserTimer += dt;
            this._movementTimer += dt;

            // Movement logic
            
            if(this._emitterBehavior != default(IMoveEmitterBehavior))
            {
                this._emitterBehavior.Update(this,dt);
            }

            // Rotation logic

            if (this._isSpinning)
            {
                this.Angle += this.AngularSpeed * dt;
            }

            // Firing logic

            if (this._isFiring)
            {
                if (this._bulletPattern != null && this._bulletTimer > this._bulletInterval)
                {
                    this._bulletPattern.Fire(this);
                    this._bulletTimer = 0;
                }

                if (this._laserPattern != null && this._laserTimer > this._laserInterval)
                {
                    this._laserPattern.Fire(this);
                    this._laserTimer = 0;
                }

                if (this._curvyLaserPattern != null && this._curvyLaserTimer > this._curvyLaserInterval)
                {
                    this._curvyLaserPattern.Fire(this);
                    this._curvyLaserTimer = 0;
                }
            }

            // Patterns logic

            if (this._bulletPattern != null)
            {
                this._bulletPattern.Update(dt);
            }
            
            if(this._laserPattern != null && this._isFiring)
            {
                this._laserPattern.Update(dt, this);
            }

            if (this._curvyLaserPattern != null)
            {
                this._curvyLaserPattern.Update(dt);
            }
        }       
    }
}

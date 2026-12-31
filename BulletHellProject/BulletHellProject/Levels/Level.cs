using BulletHellProject.Behaviors;
using BulletHellProject.Bullets;
using BulletHellProject.Emitters;
using BulletHellProject.Entities;
using BulletHellProject.Graphics;
using BulletHellProject.Lasers;
using BulletHellProject.Management;
using BulletHellProject.Patterns;
using BulletHellProject.Time;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Levels
{
    internal class Level
    {
        private Timeline _timeline;

        private BulletFactory _bulletFactory;
        private LaserFactory _laserFactory;
        private CurvyLaserFactory _curvyLaserFactory;

        private List<Emitter> _emitters;

        private int _screenWidth, _screenHeight;

        private ProjectileManager _projectileManager;

        private float _timer = 0.0f;

        private ITargetable _player;

        // TODO : Create main class and sub class for the different levels (interface ?)
        public Level(BulletFactory bulletFactory, LaserFactory laserFactory, CurvyLaserFactory curvyLaserFactory, ITargetable player, int screenWidth, int screenHeight) 
        {
            this._bulletFactory = bulletFactory;
            this._laserFactory = laserFactory;
            this._curvyLaserFactory = curvyLaserFactory;

            _emitters = new List<Emitter>();

            this._screenWidth = screenWidth;
            this._screenHeight = screenHeight;

            this._projectileManager = new ProjectileManager(bulletFactory, laserFactory, curvyLaserFactory);

            this._player = player;

            this._timeline = new Timeline()
                .Do(() =>
                {
                    _emitters.Add(new Emitter(new Vector2(100, 100), _projectileManager, 1, null, new CrossLaserPattern()));
                    _emitters.Add(new Emitter(new Vector2(screenWidth / 2, screenHeight / 2), _projectileManager, 10, new SpiralPattern(), null));
                    _emitters.Add(new Emitter(new Vector2(screenWidth - 100, 100), _projectileManager, 1, null, new CrossLaserPattern()));

                    foreach (var emitter in _emitters)
                    {
                       emitter.StartFiring();
                    }
                })
                .Wait(2f)
                .Do(() =>
                {
                    _emitters[0].MoveTo(new Vector2(screenWidth - 100, screenHeight - 100), 2f, new EasedEmitterBehavior(2f));
                    _emitters[2].MoveTo(new Vector2(100, screenHeight - 100), 2f, new EasedEmitterBehavior(2f));
                })
                .Wait(2f)
                .Do(() =>
                {
                    _emitters[0].StartSpinning((float)(2 * Math.PI / 4));
                    _emitters[2].StartSpinning((float)(2 * Math.PI / 4), false);
                })
                .Wait(1f)
                .Do(() =>
                {
                    _emitters[0].StartSpinning((float)(2 * Math.PI / 4), false);
                    _emitters[2].StartSpinning((float)(2 * Math.PI / 4));

                    _emitters[0].MoveTo(new Vector2(screenWidth - 100, 100), 2f, new ConstantEmitterBehavior(2f));
                    _emitters[2].MoveTo(new Vector2(100, 100), 2f, new ConstantEmitterBehavior(2f));
                })
                .Wait(2.5f)
                .Do(() =>
                {
                    _emitters[0].StartSpinning((float)(2 * Math.PI / 4));
                    _emitters[2].StartSpinning((float)(2 * Math.PI / 4), false);

                    _emitters[0].MoveTo(new Vector2(screenWidth - 100, screenHeight - 100), 2f, new ConstantEmitterBehavior(2f));
                    _emitters[2].MoveTo(new Vector2(100, screenHeight - 100), 2f, new ConstantEmitterBehavior(2f));
                })
                .Wait(2.5f)
                .Do(() =>
                {
                    for (int i = this._emitters.Count - 1; i >= 0; i--)
                    {
                        this._emitters[i].StopFiring();
                        this._emitters[i].StopSpinning();
                    }
                })
                .Wait(1f)
                .Do(() =>
                {
                    _emitters.Add(new Emitter(new Vector2(screenWidth / 2, screenHeight / 2), _projectileManager, 1, null, new ProgressiveSpiralLaserPattern(true)));
                    this._emitters[3].StartFiring();
                })
                .Wait(5f)
                .Do(() =>
                {
                    this._emitters.Add(new Emitter(new Vector2(screenWidth / 4, screenHeight / 2), _projectileManager, 1, null, new CircularWavesPattern()));
                    this._emitters.Add(new Emitter(new Vector2(3*screenWidth / 4, screenHeight / 2), _projectileManager, 1, null, new CircularWavesPattern()));
                    this._emitters[4].StartFiring();
                    this._emitters[5].StartFiring();
                })
                .Wait(15f)
                .Do(() =>
                {
                    this._emitters[3].StopFiring();
                    this._emitters[4].StopFiring();
                    this._emitters[5].StopFiring();
                })
                .Do(() =>
                {
                    this._emitters.Add(new Emitter(new Vector2(screenWidth / 2, screenHeight / 2), _projectileManager, 1, player, null, null, new SimpleCurvyLaserPattern()));
                    this._emitters[6].StartFiring();
                }
                );

        }

        public void ManageCollisions()
        {
            if(this._player.IsAlive && !this._player.IsHit)
            {
                if(this._projectileManager.CheckEnemyProjectileHit(this._player.Position, this._player.Hitbox))
                {
                    this._player.OnHit();
                }
            }
        }

        public void RenderHalo(SpriteBatch spriteBatch, GameTime gameTime)
        {
            this._projectileManager.DrawHalo(spriteBatch);
            this._projectileManager.DrawLasers(spriteBatch, (float)gameTime.TotalGameTime.TotalSeconds);
        }

        public void RenderCore(SpriteBatch spriteBatch)
        {
            this._projectileManager.DrawCore(spriteBatch);  
        }

        public void Update(float dt)
        {
            this._timeline.Update(dt);

            this._projectileManager.Update(dt);

            foreach (var emitter in _emitters)
            {
                emitter.Update(dt);
            }       

            this._timer += dt;

            this.ManageCollisions();
        }
    }
}

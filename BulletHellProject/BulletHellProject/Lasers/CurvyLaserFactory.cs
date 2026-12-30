using BulletHellProject.Entities;
using BulletHellProject.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BulletHellProject.Lasers
{
    internal class CurvyLaserFactory
    {
        private TextureAtlas _atlas;
        public CurvyLaserFactory(TextureAtlas atlas) 
        {
            this._atlas = atlas;
        }

        public CurvyLaser Create(Vector2 position, ITargetable target)
        {
            Sprite sprite = this._atlas.CreateSprite("ball");
            return new CurvyLaser(sprite, position, target);
        }
    }
}

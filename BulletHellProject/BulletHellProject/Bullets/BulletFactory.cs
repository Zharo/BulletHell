using BulletHellProject.Behaviors;
using BulletHellProject.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Bullets
{
    /// <summary>
    /// Class to centralize the dependencies for bullets
    /// </summary>
    internal class BulletFactory
    {
        private TextureAtlas _textureAtlas;

        public BulletFactory() { }

        public BulletFactory(TextureAtlas textureatlas)
        {
            _textureAtlas = textureatlas;
        }

        public Bullet Create(string type, string color, Vector2 initPos, float angle)
        {
            Sprite bulletSprite = _textureAtlas.CreateSprite(type + color);
            Bullet bullet = new Bullet();

            if (bulletSprite != null)
            {
                bullet = new Bullet(bulletSprite, type, color, initPos.X, initPos.Y, angle);
            }
            else
            {
                throw new Exception($"Problem creating bullet sprite : does region {type+color} exist ?");
            }

            return bullet;
        }

        public Bullet Create(string type, string color, Vector2 initPos, float angle, IMoveBehavior behavior)
        {
            Sprite bulletSprite = _textureAtlas.CreateSprite(type + color);

            // Here we hardcode the halo sprite for tests, in the future we will manage it differently

            Bullet bullet = new Bullet();

            if (bulletSprite != null)
            {
                bullet = new Bullet(bulletSprite, type, color, initPos.X, initPos.Y, angle, behavior);
                bullet.HaloSprite = _textureAtlas.CreateSprite("halogrey"); // We create the Halo sprite with the bullet
            }
            else
            {
                throw new Exception($"Problem creating bullet sprite : does region {type + color} exist ?");
            }

            return bullet;
        }

        public Bullet Create(string type, string color, Vector2 initPos, float angle, float spriteAngle, IMoveBehavior behavior)
        {
            Sprite bulletSprite = _textureAtlas.CreateSprite(type + color);
            Bullet bullet = new Bullet();

            if (bulletSprite != null)
            {
                bullet = new Bullet(bulletSprite, type, color, initPos.X, initPos.Y, angle, spriteAngle, behavior);
            }
            else
            {
                throw new Exception($"Problem creating bullet sprite : does region {type + color} exist ?");
            }

            return bullet;
        }
    }
}

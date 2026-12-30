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

        public Bullet Create(string type, Color coreColor, Vector2 initPos, float angle, IMoveBehavior behavior)
        {
            Sprite bulletSprite;

            bulletSprite = _textureAtlas.CreateSprite(type);

            // Here we hardcode the halo sprite for tests, in the future we will manage it differently

            Bullet bullet = new Bullet();

            if (bulletSprite != null)
            {
                bullet = new Bullet(bulletSprite, type, coreColor, initPos.X, initPos.Y, angle, behavior);

                if (type == "ball")
                {
                    bullet.HaloSprite = _textureAtlas.CreateSprite("halo"); // We create the Halo sprite with the bullet
                }
            }
            else
            {
                throw new Exception($"Problem creating bullet sprite : does region {type} exist ?");
            }

            return bullet;
        }

        public Bullet Create(string type, Color coreColor, Color haloColor, Vector2 initPos, float angle, IMoveBehavior behavior)
        {
            Sprite bulletSprite;

            bulletSprite = _textureAtlas.CreateSprite(type);

            // Here we hardcode the halo sprite for tests, in the future we will manage it differently

            Bullet bullet = new Bullet();

            if (bulletSprite != null)
            {
                bullet = new Bullet(bulletSprite, type, coreColor, haloColor, initPos.X, initPos.Y, angle, behavior);

                if (type == "ball")
                {
                    bullet.HaloSprite = _textureAtlas.CreateSprite("halo"); // We create the Halo sprite with the bullet
                }

                else if (type == "bigball")
                {
                    bullet.HaloSprite = _textureAtlas.CreateSprite("bighalo"); // We create the Halo sprite with the bullet
                }
            }
            else
            {
                throw new Exception($"Problem creating bullet sprite : does region {type} exist ?");
            }

            return bullet;
        }   

        public Bullet Create(string type, Color coreColor, Vector2 initPos, float angle, float spriteAngle, IMoveBehavior behavior)
        {
            Sprite bulletSprite = _textureAtlas.CreateSprite(type);
            Bullet bullet = new Bullet();

            if (bulletSprite != null)
            {
                bullet = new Bullet(bulletSprite, type, coreColor, initPos.X, initPos.Y, angle, spriteAngle, behavior);
            }
            else
            {
                throw new Exception($"Problem creating bullet sprite : does region {type} exist ?");
            }

            return bullet;
        }

        public Bullet Create(string type, Color coreColor, Vector2 initPos, float angle, float spriteAngle, float scale, IMoveBehavior behavior)
        {
            Sprite bulletSprite = _textureAtlas.CreateSprite(type);
            Bullet bullet = new Bullet();

            if (bulletSprite != null)
            {
                bullet = new Bullet(bulletSprite, type, coreColor, initPos.X, initPos.Y, angle, spriteAngle, scale, behavior);
            }
            else
            {
                throw new Exception($"Problem creating bullet sprite : does region {type} exist ?");
            }

            return bullet;
        }

        public Bullet Create(string type, Color coreColor, Color haloColor, Vector2 initPos, float angle, float spriteAngle, IMoveBehavior behavior)
        {
            Sprite bulletSprite = _textureAtlas.CreateSprite(type);
            Bullet bullet = new Bullet();

            if (bulletSprite != null)
            {
                bullet = new Bullet(bulletSprite, type, coreColor, haloColor, initPos.X, initPos.Y, angle, spriteAngle, behavior);
            }
            else
            {
                throw new Exception($"Problem creating bullet sprite : does region {type} exist ?");
            }

            return bullet;
        }
    }
}

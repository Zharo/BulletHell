using BulletHellProject.Emitters;
using BulletHellProject.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Lasers
{
    internal class LaserFactory
    {
        private TextureAtlas _textureAtlas;

        public LaserFactory(TextureAtlas textureAtlas) 
        {
            _textureAtlas = textureAtlas;
        }

        /// <summary>
        /// Creates a laser with the given properties
        /// </summary>
        /// <param name="color"></param>
        /// <param name="position"></param>
        /// <param name="angle"></param>
        /// <param name="scale"></param>
        /// <param name="maxLength"></param>
        /// <param name="lifespan"></param>
        /// <returns></returns>
        public Laser Create(Color color, Vector2 position, float angle, float scale, float maxLength, float lifespan)
        {
            return new Laser(_textureAtlas, color, position, angle, scale, maxLength, lifespan);
        }

        public Laser Create(Color color, Emitter referenceEmitter, float angle, float scale, float maxLength)
        {
            return new Laser(_textureAtlas, color, referenceEmitter, angle, scale, maxLength);
        }

        public Laser Create(Color color, Emitter referenceEmitter, float angle, float scale, float maxLength, bool active)
        {
            return new Laser(_textureAtlas, color, referenceEmitter, angle, scale, maxLength, active);
        }

        public Laser Create(Color color, Emitter referenceEmitter, float angle, float scale, float maxLength, Vector2 positionOffset, bool active)
        {
            return new Laser(_textureAtlas, color, referenceEmitter, angle, scale, maxLength, positionOffset, active);
        }

        /// <summary>
        /// Creates a laser with the given properties
        /// </summary>
        /// <param name="color"></param>
        /// <param name="position"></param>
        /// <param name="angle"></param>
        /// <param name="scale"></param>
        /// <param name="maxLength"></param>
        /// <returns></returns>
        public Laser Create(Color color, Vector2 position, float angle, float scale, float maxLength)
        {
            return new Laser(_textureAtlas, color, position, angle, scale, maxLength);
        }
    }
}

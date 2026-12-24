using BulletHellProject.Graphics;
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
    }
}

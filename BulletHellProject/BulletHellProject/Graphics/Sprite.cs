using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Graphics
{
    internal class Sprite
    {
        public TextureRegion Region { get; set; }
        public Color Color { get; set; } = Color.White;
        public float Rotation {get;set;} = 0.0f;
        public Vector2 Scale { get; set; } = Vector2.One;
        public Vector2 Origin { get; set; } = Vector2.Zero;
        public SpriteEffects Effects { get; set; } = SpriteEffects.None;
        public float LayerDepth { get; set; } = 0.0f;
        public float Width => Region.TextureWidth * Scale.X;
        public float Height => Region.TextureHeight * Scale.Y;


        public Sprite() 
        {
            CenterOrigin(); // We center the origin of the sprite to the center of the texture (usual in bullet hells)
        }

        public Sprite(TextureRegion region)
        {
            Region = region;
            CenterOrigin(); // We center the origin of the sprite to the center of the texture (usual in bullet hells)
        }

        /// <summary>
        /// Sets the center of the sprite as the center of its texture;
        /// </summary>
        public void CenterOrigin()
        {
            Origin = new Vector2(Region.TextureWidth/2, Region.TextureHeight/2);
        }

        public void Draw(SpriteBatch spriteBatch, Vector2 position)
        {
            Region.Draw(spriteBatch, position, Color, Rotation, Origin, Scale, Effects, LayerDepth);
        }

        /// <summary>
        /// Override to give a rotation parameter
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="position"></param>
        /// <param name="angle"></param>
        public void Draw(SpriteBatch spriteBatch, Vector2 position, float angle)
        {
            Region.Draw(spriteBatch, position, Color, angle, Origin, Scale, Effects, LayerDepth);
        }

        /// <summary>
        /// Enable choosing color
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="position"></param>
        /// <param name="angle"></param>
        /// <param name="color"></param>
        public void Draw(SpriteBatch spriteBatch, Vector2 position, float angle, Color color)
        {
            Region.Draw(spriteBatch, position, color, angle, Origin, Scale, Effects, LayerDepth);
        }

        public void Draw(SpriteBatch spriteBatch, Vector2 position, float angle, float opacity)
        {
            Region.Draw(spriteBatch, position, Color*opacity, angle, Origin, Scale, Effects, LayerDepth);
        }

        /// <summary>
        /// Enable choosing color
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="position"></param>
        /// <param name="angle"></param>
        /// <param name="opacity"></param>
        /// <param name="color"></param>
        public void Draw(SpriteBatch spriteBatch, Vector2 position, float angle, float opacity, Color color)
        {
            Region.Draw(spriteBatch, position, color * opacity, angle, Origin, Scale, Effects, LayerDepth);
        }

        public void Draw(SpriteBatch spriteBatch, Vector2 position, float angle, float opacity, Color color, float scale)
        {
            Region.Draw(spriteBatch, position, color * opacity, angle, Origin, scale * this.Scale, Effects, LayerDepth);
        }
        public void Draw(SpriteBatch spriteBatch, Vector2 position, Rectangle targetRectangle, Vector2 origin, float angle, float opacity, Color color, float scale)
        {
            Region.Draw(spriteBatch, position, targetRectangle, color * opacity, angle, origin, scale * this.Scale, Effects, LayerDepth);
        }
        public void Draw(SpriteBatch spriteBatch, Vector2 position, Rectangle targetRectangle, Vector2 origin, float angle, float opacity, Color color, float scale, SpriteEffects effect)
        {
            Region.Draw(spriteBatch, position, targetRectangle, color * opacity, angle, origin, scale * this.Scale, effect, LayerDepth);
        }
        public void Draw(SpriteBatch spriteBatch, Vector2 position, Rectangle targetRectangle, Vector2 origin, float angle, float opacity, Color color, SpriteEffects effect)
        {
            this.Draw(spriteBatch, position, targetRectangle, origin, angle, opacity, color, 1f, effect);
        }
    }
}

using BulletHellProject.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace BulletHellProject.Lasers
{
    internal class Laser
    {
        // The different laser states
        enum States { AIMING, LOADING, FIRING, BLASTING, FADING };

        // The different parts of a same beam
        enum Parts { BASE, BODY, END };

        // The laser state
        States state = States.FIRING;

        // Physical properties
        Vector2 Position;
        float Angle = 0.0f; // At rest, pointing right horizontally
        float Length = 0.0f; // Without information, body is not drawn

        // All the sprites for the states and parts of the laser
        public List<List<Sprite>> laserSprites = new List<List<Sprite>>();
        public Laser(TextureAtlas atlas) 
        {
            for (int i = 0; i < Enum.GetNames(typeof(States)).Length; i++)
            {
                List<Sprite> laserPartsSprites = new List<Sprite>();

                for(int j = 0; j <  Enum.GetNames(typeof(Parts)).Length; j++)
                {
                    laserPartsSprites.Add(atlas.CreateSprite($"{i}{j}"));
                }
                laserSprites.Add(laserPartsSprites);
            }

            this.Position = new Vector2(300,300);
        }

        public void DrawHalo(SpriteBatch spriteBatch)
        {
            Sprite baseSprite = this.laserSprites[(int) state][(int) Parts.BASE];
            Sprite bodySprite = this.laserSprites[(int)state][(int)Parts.BODY];
            Sprite endSprite = this.laserSprites[(int)state][(int)Parts.END];

            // Envelope
            baseSprite.Draw(spriteBatch, this.Position, this.Angle, 1.0f, Color.Red);
            bodySprite.Draw(spriteBatch, this.Position + new Vector2(baseSprite.Width,0), this.Angle, 1.0f, Color.Red);
            endSprite.Draw(spriteBatch, this.Position + new Vector2(baseSprite.Width, 0) + new Vector2(bodySprite.Width, 0), this.Angle, 1.0f, Color.Red);
        }

        // TODO : mieux gérer ça + avoir un rendu dynamique (changement d'opacité + défilement des textures)
        public void DrawCore(SpriteBatch spriteBatch)
        {
            Sprite baseSprite = this.laserSprites[(int)state][(int)Parts.BASE];
            Sprite bodySprite = this.laserSprites[(int)state][(int)Parts.BODY];
            Sprite endSprite = this.laserSprites[(int)state][(int)Parts.END];

            // Heart
            baseSprite.Draw(spriteBatch, this.Position, this.Angle, 1.0f, Color.White, 0.75f);
            bodySprite.Draw(spriteBatch, this.Position + new Vector2(baseSprite.Width, 0), this.Angle, 1.0f, Color.White, 0.75f);
            endSprite.Draw(spriteBatch, this.Position + new Vector2(baseSprite.Width, 0) + new Vector2(bodySprite.Width, 0), this.Angle, 1.0f, Color.White, 0.75f);
        }
    }
}

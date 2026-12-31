using BulletHellProject.Emitters;
using BulletHellProject.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Text;
using System.Threading;

namespace BulletHellProject.Lasers
{
    internal class Laser
    {
        // The different laser states
        enum States { AIMING, LOADING, FIRING, BLASTING, FADING };

        // The different parts of a same beam
        enum Parts { BASE, BODY, END };

        // The laser state
        States State = States.AIMING;

        // Physical properties
        Vector2 Position;
        Vector2 PositionOffset = Vector2.Zero;
        float Angle = (float)Math.PI/2; // At rest, pointing bottom
        float CurrentLength = 0.0f; // Without information, body is not drawn
        float Speed = 3000.0f;
        float MaxLength = 700.0f;
        float Scale = 1.0f;
        public Rectangle Hitbox { get; internal set; }

        // Animation properties
        float FiringTime = 1.5f; // The laser will fire 1.5s after aiming
        private float _animationTimer = 0.0f; // Timer to switch between states
        private float _animationPeriod = 0.05f; // Frequency of the state transition

        // Aesthetics
        Color Color;

        // Laser life management properties
        private float _timer = 0.0f; // Global timer of the laser
        private float _lifeSpan = 4f; // 4s by default
        public bool Active = true;

        // References
        Emitter ReferenceEmitter;

        // All the sprites for the states and parts of the laser
        public List<List<Sprite>> laserSprites = new List<List<Sprite>>();       

        public Laser(TextureAtlas atlas, Color color, Vector2 position, float angle, float scale, float maxLength, float lifespan)
        {
            for (int i = 0; i < Enum.GetNames(typeof(States)).Length; i++)
            {
                List<Sprite> laserPartsSprites = new List<Sprite>();

                for (int j = 0; j < Enum.GetNames(typeof(Parts)).Length; j++)
                {
                    laserPartsSprites.Add(atlas.CreateSprite($"{i}{j}"));
                }
                laserSprites.Add(laserPartsSprites);
            }

            this.Angle = angle;
            this.Scale = scale;
            this.Position = position;
            this.MaxLength = maxLength;
            this.Color = color;
            this._lifeSpan = lifespan;
            this._animationPeriod = this.MaxLength / this.Speed;
        }
        public Laser(TextureAtlas atlas, Color color, Emitter referenceEmitter, float angle, float scale, float maxLength, Vector2 positionOffset, bool active)
        {
            for (int i = 0; i < Enum.GetNames(typeof(States)).Length; i++)
            {
                List<Sprite> laserPartsSprites = new List<Sprite>();

                for (int j = 0; j < Enum.GetNames(typeof(Parts)).Length; j++)
                {
                    laserPartsSprites.Add(atlas.CreateSprite($"{i}{j}"));
                }
                laserSprites.Add(laserPartsSprites);
            }

            this.Angle = angle;
            this.Scale = scale;
            this.Active = active;
            this.ReferenceEmitter = referenceEmitter;
            this.PositionOffset = positionOffset;
            this.Position = referenceEmitter.Position + this.PositionOffset;
            this.MaxLength = maxLength;
            this.Color = color;
            this._lifeSpan = 4;
            this._animationPeriod = this.MaxLength / this.Speed;
        }

        public Laser(TextureAtlas atlas, Color color, Emitter referenceEmitter, float angle, float scale, float maxLength, bool active) : this(atlas, color, referenceEmitter, angle, scale, maxLength, Vector2.Zero, true) {}

        public Laser(TextureAtlas atlas, Color color, Emitter referenceEmitter, float angle, float scale, float maxLength) : this(atlas, color, referenceEmitter, angle, scale, maxLength, true) {}

        public Laser(TextureAtlas atlas, Color color, Vector2 position, float angle, float scale, float maxLength) : this(atlas, color, position, angle, scale, maxLength, 4) {}

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="atlas"></param>
        public Laser(TextureAtlas atlas) : this(atlas, Color.Red, new Vector2(0, 0), (float)Math.PI / 2, 1.0f, 700) {}
        
        /// <summary>
        /// Draws all the components of the laser
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="time">The time elapsed used for animation</param>
        public void Draw(SpriteBatch spriteBatch, float time)
        {
            // Opacity dynamics : two sines with non multiple periods to make it more random
            float wave1 = (float)Math.Sin(time * 27f);
            float wave2 = (float)Math.Sin(time * 63.1f);
            float opacity = MathHelper.Lerp(0.35f, 1.0f, 0.5f + 0.25f * wave1 + 0.25f * wave2);

            // Flips the laser image vertically to give dynamics to the laser
            SpriteEffects effect = (Math.Sin(time * 40) + Math.Sin(time * 30)) > 0 ? SpriteEffects.FlipVertically : SpriteEffects.None;

            // Do not draw enveloppe if state is aiming
            if (this.State != States.AIMING)
            {
                this.DrawComponents(spriteBatch, this.Scale + 0.005f * (float)Math.Sin(time * 20.0f), this.Color, opacity, effect);
            }
            
            this.DrawComponents(spriteBatch, this.Scale, this.Color, 1.0f, this.State == States.AIMING ? SpriteEffects.None : effect);

            // Do not draw core of state is aiming
            if(this.State != States.AIMING)
            {
                this.DrawComponents(spriteBatch, this.Scale, Color.White, 1.0f, effect);
            }            
        }

        /// <summary>
        /// Draw the three parts of the laser with the given color, effect, opacity and scale according to the current length and max length of the laser
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="scale"></param>
        /// <param name="color"></param>
        /// <param name="opacity"></param>
        /// <param name="effect"></param>
        public void DrawComponents(SpriteBatch spriteBatch, float scale, Color color, float opacity, SpriteEffects effect)
        {
            // Get the laser parts sprites
            Sprite baseSprite = this.laserSprites[(int) State][(int) Parts.BASE];
            Sprite bodySprite = this.laserSprites[(int) State][(int)Parts.BODY];
            Sprite endSprite = this.laserSprites[(int) State][(int)Parts.END];
            baseSprite.Scale = new Vector2(scale, scale);
            bodySprite.Scale = new Vector2(scale, scale);
            endSprite.Scale = new Vector2(scale, scale);

            float angle = this.ReferenceEmitter.Angle + this.Angle;

            // Unitary vector pointing in the direction of the laszer
            Vector2 direction = new Vector2((float) Math.Cos(angle), (float) Math.Sin(angle));

            // Initial position of the cursor for drawing the laser
            Vector2 currentPosition = this.Position;

            // If the length of the laser is less than the base length, truncate it
            int visibleBaseWidth = (int)Math.Min(baseSprite.Width, this.CurrentLength);

            if (visibleBaseWidth > 0)
            {

                Rectangle truncatedBase = new Rectangle(baseSprite.Region.TextureRectangle.X, baseSprite.Region.TextureRectangle.Y, (int) Math.Round(visibleBaseWidth/scale), baseSprite.Region.TextureHeight);

                // Draw the base of the laser
                baseSprite.Draw(
                    spriteBatch,
                    currentPosition + direction * visibleBaseWidth / 2f,
                    truncatedBase,
                    new Vector2((int) Math.Round(visibleBaseWidth/scale) / 2f, baseSprite.Region.TextureHeight / 2f),
                    angle,
                    opacity,
                    color,
                    effect);
            }

            // After drawing the base or part of it, move to the edge of the drawn texture
            currentPosition += direction * visibleBaseWidth;

            // Metrics to draw the body of the laser by repeating its texture or truncating it
            float maxBodyLength = Math.Max(0f, this.MaxLength - baseSprite.Width - endSprite.Width);
            float remainingAfterBase = Math.Max(0f, this.CurrentLength - visibleBaseWidth);
            float bodyLength = Math.Min(remainingAfterBase, maxBodyLength);
            float remainingLength = bodyLength;

            // While there is space to fill with texture
            while (remainingLength >= 1f)
            {
                // Compute the segment that must be drawn
                int segmentWidth = (int) Math.Min(remainingLength, bodySprite.Width);
                int segmentHeight = bodySprite.Region.TextureHeight;

                if(segmentWidth > 0)
                {
                    Rectangle targetRectangle = new Rectangle(bodySprite.Region.TextureRectangle.X, bodySprite.Region.TextureRectangle.Y, (int) Math.Round(segmentWidth/scale), segmentHeight);

                    // Draw the body of the laser
                    bodySprite.Draw(
                        spriteBatch,
                        currentPosition + direction * segmentWidth / 2f, // Center at the middle of the segment
                        targetRectangle,
                        new Vector2((int) Math.Round(segmentWidth/scale) / 2f, segmentHeight / 2f),
                        angle,
                        opacity,
                        color,
                        effect
                    );
                }

                // Once the body part has been draw, move to the edge of the drawn texture
                currentPosition += direction * segmentWidth;
                // Substract the drawn texture width to know what is left
                remainingLength -= segmentWidth;
            }

            // Once all the body has been drawn, move to the edge of the body to draw the end
            //currentPosition += direction * remainingLength;

            // If the length of the laser is less than the max length, truncate the end
            int visibleEndWidth = (int)Math.Min(endSprite.Width, remainingAfterBase-bodyLength);

            if (visibleEndWidth > 0)
            {
                Rectangle truncatedEnd = new Rectangle(endSprite.Region.TextureRectangle.X, endSprite.Region.TextureRectangle.Y, (int) Math.Round(visibleEndWidth/scale), endSprite.Region.TextureHeight);

                // Draw the end of the laser
                endSprite.Draw(
                    spriteBatch,
                    currentPosition + direction * visibleEndWidth / 2f,
                    truncatedEnd,
                    new Vector2((int) Math.Round(visibleEndWidth/scale) / 2f, endSprite.Region.TextureHeight / 2f),
                    angle,
                    opacity,
                    color,
                    effect);
            }
        }

        /// <summary>
        /// Update routine
        /// </summary>
        /// <param name="dt">Time interval given by the main loop</param>
        public void Update(float dt)
        {
            this._timer += dt;

            if(this.ReferenceEmitter != default(Emitter))
            {
                this.Position = this.ReferenceEmitter.Position + this.PositionOffset;
            }

            if (this._timer > this._lifeSpan)
            {
                this.Active = false;
            }

            // The first three seconds, trace the aim
            if (this._timer < this.FiringTime)
            {
                this.State = States.AIMING;
                this.Speed = 1000f;
            }
            else
            {
                this.Speed = 3000f;
                if(this._timer >= this.FiringTime && this._timer < this.FiringTime + 0.05f)
                {
                    this.CurrentLength = 0;
                    this.State = States.LOADING;
                }
                else if (this._animationTimer >= this._animationPeriod)
                {
                    this.State = this.State == States.FADING ? this.State = States.FADING : this.State+1 ; // Change state if not in the last state
                    this._animationTimer = 0; // Reset animation timer
                }
                else
                {
                    this._animationTimer += dt;
                }
            }

            // The laser fires at the configured speed
            this.CurrentLength = Math.Min(this.MaxLength, this.CurrentLength + this.Speed * dt);         
        }
    }
}

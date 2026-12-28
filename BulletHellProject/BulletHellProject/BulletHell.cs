using BulletHellProject.Bullets;
using BulletHellProject.Emitters;
using BulletHellProject.Graphics;
using BulletHellProject.Lasers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.IO.Pipelines;
using System.Security.Permissions;
using System.Security.Principal;

namespace BulletHellProject
{
    public class BulletHell : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private TextureAtlas _bulletAtlas, _laserAtlas;

        private BulletFactory _bulletFactory;
        private Emitter _bulletEmitter;

        private LaserFactory _laserFactory;

        private RenderTarget2D _lightMask;

        // Constants
        public const int WindowsHeight = 1000;
        public const int WindowsWidth = 1000;

        public BulletHell()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            const string WindowTitle = "Bullet Hell";

            // Window format
            _graphics.PreferredBackBufferHeight = WindowsHeight;
            _graphics.PreferredBackBufferWidth = WindowsWidth;

            // Window title
            Window.Title = WindowTitle;
        }

        protected override void Initialize()
        {
            // TODO: Add initialization logic here

            base.Initialize();

            // Anything depending on what is loaded in LoadContent should be done here, not before base.Initialize()
            _bulletFactory = new BulletFactory(_bulletAtlas);
            _laserFactory = new LaserFactory(_laserAtlas);

            _bulletEmitter = new Emitter(new Vector2(_graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight)*0.5f, _bulletFactory, _laserFactory, 5.0f);
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load game content here

            _bulletAtlas = TextureAtlas.FromXmlFile(Content, "images/TestSpriteSheetRegions.xml");
            _laserAtlas = TextureAtlas.FromXmlFile(Content, "images/LaserSpriteSheetRegions.xml");
            _lightMask = new RenderTarget2D(GraphicsDevice, WindowsWidth, WindowsHeight);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // Update logic
            _bulletEmitter.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

            base.Update(gameTime);
        }

        public static readonly BlendState MultiplicativeBlend = new BlendState
        {
            ColorSourceBlend = Blend.DestinationColor,
            ColorDestinationBlend = Blend.Zero,
        };

        // This method is called 60 times/s
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.SetRenderTarget(_lightMask);

            GraphicsDevice.Clear(Color.Black*0.2f);

            // Rendering sprites         

            _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, samplerState: SamplerState.PointClamp);

            _bulletEmitter.DrawHalo(_spriteBatch);

            _bulletEmitter.DrawLasers(_spriteBatch, (float)gameTime.TotalGameTime.TotalSeconds);

            _spriteBatch.End();

            GraphicsDevice.SetRenderTarget(null);

            _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive);//, transformMatrix: Matrix.CreateTranslation(new Vector3(-WindowsWidth/2, -WindowsHeight/2, 0))*Matrix.CreateScale(2.0f)*Matrix.CreateTranslation(WindowsWidth/2, WindowsHeight/2, 0));          

            _spriteBatch.Draw(_lightMask, Vector2.Zero, Color.White);

            _bulletEmitter.DrawCore(_spriteBatch);

            _spriteBatch.End();

            base.Draw(gameTime);
        }

        private Texture2D CreateCircleTexture(int radius)
        {
            int diameter = radius * 2;
            Texture2D texture = new Texture2D(GraphicsDevice, diameter, diameter);
            Color[] data = new Color[diameter * diameter];

            for (int x = 0; x < diameter; x++)
            {
                for (int y = 0; y < diameter; y++)
                {
                    Vector2 position = new Vector2(x - radius, y - radius);
                    float distance = position.Length();
                    // Calcul de l'atténuation (1.0 au centre, 0.0 au bord)
                    float alpha = MathHelper.Clamp(1.0f - (distance / radius), 0, 1);
                    data[x + y * diameter] = Color.White * (alpha * alpha); // Alpha au carré pour un dégradé plus doux
                }
            }
            texture.SetData(data);
            return texture;
        }
    }
}
using BulletHellProject.Bullets;
using BulletHellProject.Emitters;
using BulletHellProject.Entities;
using BulletHellProject.Graphics;
using BulletHellProject.Lasers;
using BulletHellProject.Levels;
using BulletHellProject.Management;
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

        private TextureAtlas _bulletAtlas, _laserAtlas, _characterAtlas;

        private BulletFactory _bulletFactory;
        private Emitter _bulletEmitter;

        private LaserFactory _laserFactory;
        private CurvyLaserFactory _curvyLaserFactory;

        private Player _player;

        private RenderTarget2D _lightMask;

        Level level;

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
            _curvyLaserFactory = new CurvyLaserFactory(_bulletAtlas);

            _player = new Player(_characterAtlas);

            level = new Level(_bulletFactory, _laserFactory, _curvyLaserFactory, _player, WindowsWidth, WindowsHeight);  
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load game content here

            _bulletAtlas = TextureAtlas.FromXmlFile(Content, "images/TestSpriteSheetRegions.xml");
            _laserAtlas = TextureAtlas.FromXmlFile(Content, "images/LaserSpriteSheetRegions.xml");
            _characterAtlas = TextureAtlas.FromXmlFile(Content, "images/CharacterSpriteSheetRegions.xml");
            _lightMask = new RenderTarget2D(GraphicsDevice, WindowsWidth, WindowsHeight);
        }

        protected override void Update(GameTime gameTime)
        {
            InputManager.Update();

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // Update logic
            //_bulletEmitter.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

            level.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

            _player.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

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

            GraphicsDevice.Clear(Color.Transparent);

            // Rendering sprites         

            _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, samplerState: SamplerState.PointClamp);

            //_bulletEmitter.DrawHalo(_spriteBatch);

            level.RenderHalo(_spriteBatch, gameTime);

            //_bulletEmitter.DrawLasers(_spriteBatch, (float)gameTime.TotalGameTime.TotalSeconds);

            _spriteBatch.End();

            _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, samplerState: SamplerState.PointClamp);

            _player.Draw(_spriteBatch);

            _spriteBatch.End();

            GraphicsDevice.SetRenderTarget(null);

            GraphicsDevice.Clear(Color.Black);

            _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, samplerState: SamplerState.PointClamp);//, transformMatrix: Matrix.CreateTranslation(new Vector3(-WindowsWidth/2, -WindowsHeight/2, 0))*Matrix.CreateScale(2.0f)*Matrix.CreateTranslation(WindowsWidth/2, WindowsHeight/2, 0));          

            _spriteBatch.Draw(_lightMask, Vector2.Zero, Color.White);

            //_bulletEmitter.DrawCore(_spriteBatch);
            level.RenderCore(_spriteBatch);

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
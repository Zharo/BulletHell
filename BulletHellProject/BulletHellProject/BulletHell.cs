using BulletHellProject.Bullets;
using BulletHellProject.Emitters;
using BulletHellProject.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Security.Permissions;
using System.Security.Principal;

namespace BulletHellProject
{
    public class BulletHell : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private TextureAtlas _bulletAtlas;

        private BulletFactory _bulletFactory;
        private Emitter _bulletEmitter;

        // Constants
        public const int WindowsHeight = 800;
        public const int WindowsWidth = 800;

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
            // TODO: Add your initialization logic here

            base.Initialize();

            // Anything depending on what is loaded in LoadContent should be done here, not before base.Initialize()
            _bulletFactory = new BulletFactory(_bulletAtlas);
            _bulletEmitter = new Emitter(new Vector2(_graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight)*0.5f, _bulletFactory, 10.0f);
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            _bulletAtlas = TextureAtlas.FromXmlFile(Content, "images/SpriteSheetRegions.xml");            
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            _bulletEmitter.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

            base.Update(gameTime);
        }

        // This method is called 60 times/s
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.White);

            // BEGINNING OF RENDERING

            // Rendering sprites

            _spriteBatch.Begin();
            
            _bulletEmitter.Draw(_spriteBatch);

            _spriteBatch.End();

            // END OF RENDERING

            base.Draw(gameTime);
        }
    }
}
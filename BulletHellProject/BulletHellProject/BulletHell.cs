using BulletHellProject.Bullets;
using BulletHellProject.Emitters;
using BulletHellProject.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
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

        private TextureAtlas _bulletAtlas;

        private BulletFactory _bulletFactory;
        private Emitter _bulletEmitter;

        private Texture2D _background;
        private Texture2D _lightGradient;
        private Texture2D _pixel;
        private RenderTarget2D _lightMask;

        private Vector2 _lightPos;

        Texture2D titre;
        Texture2D blur;
        Color brillance;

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

            _bulletAtlas = TextureAtlas.FromXmlFile(Content, "images/TestSpriteSheetRegions.xml");

            titre = Content.Load<Texture2D>("images/logoTest");

            brillance = Color.Cyan;

            // Background
            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });

            _lightGradient = Content.Load<Texture2D>("images/logoTestBlur");

            _lightMask = new RenderTarget2D(GraphicsDevice, WindowsWidth, WindowsHeight);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // Update logic
            _bulletEmitter.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

            var mouse = Microsoft.Xna.Framework.Input.Mouse.GetState();
            _lightPos = new Vector2(mouse.X, mouse.Y);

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

            _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive);

            _bulletEmitter.DrawHalo(_spriteBatch);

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
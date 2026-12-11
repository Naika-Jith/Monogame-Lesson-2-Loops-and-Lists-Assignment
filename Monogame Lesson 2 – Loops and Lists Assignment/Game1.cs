
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Monogame_Lesson_2___Loops_and_Lists_Assignment
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;


        Random generator;

      
        Texture2D backgroundTexture;
        Texture2D mainTexture;
        Rectangle window;

        // Lists
        List<Texture2D> textures;
        List<Rectangle> planetRects;
        List<Texture2D> planetTextures;

        // Timer
        float seconds;
        float respawnTime;

        // Mouse
        MouseState mouseState;
        MouseState previousMouseState;

        SpriteFont titleFont;

        // Game screens
        enum GameScreen
        {
            Title,
            Playing
        }

        GameScreen currentScreen = GameScreen.Title;

        // Score
        int score;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            window = new Rectangle(0, 0,
                _graphics.PreferredBackBufferWidth,
                _graphics.PreferredBackBufferHeight);

            this.Window.Title = "Planet Universe";

       
            generator = new Random();

            // Initialize lists
            textures = new List<Texture2D>();
            planetRects = new List<Rectangle>();
            planetTextures = new List<Texture2D>();

            // Initialize timer
            seconds = 0f;
            respawnTime = 3f;

            // Create 30 planets
            for (int i = 0; i < 30; i++)
            {
                int size = generator.Next(25, 60);

                planetRects.Add(new Rectangle(generator.Next(window.Width - size),generator.Next(window.Height - size), size, size));
            }

            score = 0;

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);


            backgroundTexture = Content.Load<Texture2D>("background");
            mainTexture = Content.Load<Texture2D>("main");


            // Load all 13 planet textures
            for (int i = 1; i <= 13; i++)
            {
                textures.Add(Content.Load<Texture2D>("Images/16-bit-planet" + i));
            }

            // Randomly choose a texture for each planet
            for (int i = 0; i < planetRects.Count; i++)
            {
                planetTextures.Add(textures[generator.Next(textures.Count)]);
            }

            titleFont = Content.Load<SpriteFont>("titleFont");



        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||Keyboard.GetState().IsKeyDown(Keys.Escape))Exit();


            // Check if we are on the title screen
            if (currentScreen == GameScreen.Title)
            {
                if (Keyboard.GetState().IsKeyDown(Keys.Enter))
                {
                    currentScreen = GameScreen.Playing;
                }

                base.Update(gameTime);
                return;
            }

            // Update timer
            seconds += (float)gameTime.ElapsedGameTime.TotalSeconds;



            // Add a new planet every 3 seconds
            if (seconds > respawnTime && planetRects.Count > 0)
            {
                int size = generator.Next(25, 60);

                planetRects.Add(
                    new Rectangle(generator.Next(window.Width - size),generator.Next(window.Height - size),size,size));

                planetTextures.Add(textures[generator.Next(textures.Count)]);

                seconds = 0f;
            }

            // Get current mouse state
            mouseState = Mouse.GetState();

            // Add a planet when scrolling up
            if (mouseState.ScrollWheelValue > previousMouseState.ScrollWheelValue)
            {
                int size = generator.Next(25, 60);

                planetRects.Add(new Rectangle(generator.Next(window.Width - size),generator.Next(window.Height - size),size, size));

                planetTextures.Add(textures[generator.Next(textures.Count)]);
            }

            // Remove a planet when scrolling down
            else if (mouseState.ScrollWheelValue < previousMouseState.ScrollWheelValue)
            {
                if (planetRects.Count > 0)
                {
                    planetRects.RemoveAt(planetRects.Count - 1);
                    planetTextures.RemoveAt(planetTextures.Count - 1);
                }
            }

            // Check for a new mouse click
            if (mouseState.LeftButton == ButtonState.Pressed && previousMouseState.LeftButton == ButtonState.Released)
            {
                // Check every planet
                for (int i = 0; i < planetRects.Count; i++)
                {
                    if (planetRects[i].Contains(mouseState.Position))
                    {
                        // Remove planet from both lists
                        planetRects.RemoveAt(i);
                        planetTextures.RemoveAt(i);

                        // Increase score
                        score++;

                        // Adjust index after removal
                        i--;

                        break;  //one click = one planet removed, so exit the loop

                    }
                }
            }


            // Save mouse state
            previousMouseState = mouseState;

            // Check if there are no planets left
            if (planetRects.Count == 0)
            {
                Exit();
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            _spriteBatch.Begin();


            if (currentScreen == GameScreen.Title)
            {
                _spriteBatch.Draw(mainTexture, window, Color.White);

                _spriteBatch.DrawString(titleFont,"PLANET UNIVERSE",new Vector2(220, 130), Color.White);

                _spriteBatch.DrawString(titleFont,"Created by NAIKA JITH",new Vector2(220, 200),Color.White);

                _spriteBatch.DrawString(titleFont,"Press ENTER to play!",new Vector2(220, 280),Color.Yellow );
            }
            else
            {
                 _spriteBatch.Draw(backgroundTexture, window, Color.White);

                // Draw all planets
                for (int i = 0; i < planetRects.Count; i++)
                {
                    _spriteBatch.Draw(planetTextures[i],planetRects[i], Color.White);
                }

                // Display score
                _spriteBatch.DrawString(titleFont,"Score: " + score,new Vector2(20, 20),Color.White);

            }

           
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}

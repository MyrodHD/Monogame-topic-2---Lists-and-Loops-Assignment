using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Monogame_topic_2___Lists_and_Loops_Assignment
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        enum ScreenState
        {
            Intro,
            MainScreen
        }

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        ScreenState screenState;

        Rectangle window;

        Random generator;

        Texture2D kitchenBackgroundTexture;

        List<Rectangle> fruitRect;

        List<Texture2D> fruitTexture;
        List<Texture2D> textures;

        MouseState mouseState;
        KeyboardState keyboardState;
        KeyboardState previousKeyboardState;

        Rectangle newRectangle;

        SpriteFont pointFont;
        int score;

        string message;

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            window = new Rectangle (0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);

            fruitRect = new List<Rectangle>();
            
            fruitTexture = new List<Texture2D>();
            textures = new List<Texture2D>();

            generator = new Random();
            Rectangle temp;

            for (int i = 0; i < 8; i++)
            {
                bool intersection = false;

                do
                {

                    temp = new Rectangle(generator.Next(window.Width - 25),
                        generator.Next(window.Height - 25), 25, 25);

                    foreach (Rectangle existingRect in fruitRect)
                    {
                        if (temp.Intersects(existingRect))
                        {
                            intersection = true;
                            break;
                        }
                    }
                } while (intersection);
                fruitRect.Add(temp);

            }

            score = 0;
            screenState = ScreenState.Intro;

            message = "Press Enter to start, Get 5000 points to exit the program. Points are earned from clicking fruit.";

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            kitchenBackgroundTexture = Content.Load<Texture2D>("Images/Kitchen_Background");

            for (int i = 1; i <= 8; i++)
                textures.Add(Content.Load<Texture2D>("Images/16-bit-fruit" + i));

            for (int i = 0; i < fruitRect.Count; i++)
                fruitTexture.Add(textures[generator.Next(textures.Count)]);

            pointFont = Content.Load<SpriteFont>("Fonts/ScoreFont");

        }

        protected override void Update(GameTime gameTime)
        {
            mouseState = Mouse.GetState();
            keyboardState = Keyboard.GetState();
            previousKeyboardState = Keyboard.GetState();

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            if (screenState == ScreenState.Intro)
            {
                message = "Press Enter to start, Get 5000 points to exit the program. Points are earned from clicking fruit.";
                if (mouseState.LeftButton == ButtonState.Pressed || keyboardState.IsKeyDown(Keys.Enter))
                {
                    screenState = ScreenState.MainScreen;
                }
            }

            if (screenState == ScreenState.MainScreen)
            {

                if (keyboardState.IsKeyDown(Keys.E))
                {
                    for (int i = 0; i < 1; i++)
                    {
                        newRectangle = new Rectangle(generator.Next(window.Width - 25),
                             generator.Next(window.Height - 25), 25, 25);

                        fruitRect.Add(newRectangle);
                        fruitTexture.Add(textures[generator.Next(textures.Count)]);
                        i++;
                    }

                }

                if (mouseState.LeftButton == ButtonState.Pressed)
                {
                    for (int i = 0; i < fruitRect.Count; i++)
                    {
                        if (fruitRect[i].Contains(mouseState.Position))
                        {
                            fruitRect.RemoveAt(i);
                            fruitTexture.RemoveAt(i);
                            i--;
                            score += 100;
                        }
                    }
                }

                if (score >= 5000)
                {
                    Exit();
                }

            }

            base.Update(gameTime);
            
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();

            if (screenState == ScreenState.Intro)
            {
                _spriteBatch.DrawString(pointFont, $"{message}", new Vector2(25,200), Color.Yellow);
            }
            if (screenState == ScreenState.MainScreen)
            {

                _spriteBatch.Draw(kitchenBackgroundTexture, window, Color.White);

                for (int i = 0; i < fruitRect.Count; i++)
                    _spriteBatch.Draw(fruitTexture[i], fruitRect[i], Color.White);

                _spriteBatch.DrawString(pointFont, $"Points: {score}", new Vector2(25, 0), Color.Yellow);
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}

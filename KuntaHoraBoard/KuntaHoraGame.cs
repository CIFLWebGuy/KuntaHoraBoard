using Microsoft.VisualBasic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace KuntaHoraBoard
{
    public class KuntaHoraGame : Microsoft.Xna.Framework.Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;
        private ButtonManager buttonManager;

        private Texture2D board;
        private Texture2D pen;

        public KuntaHoraGame()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            buttonManager = new ButtonManager();
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
            Window.IsBorderless = true;
            Window.Position = Point.Zero;
            Window.Title = "Kunta Hora";

            graphics.PreferredBackBufferWidth = GraphicsDevice.Adapter.CurrentDisplayMode.Width;
            graphics.PreferredBackBufferHeight = GraphicsDevice.Adapter.CurrentDisplayMode.Height;
            graphics.ApplyChanges();

            CreateButtons();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            board = Content.Load<Texture2D>("board");
            
            pen = new Texture2D(GraphicsDevice, 1, 1);
            pen.SetData(new[] { Color.White });
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();


            buttonManager.ProcessMouseEvent(Mouse.GetState());

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            spriteBatch.Begin();
            spriteBatch.Draw(board, Vector2.Zero, Color.White);

            foreach (var button in buttonManager.Buttons)
            {
                DrawBoxOutline(button.Bounds, 1, Color.White);
            }

            spriteBatch.End();

            base.Draw(gameTime);
        }

        private void CreateButtons()
        {
            Button button;

            button = new()
            {
                Bounds = new Rectangle(23, 506, 62, 57),
                Name = "BuilderDown",
            };

            button.Click += BuilderDown_Click;
            buttonManager.Buttons.Add(button);

            button = new()
            {
                Bounds = new Rectangle(527, 506, 62, 57),
                Name = "BuilderUp",
            };

            button.Click += BuilderUp_Click;
            buttonManager.Buttons.Add(button);

            button = new()
            {
                Bounds = new Rectangle(23, 697, 62, 57),
                Name = "BuilderDown",
            };

            button.Click += GrocerDown_Click; ;
            buttonManager.Buttons.Add(button);

            button = new()
            {
                Bounds = new Rectangle(527, 697, 62, 57),
                Name = "GrocerUp",
            };

            button.Click += GrocerUp_Click;
            buttonManager.Buttons.Add(button);

            button = new()
            {
                Bounds = new Rectangle(23, 888, 62, 57),
                Name = "TavernDown",
            };

            button.Click += TavernDown_Click; ;
            buttonManager.Buttons.Add(button);

            button = new()
            {
                Bounds = new Rectangle(527, 888, 62, 57),
                Name = "TavernUp",
            };

            button.Click += TavernUp_Click;
            buttonManager.Buttons.Add(button);

            button = new()
            {
                Bounds = new Rectangle(1334, 618, 62, 57),
                Name = "SilverDown",
            };

            button.Click += SilverDown_Click;
            buttonManager.Buttons.Add(button);

            button = new()
            {
                Bounds = new Rectangle(1838, 618, 62, 57),
                Name = "SilverUp",
            };

            button.Click += SilverUp_Click;
            buttonManager.Buttons.Add(button);

            button = new()
            {
                Bounds = new Rectangle(1334, 809, 62, 57),
                Name = "PermitsDown",
            };

            button.Click += PermitsDown_Click;
            buttonManager.Buttons.Add(button);

            button = new()
            {
                Bounds = new Rectangle(1838, 809, 62, 57),
                Name = "PermitsUp",
            };

            button.Click += PermitsUp_Click;
            buttonManager.Buttons.Add(button);

            button = new()
            {
                Bounds = new Rectangle(528, 308, 34, 31),
                Name = "PopulationDown",
            };

            button.Click += PopulationDown_Click; ;
            buttonManager.Buttons.Add(button);

            button = new()
            {
                Bounds = new Rectangle(528, 250, 34, 31),
                Name = "PopulationUp",
            };

            button.Click += PopulationUp_Click; ;
            buttonManager.Buttons.Add(button);

            button = new()
            {
                Bounds = new Rectangle(1839, 250, 34, 31),
                Name = "ProductionUp",
            };

            button.Click += ProductionUp_Click; ;
            buttonManager.Buttons.Add(button);

            button = new()
            {
                Bounds = new Rectangle(1839, 308, 34, 31),
                Name = "ProductionDown",
            };

            button.Click += ProductionDown_Click; 
            buttonManager.Buttons.Add(button);

        }

        private void DrawBoxOutline(Rectangle rect, int thickness, Color color)
        {
            spriteBatch.Draw(pen, new Rectangle(rect.X, rect.Y, rect.Width, thickness), color); // Top
            spriteBatch.Draw(pen, new Rectangle(rect.X, rect.Bottom - thickness, rect.Width, thickness), color); // Bottom
            spriteBatch.Draw(pen, new Rectangle(rect.X, rect.Y, thickness, rect.Height), color); // Left
            spriteBatch.Draw(pen, new Rectangle(rect.Right - thickness, rect.Y, thickness, rect.Height), color); // Right
        }

        private void ProductionUp_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("Test", $"You clicked {((Button)sender).Name}", ["Close"]);
        }

        private void ProductionDown_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("Test", $"You clicked {((Button)sender).Name}", ["Close"]);
        }

        private void PopulationUp_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("Test", $"You clicked {((Button)sender).Name}", ["Close"]);
        }

        private void PopulationDown_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("Test", $"You clicked {((Button)sender).Name}", ["Close"]);
        }

        private void PermitsUp_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("Test", $"You clicked {((Button)sender).Name}", ["Close"]);

        }

        private void PermitsDown_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("Test", $"You clicked {((Button)sender).Name}", ["Close"]);

        }

        private void SilverDown_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("Test", $"You clicked {((Button)sender).Name}", ["Close"]);

        }

        private void SilverUp_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("Test", $"You clicked {((Button)sender).Name}", ["Close"]);

        }

        private void TavernUp_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("Test", $"You clicked {((Button)sender).Name}", ["Close"]);

        }

        private void TavernDown_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("Test", $"You clicked {((Button)sender).Name}", ["Close"]);

        }

        private void GrocerDown_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("Test", $"You clicked {((Button)sender).Name}", ["Close"]);

        }

        private void GrocerUp_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("Test", $"You clicked {((Button)sender).Name}", ["Close"]);

        }

        private void BuilderDown_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("Test", $"You clicked {((Button)sender).Name}", ["Close"]);

        }

        private void BuilderUp_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("Test", $"You clicked {((Button)sender).Name}", ["Close"]);
        }
    }
}

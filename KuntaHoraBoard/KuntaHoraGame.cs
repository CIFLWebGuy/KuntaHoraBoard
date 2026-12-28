using KuntaHoraData;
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

        private ValueLabel populationLabel;
        private ValueLabel productionLabel;
        private ValueLabel[] commodityLabel;

        private ProductionCard productionCard;
        private PopulationCard populationCard;

        private int[] guildLevel;

        private Texture2D[] resourceNumber;
        private Texture2D[] lockedNumber;
        private Texture2D[] forceBuildIcon;
        private Texture2D[,] guildLevelIcons;
        private Texture2D[] cardNumbers;

        private IncomeDlog incomeDlog;

        private Rectangle[] guildLevelBounds;

        public KuntaHoraGame()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            buttonManager = new ButtonManager();

            populationLabel = new ValueLabel(new Rectangle(253, 254, 112, 84));
            productionLabel = new ValueLabel(new Rectangle(1561, 254, 112, 84));

            commodityLabel = new ValueLabel[6];
            commodityLabel[Commodities.Lumber] = new ValueLabel(new Rectangle(270, 489, 76, 91));
            commodityLabel[Commodities.Groceries] = new ValueLabel(new Rectangle(270, 680, 76, 91));
            commodityLabel[Commodities.Taverns] = new ValueLabel(new Rectangle(270, 871, 76, 91));
            commodityLabel[Commodities.Ore] = new ValueLabel(new Rectangle(1581, 489, 76, 91));
            commodityLabel[Commodities.Silver] = new ValueLabel(new Rectangle(1581, 601, 76, 91));
            commodityLabel[Commodities.Permits] = new ValueLabel(new Rectangle(1581, 792, 76, 91));

            guildLevel = new int[6];

            for(int i = 0; i < 6; i++)
            {
                guildLevel[i] = 0;
            }

            populationCard = CardData.GetPopulationCard(0);
            productionCard = CardData.GetProductionCard(0);

            resourceNumber = new Texture2D[19];
            lockedNumber = new Texture2D[18];
            forceBuildIcon = new Texture2D[2];
            guildLevelIcons = new Texture2D[5, 5];
            cardNumbers = new Texture2D[41];

            incomeDlog = new IncomeDlog();

            guildLevelBounds = [
                new Rectangle(256, 589, 100, 27),
                new Rectangle(256, 780, 100, 27),
                new Rectangle(256, 971, 100, 27),
                new Rectangle(1567, 701, 100, 27),
                new Rectangle(1567, 892, 100, 27)
            ];
        }

        protected override void Initialize()
        {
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

            resourceNumber[0] = Content.Load<Texture2D>(@"Numbers\Normal\Dash");

            for (int i = 1; i < 10; i++)
            {
                resourceNumber[i] = Content.Load<Texture2D>($@"Numbers\Normal\{i}");
                resourceNumber[i + 9] = Content.Load<Texture2D>($@"Numbers\Inverted\{i}");
            }

            for(int i = 0; i < 9; i++)
            {
                lockedNumber[i] = Content.Load<Texture2D>($@"Numbers\Locked\{i + 1}");
                lockedNumber[i + 9] = Content.Load<Texture2D>($@"Numbers\Inverted\Locked {i + 1}");
            }

            forceBuildIcon[0] = Content.Load<Texture2D>(@"Numbers\Normal\Force Building");
            forceBuildIcon[1] = Content.Load<Texture2D>(@"Numbers\Inverted\Force Building");

            for (int i = 0; i < 5; i++)
            {
                guildLevelIcons[Guilds.Builders, i] = Content.Load<Texture2D>($@"Guild Levels\Builders Level {i}");
                guildLevelIcons[Guilds.Grocers, i] = Content.Load<Texture2D>($@"Guild Levels\Grocers Level {i}");
                guildLevelIcons[Guilds.Innkeepers, i] = Content.Load<Texture2D>($@"Guild Levels\Innkeepers Level {i}");
                guildLevelIcons[Guilds.Metallurgists, i] = Content.Load<Texture2D>($@"Guild Levels\Metallurgists Level {i}");
                guildLevelIcons[Guilds.Scribers, i] = Content.Load<Texture2D>($@"Guild Levels\Scribers Level {i}");
            }
            
            for(int i = 0; i < 41; i++)
            {
                cardNumbers[i] = Content.Load<Texture2D>($@"Card Levels\{i}");
            }

            pen = new Texture2D(GraphicsDevice, 1, 1);
            pen.SetData(new[] { Color.White });
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if(incomeDlog.Visible == false)
                buttonManager.ProcessMouseEvent(Mouse.GetState());

            commodityLabel[Commodities.Lumber].Image = GetCommodityValue(populationCard.Lumber[guildLevel[Guilds.Builders]]);
            commodityLabel[Commodities.Groceries].Image = GetCommodityValue(populationCard.Groceries[guildLevel[Guilds.Grocers]]);
            commodityLabel[Commodities.Taverns].Image = GetCommodityValue(populationCard.Taverns[guildLevel[Guilds.Innkeepers]]);
            commodityLabel[Commodities.Ore].Image = GetCommodityValue(productionCard.Ore[guildLevel[Guilds.Metallurgists]]);
            commodityLabel[Commodities.Silver].Image = GetCommodityValue(productionCard.Silver[guildLevel[Guilds.Metallurgists]]);
            commodityLabel[Commodities.Permits].Image = GetCommodityValue(productionCard.Permits[guildLevel[Guilds.Scribers]]);

            populationLabel.Image = cardNumbers[populationCard.TotalPopulation];
            productionLabel.Image = cardNumbers[productionCard.TotalProduction];

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            spriteBatch.Begin();

            spriteBatch.Draw(board, Vector2.Zero, Color.White);
            spriteBatch.Draw(populationLabel.Image, populationLabel.Bounds, Color.White);
            spriteBatch.Draw(productionLabel.Image, productionLabel.Bounds, Color.White);

            for(int i = 0; i < 5; i++)
            {
                spriteBatch.Draw(guildLevelIcons[i, guildLevel[i]], guildLevelBounds[i], Color.White);
            }

            for(int i = 0; i < 6; i++)
            {
                spriteBatch.Draw(commodityLabel[i].Image, commodityLabel[i].Bounds, Color.White);
            }

            spriteBatch.End();

            base.Draw(gameTime);
        }

        private Texture2D GetCommodityValue(Commodity commodity)
        {
            Texture2D image = resourceNumber[commodity.Value];

            if(commodity.Locked)
            {
                image = lockedNumber[commodity.Value - 1];
            }

            if(commodity.ForceBuilding)
            {
                image = forceBuildIcon[0];
            }

            return image;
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

            button = new()
            {
                Bounds = new Rectangle(802, 816, 317, 59),
                Name = "CalculateIncome"
            };

            button.Click += CalculateIncome_Click;
            buttonManager.Buttons.Add(button);

            button = new()
            {
                Bounds = new Rectangle(1847, 25, 48, 48),
                Name = "Close"
            };

            button.Click += CloseButton_Click; ;
            buttonManager.Buttons.Add(button);
        }

        private void DrawBoxOutline(Rectangle rect, int thickness, Color color)
        {
            spriteBatch.Draw(pen, new Rectangle(rect.X, rect.Y, rect.Width, thickness), color); // Top
            spriteBatch.Draw(pen, new Rectangle(rect.X, rect.Bottom - thickness, rect.Width, thickness), color); // Bottom
            spriteBatch.Draw(pen, new Rectangle(rect.X, rect.Y, thickness, rect.Height), color); // Left
            spriteBatch.Draw(pen, new Rectangle(rect.Right - thickness, rect.Y, thickness, rect.Height), color); // Right
        }

        private void CloseButton_Click(object sender, System.EventArgs e)
        {
            Exit();
        }

        private void CalculateIncome_Click(object sender, System.EventArgs e)
        {
            incomeDlog.LumberPrice = populationCard.Lumber[guildLevel[Guilds.Builders]].Value;
            incomeDlog.GroceryPrice = populationCard.Groceries[guildLevel[Guilds.Grocers]].Value;
            incomeDlog.TavernPrice = populationCard.Taverns[guildLevel[Guilds.Innkeepers]].Value;
            incomeDlog.OrePrice = productionCard.Ore[guildLevel[Guilds.Metallurgists]].Value;
            incomeDlog.SilverPrice = productionCard.Silver[guildLevel[Guilds.Metallurgists]].Value;
            incomeDlog.PermitPrice = productionCard.Permits[guildLevel[Guilds.Scribers]].Value;
            incomeDlog.ResetSliders();

            incomeDlog.Show();

        }

        private void ProductionUp_Click(object sender, System.EventArgs e)
        {
            if(productionCard.TotalProduction != 40)
            {
                productionCard = CardData.GetProductionCard(productionCard.TotalProduction + 1);
            }
        }

        private void ProductionDown_Click(object sender, System.EventArgs e)
        {
            if (productionCard.TotalProduction != 0)
            {
                productionCard = CardData.GetProductionCard(productionCard.TotalProduction - 1);
            }
        }

        private void PopulationUp_Click(object sender, System.EventArgs e)
        {
            if(populationCard.TotalPopulation != 40)
            {
                populationCard = CardData.GetPopulationCard(populationCard.TotalPopulation + 1);
            }
        }

        private void PopulationDown_Click(object sender, System.EventArgs e)
        {
            if (populationCard.TotalPopulation != 0)
            {
                populationCard = CardData.GetPopulationCard(populationCard.TotalPopulation - 1);
            }
        }

        private void PermitsUp_Click(object sender, System.EventArgs e)
        {
            if (guildLevel[Guilds.Scribers] != 4 && !productionCard.Permits[guildLevel[Guilds.Scribers]].Locked)
                guildLevel[Guilds.Scribers]++;
        }

        private void PermitsDown_Click(object sender, System.EventArgs e)
        {
            if (guildLevel[Guilds.Scribers] != 0)
                guildLevel[Guilds.Scribers]--;
        }

        private void SilverDown_Click(object sender, System.EventArgs e)
        {
            if (guildLevel[Guilds.Metallurgists] != 0)
                guildLevel[Guilds.Metallurgists]--;
        }

        private void SilverUp_Click(object sender, System.EventArgs e)
        {
            if (guildLevel[Guilds.Metallurgists] != 4 && !productionCard.Silver[guildLevel[Guilds.Metallurgists]].Locked)
                guildLevel[Guilds.Metallurgists]++;
        }

        private void TavernUp_Click(object sender, System.EventArgs e)
        {
            if (guildLevel[Guilds.Innkeepers] != 4 && !populationCard.Taverns[guildLevel[Guilds.Innkeepers]].Locked)
                guildLevel[Guilds.Innkeepers]++;
        }

        private void TavernDown_Click(object sender, System.EventArgs e)
        {
            if (guildLevel[Guilds.Innkeepers] != 0)
                guildLevel[Guilds.Innkeepers]--;
        }

        private void GrocerDown_Click(object sender, System.EventArgs e)
        {
            if (guildLevel[Guilds.Grocers] != 0)
                guildLevel[Guilds.Grocers]--;
        }

        private void GrocerUp_Click(object sender, System.EventArgs e)
        {
            if (guildLevel[Guilds.Grocers] != 4 && !populationCard.Taverns[guildLevel[Guilds.Grocers]].Locked)
                guildLevel[Guilds.Grocers]++;
        }

        private void BuilderDown_Click(object sender, System.EventArgs e)
        {
            if (guildLevel[Guilds.Builders] != 0)
                guildLevel[Guilds.Builders]--;
        }

        private void BuilderUp_Click(object sender, System.EventArgs e)
        {
            if (guildLevel[Guilds.Builders] != 4 && !populationCard.Lumber[guildLevel[Guilds.Builders]].Locked)
                guildLevel[Guilds.Builders]++;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using IceBreaker.PlayerInformation;
using LevelGridLibrary;

namespace IceBreaker.Rendering
{
    class LevelGridRenderer : GameComponent2D, ActionInitializer
    {
        private static Color unbeatenColor = Color.Black;
        private static Color easyColor = new Color(127, 127, 0);
        private static Color mediumColor = new Color(127, 0, 127);
        private static Color hardColor = new Color(0, 127, 127);
        private static Color insaneColor = new Color(63, 127, 0);
        private static Color unknownColor = Color.Red;

        /// <summary>
        /// The locations of the text
        /// The location data is generated once and stored for retrieval later,
        /// so that it doesn't have to be recomputed every frame (and create all of those
        /// new Vectors every time too)
        /// </summary>
        Vector2[,] locations;

        private List<ActionListener> listeners = new List<ActionListener>();

        private const int totalRows = 10;
        private const int totalColumns = 15;

        int currentLevel = -1;
        Point topCorner;
        int cellWidth;
        int cellHeight;
        int gapHeight;
        Texture2D cellTexture;
        Texture2D cellOutline;
        Texture2D selected;
        Rectangle boundingRectangle;
        PlayerLevelData playerData;
        LevelGrid levelGrid;
        SpriteFont font;

        public LevelGridRenderer(Point topCorner, int cellWidth, int cellHeight, int gapHeight, 
            Texture2D cellTexture, Texture2D cellOutline, Texture2D selected, 
            PlayerLevelData playerData, LevelGrid levelGrid, SpriteFont font)
        {
            this.topCorner = topCorner;
            this.cellHeight = cellHeight;
            this.cellOutline = cellOutline;
            this.cellTexture = cellTexture;
            this.selected = selected;
            this.cellWidth = cellWidth;
            this.gapHeight = gapHeight;
            this.playerData = playerData;
            this.font = font;
            this.levelGrid = levelGrid;

            boundingRectangle = new Rectangle(topCorner.X, topCorner.Y, 15 * cellWidth, 10 * cellHeight + gapHeight);
            GenerateTextLocations();
        }

        private void GenerateTextLocations()
        {
            locations = new Vector2[totalRows, totalColumns];

            for (int row = 0; row < totalRows; row++)
            {
                for (int column = 0; column < totalColumns; column++)
                {
                    Vector2 centerLocation = new Vector2(topCorner.X + cellWidth * (column + 0.5f),
                                                         topCorner.Y + cellHeight * (row + 0.5f));
                    if (row >= 2)
                        centerLocation += new Vector2(0, cellHeight);

                    Vector2 size = font.MeasureString(((row * totalColumns + column + 1)).ToString());

                    locations[row, column] = centerLocation - size / 2;
                }
            }
        }

        public override Microsoft.Xna.Framework.Rectangle BoundingRectangle
        {
            get 
            {
                return boundingRectangle;
            }
        }

        public override void Update()
        {
            
        }

        public override void Draw(Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch)
        {
            spriteBatch.Begin(SpriteBlendMode.AlphaBlend, SpriteSortMode.Immediate, SaveStateMode.SaveState);

            DrawInfo(spriteBatch);

            for (int row = 0; row < totalRows; row++)
            {
                int rowOffset = row * cellHeight;
                if (row >= 2) rowOffset += gapHeight;

                for (int column = 0; column < totalColumns; column++)
                {
                    int columnOffset = column * cellWidth;
                    int level = row * 15 + column;
                    Color color = GetColorForLevel(level);
                    spriteBatch.Draw(cellTexture, new Rectangle(topCorner.X + columnOffset, topCorner.Y + rowOffset, cellWidth, cellHeight), color);
                    spriteBatch.Draw(cellOutline, new Rectangle(topCorner.X + columnOffset, topCorner.Y + rowOffset, cellWidth, cellHeight), Color.White);
                    spriteBatch.DrawString(font, (row * totalColumns + column + 1).ToString(), locations[row, column], Color.White);
                }
            }

            if (currentLevel != -1)
            {
                int columnOffset = currentLevel % totalColumns * cellWidth;
                int rowOffset = currentLevel / totalColumns * cellHeight;
                if (currentLevel / totalColumns >= 2)
                    rowOffset += gapHeight;

                spriteBatch.Draw(selected, new Rectangle(topCorner.X + columnOffset, topCorner.Y + rowOffset, cellWidth, cellHeight), Color.White);
            }
            
            spriteBatch.EndRestore();
        }

        private void DrawInfo(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(font, "[ LEVEL ]", new Vector2(topCorner.X, topCorner.Y) + new Vector2(0, -50), Color.White);
            if (currentLevel != -1)
            {
                spriteBatch.DrawString(font, ((currentLevel + 1).ToString() + " : " + levelGrid.Levels[currentLevel].LevelName), new Vector2(topCorner.X, topCorner.Y) + new Vector2(100, -50), Color.White);
            }
            else
            {
                spriteBatch.DrawString(font, "-- : --" , new Vector2(topCorner.X, topCorner.Y) + new Vector2(100, -50), Color.White);
            }

        }

        private Color GetColorForLevel(int level)
        {
            switch (playerData.GetHighestDifficultyBeaten(level))
            {
                case PlayerLevelData.UNBEATEN:
                    return unbeatenColor;
                case PlayerLevelData.EASY:
                    return easyColor;
                case PlayerLevelData.MEDIUM:
                    return mediumColor;
                case PlayerLevelData.HARD:
                    return hardColor;
                case PlayerLevelData.INSANE:
                    return insaneColor;
                default:
                    return unknownColor;
            }
        }

        #region ActionInitializer Members

        public void AddActionListener(ActionListener listener)
        {
            listeners.Add(listener);
        }

        public void MouseOver(Point location)
        {
            this.currentLevel = GetLevelAt(location);
            // Port (2026-12): the grid has 150 cells (the original set's size); a cell with no
            // level behind it counts as "no level", like a point outside the grid.
            if (currentLevel >= levelGrid.Levels.Count)
                currentLevel = -1;
            Console.WriteLine(currentLevel);
        }

        private int GetLevelAt(Point location)
        {
            location.X -= topCorner.X;
            location.Y -= topCorner.Y;

            if (location.X < 0 || location.X >= cellWidth * totalColumns)
            {
                return -1;
            }

            if (location.Y >= 0 && location.Y < cellHeight * 2)
            {
                int row = (int)location.Y / cellHeight;
                int column = (int)location.X / cellWidth;

                return row * totalColumns + column;
            }
            if (location.Y >= cellHeight * 2 + gapHeight && location.Y < cellHeight * totalRows + gapHeight)
            {
                location.Y -= gapHeight;

                int row = (int)location.Y / cellHeight;
                int column = (int)location.X / cellWidth;

                return row * totalColumns + column;
            }

            return -1;
        }

        public int SelectedLevel
        {
            get
            {
                return currentLevel;
            }
        }

        public void PerformClick(Point location)
        {
            TellListeners(location);
        }

        private void TellListeners(Point location)
        {
            foreach (ActionListener listener in listeners)
                listener.ActionPerformed();
        }

        #endregion
    }
}

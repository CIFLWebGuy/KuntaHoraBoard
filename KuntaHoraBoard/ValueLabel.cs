using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace KuntaHoraBoard
{
    /// <summary>
    /// Provides properties and methods that define a label.
    /// </summary>
    internal class ValueLabel
    {
        /// <summary>
        /// Gets or sets the bounds of the label.
        /// </summary>
        public Rectangle Bounds { get; set; }

        public Texture2D Image { get; set; }

        public ValueLabel()
        {
            Bounds = Rectangle.Empty;
        }

        public ValueLabel(Rectangle bounds)
        {
            Bounds = bounds;
        }
    }
}

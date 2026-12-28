using System;
using System.Collections.Generic;
using System.Resources;
using System.Runtime.Versioning;
using System.Text;

namespace KuntaHoraCardEditor
{
    /// <summary>
    /// Represents an item in the combo box.
    /// </summary>
    internal class ComboBoxItem
    {
        /// <summary>
        /// Gets or sets the text of the item.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the image to display.
        /// </summary>
        public Image Image { get; set; }

        /// <summary>
        /// Initalizes an instance of the <see cref="ComboBoxItem" /> class.
        /// </summary>
        public ComboBoxItem()
        {
            Text = "(none)";
            Image = Resources.Dash;
        }

        /// <summary>
        /// Initalizes an instance of the <see cref="ComboBoxItem" /> class with the specified values.
        /// </summary>
        /// <param name="text">The text of the item.</param>
        /// <param name="image">The image to display.</param>
        public ComboBoxItem(string text, Image image)
        {
            Text = text;
            Image = image;
        }

        public override string ToString()
        {
            return "";
        }
    }
}

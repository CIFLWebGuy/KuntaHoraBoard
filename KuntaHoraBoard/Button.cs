using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuntaHoraBoard
{
    /// <summary>
    /// Implements a button
    /// </summary>
    internal class Button
    {
        /// <summary>
        /// Occurs when the mouse pointer is over the button and a mouse button is pressed.
        /// </summary>
        public event EventHandler<MouseEventArgs> MouseDown;

        /// <summary>
        /// Occurs when the mouse pointer is over the button and a mouse button is released.
        /// </summary>
        public event EventHandler<MouseEventArgs> MouseUp;

        /// <summary>
        /// Occurs when the mouse is moved over the button.
        /// </summary>
        public event EventHandler<MouseEventArgs> MouseMove;

        /// <summary>
        /// Raised when the button is clicked.
        /// </summary>
        public event EventHandler<EventArgs> Click;

        /// <summary>
        /// Gets the bounds of the button.
        /// </summary>
        public Rectangle Bounds;
        
        /// <summary>
        /// Gets or sets the neame of the button.
        /// </summary>
        public string Name { get; set; }

        public Button()
        {
            Bounds = new Rectangle(0, 0, 0, 0);
        }

        public void DoMouseDown(MouseEventArgs e)
        {
            MouseDown?.Invoke(this, e);
        }

        public void DoMouseUp(MouseEventArgs e)
        {
            MouseUp?.Invoke(this, e);

            if(Bounds.Contains(e.X, e.Y) && (e.Buttons & MouseButtons.Left) == MouseButtons.Left)
            {
                Click?.Invoke(this, new EventArgs());
            }
        }

        public void DoMouseMove(MouseEventArgs e)
        {
            MouseMove?.Invoke(this, e);
        }
    }
}

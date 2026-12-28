using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuntaHoraBoard
{
    internal class MouseEventArgs
    {
        /// <summary>
        /// Gets the x-coordinate of the mouse pointer.
        /// </summary>
        public float X { get;}

        /// <summary>
        /// Gets the y-coordinate of the mouse pointer.
        /// </summary>
        public float Y { get;}

        /// <summary>
        /// Gets the button(s) that were pressed.
        /// </summary>
        public MouseButtons Buttons { get;}

        /// <summary>
        /// Initalizes an instance of the <see cref="MouseEventArgs" /> class with the specified values.
        /// </summary>
        /// <param name="x">The x-coordinate of the mouse.</param>
        /// <param name="y">The y-coordinate of the mouse.</param>
        /// <param name="buttons">The buttons pressed.</param>
        public MouseEventArgs(float x, float y, MouseButtons buttons)
        {
            X = x;
            Y = y;
            Buttons = buttons;
        }
    }
}

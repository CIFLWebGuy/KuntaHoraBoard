using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace KuntaHoraBoard
{
    /// <summary>
    /// <para>Defines the mouse buttons that are pressed during a mouse event.</para>
    /// <para>This enumeration supports bitwise combination of its member values.</para>
    /// </summary>
    [Flags]
    enum MouseButtons
    {
        None = 0x0000b,
        Left = 0x0001b,
        Right = 0x0010b,
        Middle = 0x0100b,
    };

    internal class ButtonManager
    {
        private List<Button> buttons;
        private Button? focusedButton;

        private MouseState prevState;

        /// <summary>
        /// Gets the list of buttons;
        /// </summary>
        public List<Button> Buttons { get => buttons; }

        /// <summary>
        /// Initalizes an instance of the <see cref="ButtonManager" /> class.
        /// </summary>
        public ButtonManager()
        {
            buttons = new List<Button>();
            prevState = new MouseState();
        }

        public void ProcessMouseEvent(MouseState state)
        {
            // work out the event that needs to be handled
            if (state.LeftButton != prevState.LeftButton)
            {
                if (state.LeftButton == ButtonState.Pressed)
                {
                    DoMouseDown(MouseButtons.Left, state.X, state.Y);
                }

                if(state.LeftButton == ButtonState.Released)
                {
                    DoMouseUp(MouseButtons.Left, state.X, state.Y);
                }
            }

            if (state.RightButton != prevState.RightButton)
            {
                if (state.RightButton == ButtonState.Pressed)
                {
                    DoMouseDown(MouseButtons.Right, state.X, state.Y);
                }

                if(state.RightButton != ButtonState.Released)
                {
                    DoMouseUp(MouseButtons.Right, state.X, state.Y);
                }
            }

            if(state.MiddleButton != prevState.MiddleButton)
            {
                if (state.MiddleButton == ButtonState.Pressed)
                {
                    DoMouseDown(MouseButtons.Middle, state.X, state.Y);
                }

                if (state.MiddleButton == ButtonState.Released)
                {
                    DoMouseUp(MouseButtons.Middle, state.X, state.Y);
                }
            }

            if (state.X != prevState.X || state.Y != prevState.Y)
            {
                MouseButtons buttonState = MouseButtons.None;

                if(state.LeftButton == ButtonState.Pressed)
                    buttonState |= MouseButtons.Left;

                if (state.RightButton == ButtonState.Pressed)
                    buttonState |= MouseButtons.Right;

                if (state.MiddleButton == ButtonState.Pressed)
                    buttonState |= MouseButtons.Middle;

                DoMouseMove(buttonState, state.X, state.Y);
            }

            prevState = state;
        }

        private void DoMouseDown(MouseButtons mouseButtons, float x, float y)
        {
            MouseEventArgs args = new MouseEventArgs(x, y, mouseButtons);

            var control = buttons.Where(b => b.Bounds.Contains(x, y)).FirstOrDefault();

            if (focusedButton == null)
            {
                control?.DoMouseDown(args);
            }

            focusedButton = control;
        }

        private void DoMouseMove(MouseButtons mouseButtons, float x, float y)
        {
            MouseEventArgs args = new MouseEventArgs(x, y, mouseButtons);
            var control = buttons.Where(b => b.Bounds.Contains(x, y)).FirstOrDefault();

            control?.DoMouseMove(args);
        }

        private void DoMouseUp(MouseButtons mouseButtons, float x, float y)
        {
            MouseEventArgs args = new MouseEventArgs(x, y, mouseButtons);
            
            focusedButton?.DoMouseUp(args);

            if(args.Buttons == MouseButtons.Left)
            {
                focusedButton = null;
            }
        }
    }
}

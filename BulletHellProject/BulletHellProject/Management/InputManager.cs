using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;

namespace BulletHellProject.Management
{
    /// <summary>
    /// Class managing the keyboard inputs
    /// </summary>
    internal static class InputManager
    {
        private static KeyboardState _currentState;
        private static KeyboardState _previousState;
        public static bool IsMovingRight()
        {
            bool keyDown = false;

            if (_currentState.IsKeyDown(Keys.Right))
            {
                keyDown = true;
            }

            return keyDown;
        }

        public static bool IsMovingLeft()
        {
            bool keyDown = false;

            if (_currentState.IsKeyDown(Keys.Left))
            {
                keyDown = true;
            }

            return keyDown;
        }

        public static bool IsMovingUp()
        {
            bool keyDown = false;

            if (_currentState.IsKeyDown(Keys.Up))
            {
                keyDown = true;
            }

            return keyDown;
        }

        public static bool IsMovingDown()
        {
            bool keyDown = false;

            if (_currentState.IsKeyDown(Keys.Down))
            {
                keyDown = true;
            }

            return keyDown;
        }

        public static void Update()
        {
            _previousState = _currentState;
            _currentState = Keyboard.GetState();
        }
    }
}

using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Entities
{
    internal interface ITargetable
    {
        public Vector2 Position { get; }
        public Rectangle Hitbox {  get; }
        public bool IsAlive { get; }
        public bool IsHit {  get; }

        void OnHit();
    }
}

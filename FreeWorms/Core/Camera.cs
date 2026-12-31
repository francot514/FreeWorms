using System;
using Microsoft.Xna.Framework;

namespace WormsMonoGame
{
    /// <summary>Port de Camera.ts. Trabaja en pixeles de mundo.</summary>
    public class Camera
    {
        public Vector2 Position;
        private float levelWidth, levelHeight, vpWidth, vpHeight;
        private Vector2 panPosition;
        private float panSpeed = 6.1f;
        private bool panning;

        public Camera(float levelWidth, float levelHeight, float vpWidth, float vpHeight)
        {
            this.levelWidth = levelWidth;
            this.levelHeight = levelHeight;
            this.vpWidth = vpWidth;
            this.vpHeight = vpHeight;
        }

        public float X { get { return Position.X; } }
        public float Y { get { return Position.Y; } }

        public void Resize(float w, float h) { vpWidth = w; vpHeight = h; }

        public void Update()
        {
            if (!panning) return;
            if (panPosition.X > Position.X) IncrementX(panSpeed);
            if (panPosition.X < Position.X) IncrementX(-panSpeed);
            if (panPosition.Y > Position.Y) IncrementY(panSpeed);
            if (panPosition.Y < Position.Y) IncrementY(-panSpeed);
        }

        public void CancelPan() { panning = false; }

        public void PanToPosition(Vector2 target)
        {
            target.X -= vpWidth / 2;
            target.Y -= vpHeight / 2;
            panSpeed = (Position - target).Length() / 25f;
            panPosition = target;
            panning = true;
        }

        public bool SetX(float x)
        {
            if (vpWidth + x <= levelWidth && x >= 0) { Position.X = x; return true; }
            return false;
        }

        public bool SetY(float y)
        {
            if (vpHeight + y <= levelHeight && y >= 0) { Position.Y = y; return true; }
            return false;
        }

        public bool IncrementX(float x) { return SetX(Position.X + x); }
        public bool IncrementY(float y) { return SetY(Position.Y + y); }

        public Matrix Transform
        {
            get { return Matrix.CreateTranslation(-(float)Math.Floor(Position.X), -(float)Math.Floor(Position.Y), 0); }
        }
    }
}

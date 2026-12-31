using System;
using System.Collections.Generic;
using FarseerPhysics.Collision;
using FarseerPhysics.Dynamics;
using FarseerPhysics.Dynamics.Joints;
using FarseerPhysics.Factories;
using Microsoft.Xna.Framework;

namespace WormsMonoGame
{
    /// <summary>
    /// Port de Physics.ts sobre Farseer Physics 3.5 (derivado de Box2D).
    /// IMPORTANTE: toda llamada directa a la API de Farseer que podria variar entre versiones
    /// (creacion de cuerpos y fixtures) esta concentrada en CreateBody/AddCircle/AddBox.
    /// Unidades: metros dentro de Farseer, pixeles fuera (WorldScale = 30 px/m, igual que el original).
    /// </summary>
    public static class Physics
    {
        public const float WorldScale = Settings.WorldScale;
        public static World World;
        public static readonly List<Body> FastAccessList = new List<Body>();

        public static void Init()
        {
            World = new World(new Vector2(0f, 10f)); // gravedad igual que el original (y hacia abajo)
            FastAccessList.Clear();
        }

        public static void Step(float dt)
        {
            World.Step(dt);
        }

        // ---------- Conversion de unidades ----------
        public static float PixelToMeters(float px) { return px / WorldScale; }
        public static float MetersToPixels(float m) { return m * WorldScale; }
        public static Vector2 VectorPixelToMeters(Vector2 v) { return v / WorldScale; }
        public static Vector2 VectorMetersToPixels(Vector2 v) { return v * WorldScale; }

        // ---------- Fabricas (unico punto de contacto con la API de creacion de Farseer) ----------
        public static Body CreateBody(Vector2 positionMeters, BodyType type, object userData)
        {
            Body body = BodyFactory.CreateBody(World, positionMeters);
            body.BodyType = type;
            body.UserData = userData;
            return body;
        }

        public static Fixture AddCircle(Body body, float radius, float density, Vector2 offset)
        {
            return FixtureFactory.AttachCircle(radius, density, body, offset);
        }

        public static Fixture AddBox(Body body, float width, float height, float density, Vector2 offset)
        {
            return FixtureFactory.AttachRectangle(width, height, density, offset, body);
        }

        /// <summary>Junta de distancia blanda (cuerda). Anclajes en coordenadas LOCALES de cada cuerpo.</summary>
        public static DistanceJoint CreateDistanceJoint(Body a, Body b, Vector2 localAnchorA, Vector2 localAnchorB, float length)
        {
            DistanceJoint joint = JointFactory.CreateDistanceJoint(World, a, b, localAnchorA, localAnchorB);
            joint.Length = length;
            joint.Frequency = 6f;        // algo elastica: no empuja de forma rigida
            joint.DampingRatio = 0.6f;
            return joint;
        }

        public static void RemoveJoint(Joint joint)
        {
            World.RemoveJoint(joint);
        }

        public static void DestroyBody(Body body)
        {
            FastAccessList.Remove(body);
            World.RemoveBody(body);
        }

        // ---------- Consultas ----------

        /// <summary>
        /// Port de shotRay: lanza un rayo de 30 m desde start en la direccion dada y devuelve
        /// el punto de impacto mas cercano. Ignora sensores y el cuerpo que dispara.
        /// </summary>
        public static bool ShotRay(Vector2 startMeters, Vector2 direction, Body ignore, out Vector2 hitPoint)
        {
            Vector2 end = startMeters + direction * 30f;
            float closest = 1f;
            bool found = false;

            World.RayCast(delegate(Fixture fixture, Vector2 point, Vector2 normal, float fraction)
            {
                if (fixture.IsSensor || fixture.Body == ignore) return -1f; // ignorar y seguir
                if (fraction > 0.001f && fraction < closest)
                {
                    closest = fraction;
                    found = true;
                }
                return fraction; // recortar el rayo al impacto mas cercano
            }, startMeters, end);

            hitPoint = startMeters + (end - startMeters) * closest;
            return found;
        }

        /// <summary>Port de applyToNearByObjects: recorre los fixtures dentro de la AABB del radio.</summary>
        public static void ApplyToNearbyObjects(Vector2 epicenter, float radius, Action<Fixture, Vector2> func)
        {
            AABB aabb = new AABB(
                new Vector2(epicenter.X - radius, epicenter.Y - radius),
                new Vector2(epicenter.X + radius, epicenter.Y + radius));

            // Se copia primero: aplicar impulsos mientras se consulta no es seguro.
            List<Fixture> found = new List<Fixture>();
            World.QueryAABB(delegate(Fixture f) { found.Add(f); return true; }, ref aabb);
            for (int i = 0; i < found.Count; i++) func(found[i], epicenter);
        }

        public static void AddToFastAccess(Body b) { FastAccessList.Add(b); }
    }
}

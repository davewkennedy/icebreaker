using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace IceBreaker.Rendering
{
    public class ParticleEngine : GameComponent2D
    {
        private ParticleEmitter emitter;
        private List<Particle> particles;
        private Vector2 force = new Vector2(0.00f, -0.00f);

        public ParticleEngine(Vector2 location, Color color, Texture2D texture)
        {
            emitter = new ParticleEmitter(location, color, texture);
            particles = new List<Particle>();
        }

        public override void Update()
        {
            particles.AddRange(emitter.EmmitSome());

            for(int index = 0; index < particles.Count; index++)
            {
                particles[index].AddForce(force);
                particles[index].Update();
                if (!particles[index].IsAlive())
                {
                    particles.RemoveAt(index);
                    index--;
                }
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Begin(SpriteBlendMode.Additive, SpriteSortMode.Immediate, SaveStateMode.SaveState);

            foreach (Particle particle in particles)
                particle.Draw(spriteBatch);

            spriteBatch.EndRestore();
        }

        public void Start()
        {
            emitter.Start();
        }

        public void Stop()
        {
            emitter.Stop();
        }

        public override Rectangle BoundingRectangle
        {
            get 
            {
                return new Rectangle();
            }
        }
    }

    public class ParticleEmitter
    {
        private static Random random = new Random();
        private float maxSpeed = 2f;
        private float normalSpeed = 0.3f;
        private int currentFrame = 0;
        private int transitionFrames = 30;
        private Vector2 location;
        private Color color;
        private bool started = false;
        private Texture2D texture;

        public ParticleEmitter(Vector2 location, Color color, Texture2D texture)
        {
            this.color = color;
            this.location = location;
            this.texture = texture;
        }

        public List<Particle> EmmitSome()
        {
            if (started)
            {
                Console.WriteLine(currentFrame);
                if(currentFrame < transitionFrames)
                    currentFrame++;
                List<Particle> particles = new List<Particle>();
                for (int count = 0; count < 10; count++)
                    particles.Add(new Particle(location, GenerateVelocity(), color, texture, 30));
                return particles;
            }
            else return new List<Particle>();
        }

        private Vector2 GenerateVelocity()
        {
            float maxVelocity = MathHelper.Lerp(maxSpeed, normalSpeed, (float)currentFrame / transitionFrames);

            float velocity = MathHelper.Lerp(0, maxVelocity, (float)random.NextDouble());
            float angle = MathHelper.Lerp(0, (float)Math.PI * 2, (float)random.NextDouble());

            return new Vector2(
                (float)(velocity * Math.Cos(angle)),
                (float)(velocity * Math.Sin(angle)));
        }

        public void Start()
        {
            started = true;
            currentFrame = 0;
        }

        public void Stop()
        {
            started = false;
        }
    }

    public class Particle
    {
        private Vector2 location;
        private Vector2 velocity;
        private Color color;
        private Texture2D texture;
        private int totalLifetime;
        private int lifetime = 0;

        public Particle(Vector2 location, Vector2 velocity, Color color, Texture2D texture, int lifetime)
        {
            this.totalLifetime = lifetime;
            this.location = location;
            this.velocity = velocity;
            this.color = color;
            this.texture = texture;
        }

        public void AddForce(Vector2 force)
        {
            velocity += force;
        }

        public void Update()
        {
            location += velocity;
            lifetime++;
        }

        public bool IsAlive()
        {
            return lifetime < totalLifetime;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            float progress = 1 - (float)lifetime / totalLifetime;
            spriteBatch.Draw(texture, location, new Rectangle(0, 0, texture.Width, texture.Height), new Color(
                (byte)(color.R * progress),
                (byte)(color.G * progress),
                (byte)(color.B * progress)),
                0, new Vector2(texture.Width / 2, texture.Height / 2),1.0f, SpriteEffects.None, 0);
        }
    }
    
}

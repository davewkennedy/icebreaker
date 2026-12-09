using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker
{
    public class MyRandom
    {
        protected static bool isPrepared = false;   // Flag if the class is instantiated or not
        protected Random random = null;             // random variable generator
        protected static MyRandom myRandom = null;  // static random instance of this class
        private bool use_last_result = false;       // flag for NextGaussian3()
        private double y2 = 0.0;                    // secondary result for NextGaussian3()

        /// <summary>
        /// Default constructor
        /// </summary>
        protected MyRandom()
        {
            random = new Random();
        }

        /// <summary>
        /// Constructor if there is a seed for the random number generator
        /// </summary>
        /// <param name="seed">the seed to grow an apple tree</param>
        protected MyRandom(int seed)
        {
            random = new Random(seed);
        }

        protected static void CheckPrepared()
        {
            if(isPrepared == false)
                throw new Exception("MyRandom must be prepared before it can be used.  This is done by calling the method PrepareDefaultMyRandom.");
        }

        /// <summary>
        /// Returns the instance of MyRandom
        /// </summary>
        /// <returns></returns>
        public static MyRandom GetMyRandom()
        {
            CheckPrepared();
            return myRandom;
        }

        /// <summary>
        /// Returns a nonnegative random number.
        /// </summary>
        /// <returns></returns>
        public int Next()
        {
            CheckPrepared();
            return random.Next();
        }

        /// <summary>
        /// Returns a nonnegative random number less than the specified maximum.
        /// </summary>
        /// <param name="maxValue">The exclusive upper bound of the random number returned.  maxValue must be greater than or equal to zero.</param>
        /// <returns></returns>
        public int Next(int maxValue)
        {
            CheckPrepared();
            return random.Next(maxValue);
        }

        /// <summary>
        /// Returns a nonnegative random number greater than or equal to the specified minimun and less than 
        /// the specified maximum.
        /// </summary>
        /// <param name="minValue">The inclusive lower bound of the random number returned</param>
        /// <param name="maxValue">The exclusive upper bound of the random number returned.  maxValue must be 
        /// greater than or equal to minValue</param>
        /// <returns></returns>
        public int Next(int minValue, int maxValue)
        {
            CheckPrepared();
            return random.Next(minValue, maxValue);
        }

        /// <summary>
        /// Returns a random number between 0.0f and 1.0f.
        /// </summary>
        /// <returns></returns>
        public float NextFloat()
        {
            CheckPrepared();
            return (float)random.NextDouble();
        }

        /// <summary>
        /// Returns a random number using gaussian distribution.
        /// </summary>
        /// <param name="mean">Average value of the random normal variable.</param>
        /// <param name="standardDeviation">Standard deviation of the random normal variable.</param>
        /// <returns></returns>
        public float NextGaussian(double mean, double standardDeviation) // most efficient
        {
            CheckPrepared();
            double x1, x2, w, y1 = 0.0;

            if (use_last_result) // use answer from previous call?
            {
                y1 = y2;
                use_last_result = false;
            }
            else
            {
                do
                {
                    x1 = 2.0 * random.NextDouble() - 1.0;
                    x2 = 2.0 * random.NextDouble() - 1.0;
                    w = (x1 * x1) + (x2 * x2);
                }
                while (w >= 1.0); // are x1 and x2 inside unit circle?

                w = Math.Sqrt((-2.0 * Math.Log(w)) / w);
                y1 = x1 * w;
                y2 = x2 * w;
                use_last_result = true;
            }

            return (float)(mean + y1 * standardDeviation);
        }

        /// <summary>
        /// Initializes the class so that the functions can be properly accessed.
        /// </summary>
        public static void PrepareDefaultMyRandom()
        {
            isPrepared = true;
            myRandom = new MyRandom();
        }

        /// <summary>
        /// Initializes the class so that the functions can be properly accessed.
        /// </summary>
        /// <param name="seed"></param>
        public static void PrepareDefaultMyRandom(int seed)
        {
            isPrepared = true;
            myRandom = new MyRandom(seed);
        }
    }
}

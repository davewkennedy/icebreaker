using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;

namespace IceBreaker.PlayerInput
{
    public class PlayerMonitor
    {
        /// <summary>
        /// Indicates whether a thread is currently running, that is monitoring
        /// for new inputs (or removed inputs).
        /// </summary>
        private bool running;

        /// <summary>
        /// Whether there is a keyboard player involved
        /// </summary>
        private bool keyboardPlayer;

        /// <summary>
        /// Whether each of the XBox controllers are connected
        /// </summary>
        private bool[] xBoxPlayers;

        private List<PlayerMonitorListener> listeners;

        /// <summary>
        /// Creates, but does not start a new player monitor
        /// </summary>
        public PlayerMonitor()
        {
            running = false;

            xBoxPlayers = new bool[4];
            listeners = new List<PlayerMonitorListener>();

            CheckPlayers();
        }

        /// <summary>
        /// Starts the player monitor running
        /// </summary>
        public void Start()
        {
            if (!running)
            {
                running = true;

                Thread monitor = new Thread(Run);
                monitor.IsBackground = true; // port
                monitor.Start();
            }
        }

        /// <summary>
        /// Runs the monitor periodically
        /// </summary>
        public void Run()
        {
            while (running)
            {
                Thread.Sleep(500);

                if (CheckPlayers())
                    TellListeners();
            }
        }

        private void TellListeners()
        {
            foreach (PlayerMonitorListener listener in listeners)
                listener.PlayerMonitorChanged(this);
        }

        /// <summary>
        /// Stops the monitor from running
        /// </summary>
        public void Stop()
        {
            running = false;
        }

        /// <summary>
        /// Runs through and sees if each player is connected or not
        /// </summary>
        /// <returns>true if the players changed, false if it didn't</returns>
        public bool CheckPlayers()
        {
#if !XBOX
            keyboardPlayer = true;
#else
            keyboardPlayer = false;
#endif

            bool[] tempPlayers = new bool[xBoxPlayers.Length];

            for (int index = 0; index < xBoxPlayers.Length; index++)
                tempPlayers[index] = xBoxPlayers[index];

            xBoxPlayers[0] = GamePad.GetState(PlayerIndex.One).IsConnected;
            xBoxPlayers[1] = GamePad.GetState(PlayerIndex.Two).IsConnected;
            xBoxPlayers[2] = GamePad.GetState(PlayerIndex.Three).IsConnected;
            xBoxPlayers[3] = GamePad.GetState(PlayerIndex.Four).IsConnected;

            for (int index = 0; index < xBoxPlayers.Length; index++)
                if (tempPlayers[index] != xBoxPlayers[index])
                    return true;

            return false;
        }

        /// <summary>
        /// The total number of players connected
        /// </summary>
        public int TotalPlayers
        {
            get
            {
                return CountPlayers();
            }
        }

        /// <summary>
        /// Counts the number of players that are involved
        /// </summary>
        /// <returns>The count of players that are active according to the current
        /// update</returns>
        public int CountPlayers()
        {
            int count = 0;

            for (int index = 0; index < xBoxPlayers.Length; index++)
                if (xBoxPlayers[index])
                    count++;

            if (count < 4)
                count += (keyboardPlayer ? 1 : 0);

            return count;
        }

        /// <summary>
        /// Adds a new listener that should be alerted when the monitor detects a 
        /// different controller state
        /// </summary>
        /// <param name="listener">The new listener to add.  It will be notified of
        /// events starting from the time this method is called.</param>
        public void AddPlayerMonitorListener(PlayerMonitorListener listener)
        {
            listeners.Add(listener);
        }

        /// <summary>
        /// Returns a list of players involved at the moment.
        /// </summary>
        /// <param name="count">The maximum number of players to acquire</param>
        /// <returns>a list of players currently involved</returns>
        public IPlayer[] GetPlayers(int count)
        {
            int remaining = count;
            List<IPlayer> players = new List<IPlayer>();

            if (remaining > 0 && xBoxPlayers[0])
            {
                players.Add(new XBoxPlayer(PlayerIndex.One));
                remaining--;
            }
            if (remaining > 0 && xBoxPlayers[1])
            {
                players.Add(new XBoxPlayer(PlayerIndex.Two));
                remaining--;
            }
            if (remaining > 0 && xBoxPlayers[2])
            {
                players.Add(new XBoxPlayer(PlayerIndex.Three));
                remaining--;
            }
            if (remaining > 0 && xBoxPlayers[3])
            {
                players.Add(new XBoxPlayer(PlayerIndex.Four));
                remaining--;
            }
            if (remaining > 0 && keyboardPlayer)
            {
                players.Add(new KeyboardPlayer());
                remaining--;
            }

            return players.ToArray();
        }
    }
}

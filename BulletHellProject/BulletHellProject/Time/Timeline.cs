using System;
using System.Collections.Generic;
using System.Text;

namespace BulletHellProject.Time
{
    /// <summary>
    /// Manages the events timeline
    /// </summary>
    internal class Timeline
    {
        /// <summary>
        /// The queue of events
        /// </summary>
        private Queue<Func<float, bool>> _steps = new Queue<Func<float, bool>>();

        /// <summary>
        /// Adds an action
        /// </summary>
        /// <param name="action"></param>
        /// <returns></returns>
        public Timeline Do(Action action)
        {
            _steps.Enqueue(dt => { action(); return true; });
            return this;
        }

        /// <summary>
        /// Waits seconds
        /// </summary>
        /// <param name="seconds"></param>
        /// <returns></returns>
        public Timeline Wait(float seconds)
        {
            float remaining = seconds;

            _steps.Enqueue(dt =>
            {
                remaining -= dt;
                return remaining <= 0f;
            });

            return this;
        }

        /// <summary>
        /// Executes an action for the given seconds
        /// </summary>
        /// <param name="seconds"></param>
        /// <param name="updateAction"></param>
        /// <returns></returns>
        public Timeline RunFor(float seconds, Action<float> updateAction)
        {
            float remaining = seconds;

            _steps.Enqueue(dt =>
            {
                updateAction(dt);
                remaining -= dt;
                return remaining <= 0f;
            });

            return this;
        }

        /// <summary>
        /// Updates the timeline steps
        /// </summary>
        /// <param name="dt"></param>
        public void Update(float dt) 
        {
            // Checks if the step is done
            if(_steps.Count > 0 && _steps.Peek()(dt))
            {
                _steps.Dequeue();
            }
        }
    }
}

using System;
using System.Collections.Generic;

namespace benjohnson.statemachine
{
    public class StateMachine<EState> where EState : Enum
    {
        private readonly Dictionary<EState, BaseState<EState>> states = new();
        private BaseState<EState> currentState;
        private EState nextKey;
        private bool hasNext;
        private bool isSwitching;

        /// <summary>True when a state is active (false before the first state and during Exit).</summary>
        public bool HasState => currentState != null;

        /// <summary>Key of the active state, or default while there is none. Check HasState first.</summary>
        public EState CurrentStateKey => HasState ? currentState.StateKey : default;

        public void Add(BaseState<EState> state) => states[state.StateKey] = state;

        /// <summary>
        /// Exits the current state and enters the new one immediately.
        /// A request made inside Enter or Exit is handled as soon as that call returns.
        /// </summary>
        public void TransitionTo(EState key)
        {
            if (!states.ContainsKey(key))
                throw new ArgumentException($"No state registered for '{key}'.");

            nextKey = key;
            hasNext = true;
            if (isSwitching) return; // The loop below will pick it up.

            isSwitching = true;
            try
            {
                while (hasNext)
                {
                    var previous = currentState;
                    currentState = null;
                    previous?.Exit();

                    // Read after Exit, so a request made inside Exit wins.
                    hasNext = false;
                    currentState = states[nextKey];
                    currentState.Enter();
                }
            }
            finally
            {
                hasNext = false;
                isSwitching = false;
            }
        }

        public void Tick() => currentState?.Update();
    }
}
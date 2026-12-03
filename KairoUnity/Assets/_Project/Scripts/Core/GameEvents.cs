using System;
using UnityEngine;

namespace Kairo.Core
{
    /// <summary>Eventos globais pequenos e tipados. Sistemas publicam fatos; consumidores reagem.</summary>
    public static class GameEvents
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnSubsystemRegistration()
        {
            Reset();
        }

        public static event Action<GameState, GameState> StateChanged;
        public static event Action<int> SaveRequested;
        public static event Action<int, bool, string> SaveFinished;

        public static void PublishStateChanged(GameState previous, GameState next)
        {
            StateChanged?.Invoke(previous, next);
        }

        public static void PublishSaveRequested(int slot)
        {
            SaveRequested?.Invoke(slot);
        }

        public static void PublishSaveFinished(int slot, bool succeeded, string message)
        {
            SaveFinished?.Invoke(slot, succeeded, message);
        }

        public static void Reset()
        {
            StateChanged = null;
            SaveRequested = null;
            SaveFinished = null;
        }
    }
}

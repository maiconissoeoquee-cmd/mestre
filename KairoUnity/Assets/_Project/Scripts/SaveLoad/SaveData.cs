using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kairo.SaveLoad
{
    /// <summary>DTO serializável. Não armazene GameObjects, MonoBehaviours ou referências de cena.</summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentSchemaVersion = 2;

        public int schemaVersion = CurrentSchemaVersion;
        public int slot;
        public string saveName = "Aventura";
        public string lastRegionId = "hoshimura";
        public float playTimeSeconds;
        public long savedAtUtcTicks;
        public PlayerSaveData player = new PlayerSaveData();
        public List<string> completedQuestIds = new List<string>();
        public List<string> unlockedFastTravelIds = new List<string>();
        public List<string> persistentWorldFlags = new List<string>();
    }

    [Serializable]
    public sealed class PlayerSaveData
    {
        public Vector3 position = Vector3.zero;
        public Vector3 rotationEuler = Vector3.zero;
        public int level = 1;
        public int experience;
        public float health = 100f;
        public float maxHealth = 100f;
        public float ki = 50f;
        public float maxKi = 50f;
    }
}

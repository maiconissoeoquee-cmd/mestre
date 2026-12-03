namespace Kairo.SaveLoad
{
    /// <summary>Migra saves antigos para o esquema atual antes de usá-los.</summary>
    public static class SaveMigrator
    {
        public static bool TryMigrate(SaveData data, out string error)
        {
            error = null;

            if (data == null)
            {
                error = "O arquivo de save não contém dados válidos.";
                return false;
            }

            if (data.schemaVersion > SaveData.CurrentSchemaVersion)
            {
                error = "Este save foi criado por uma versão mais nova do jogo.";
                return false;
            }

            if (data.schemaVersion < 2)
            {
                if (data.player == null)
                    data.player = new PlayerSaveData();

                if (data.completedQuestIds == null)
                    data.completedQuestIds = new System.Collections.Generic.List<string>();

                if (data.unlockedFastTravelIds == null)
                    data.unlockedFastTravelIds = new System.Collections.Generic.List<string>();

                if (data.persistentWorldFlags == null)
                    data.persistentWorldFlags = new System.Collections.Generic.List<string>();

                data.schemaVersion = 2;
            }

            if (data.player == null)
                data.player = new PlayerSaveData();

            if (data.completedQuestIds == null)
                data.completedQuestIds = new System.Collections.Generic.List<string>();

            if (data.unlockedFastTravelIds == null)
                data.unlockedFastTravelIds = new System.Collections.Generic.List<string>();

            if (data.persistentWorldFlags == null)
                data.persistentWorldFlags = new System.Collections.Generic.List<string>();

            data.schemaVersion = SaveData.CurrentSchemaVersion;
            return true;
        }
    }
}

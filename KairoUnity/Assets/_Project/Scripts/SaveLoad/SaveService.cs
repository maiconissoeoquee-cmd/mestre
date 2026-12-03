using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace Kairo.SaveLoad
{
    /// <summary>Save JSON com arquivo temporário e backup. Slots válidos: 0 a 4.</summary>
    public sealed class SaveService
    {
        private const int MinimumSlot = 0;
        private const int MaximumSlot = 4;

        private static string DirectoryPath
        {
            get { return Path.Combine(Application.persistentDataPath, "Kairo", "Saves"); }
        }

        public bool Save(int slot, SaveData data, out string error)
        {
            error = null;

            if (!IsValidSlot(slot))
            {
                error = "Slot inválido. Use um valor entre 0 e 4.";
                return false;
            }

            if (data == null)
            {
                error = "Não há dados para salvar.";
                return false;
            }

            string path = GetPath(slot);
            string temporaryPath = path + ".tmp";
            string backupPath = path + ".bak";

            try
            {
                Directory.CreateDirectory(DirectoryPath);
                data.slot = slot;
                data.schemaVersion = SaveData.CurrentSchemaVersion;
                data.savedAtUtcTicks = DateTime.UtcNow.Ticks;

                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(temporaryPath, json, new UTF8Encoding(false));

                if (File.Exists(path))
                    File.Copy(path, backupPath, true);

                if (File.Exists(path))
                    File.Delete(path);

                File.Move(temporaryPath, path);

                // O backup é mantido após a gravação para permitir recuperação
                // caso o arquivo principal seja corrompido posteriormente.
                return true;
            }
            catch (Exception exception)
            {
                error = "Falha ao salvar: " + exception.Message;

                try
                {
                    if (!File.Exists(path) && File.Exists(backupPath))
                        File.Copy(backupPath, path, true);
                }
                catch (Exception recoveryException)
                {
                    Debug.LogError("Falha ao recuperar backup: " + recoveryException.Message);
                }

                TryDelete(temporaryPath);
                return false;
            }
        }

        public bool Load(int slot, out SaveData data, out string error)
        {
            data = null;
            error = null;

            if (!IsValidSlot(slot))
            {
                error = "Slot inválido. Use um valor entre 0 e 4.";
                return false;
            }

            string path = GetPath(slot);
            string backupPath = path + ".bak";

            if (!File.Exists(path) && !File.Exists(backupPath))
            {
                error = "Este slot ainda não possui save.";
                return false;
            }

            if (TryRead(path, slot, out data, out error))
                return true;

            string primaryError = error;
            if (TryRead(backupPath, slot, out data, out error))
            {
                Debug.LogWarning("Save principal inválido; backup carregado para o slot " + slot + ".");
                return true;
            }

            error = "Save principal e backup inválidos. Principal: " + primaryError + " Backup: " + error;
            return false;
        }

        public bool Delete(int slot, out string error)
        {
            error = null;

            if (!IsValidSlot(slot))
            {
                error = "Slot inválido. Use um valor entre 0 e 4.";
                return false;
            }

            try
            {
                TryDelete(GetPath(slot));
                TryDelete(GetPath(slot) + ".bak");
                TryDelete(GetPath(slot) + ".tmp");
                return true;
            }
            catch (Exception exception)
            {
                error = "Falha ao apagar save: " + exception.Message;
                return false;
            }
        }

        private static bool TryRead(string path, int slot, out SaveData data, out string error)
        {
            data = null;
            error = null;

            if (!File.Exists(path))
            {
                error = "Arquivo não encontrado.";
                return false;
            }

            try
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                SaveData parsed = JsonUtility.FromJson<SaveData>(json);

                if (!SaveMigrator.TryMigrate(parsed, out error))
                    return false;

                if (parsed.slot != slot)
                {
                    error = "O slot gravado não corresponde ao arquivo.";
                    return false;
                }

                data = parsed;
                return true;
            }
            catch (Exception exception)
            {
                error = exception.Message;
                return false;
            }
        }

        private static string GetPath(int slot)
        {
            return Path.Combine(DirectoryPath, "slot_" + slot + ".json");
        }

        private static bool IsValidSlot(int slot)
        {
            return slot >= MinimumSlot && slot <= MaximumSlot;
        }

        private static void TryDelete(string path)
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}

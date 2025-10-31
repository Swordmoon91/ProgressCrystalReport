using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace ProgressCrystalReport.Utils
{
    /// <summary>
    /// Classe di utilità per operazioni sui file
    /// </summary>
    public static class FileHelper
    {
        private const char ParameterSeparator = (char)1;

        /// <summary>
        /// Verifica che il file esista
        /// </summary>
        public static bool FileExists(string path) => File.Exists(path);

        /// <summary>
        /// Crea la directory se non esiste
        /// </summary>
        public static void EnsureDirectoryExists(string path)
        {
            var directory = Path.GetDirectoryName(path);
            if (string.IsNullOrEmpty(directory) || Directory.Exists(directory)) return;

            LogHelper.LogDebug($"Creazione directory: {directory}");
            Directory.CreateDirectory(directory);
        }

        /// <summary>
        /// Legge i parametri da un file separati da CHAR(1)
        /// </summary>
        public static List<string> ReadParametersFromFile(string paramFilePath)
        {
            try
            {
                if (!FileExists(paramFilePath))
                {
                    LogHelper.LogAndDisplay($"ERRORE: Il file dei parametri '{paramFilePath}' non esiste.", LogLevel.Error);
                    return [];
                }

                var fileContent = File.ReadAllText(paramFilePath);
                var parameters = fileContent
                    .Split(ParameterSeparator, StringSplitOptions.RemoveEmptyEntries)
                    .ToList();

                LogHelper.LogDebug($"Trovati {parameters.Count} parametri nel file");
                return parameters;
            }
            catch (Exception ex)
            {
                LogHelper.LogError($"Errore durante la lettura del file dei parametri: {ex.Message}", ex);
                Console.WriteLine($"ERRORE: Impossibile leggere il file dei parametri: {ex.Message}");
                return [];
            }
        }

        /// <summary>
        /// Genera un nome file di default per l'output
        /// </summary>
        public static string GenerateDefaultOutputPath(string extension = "pdf") =>
            Path.Combine(Environment.CurrentDirectory, $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.{extension}");
    }
}
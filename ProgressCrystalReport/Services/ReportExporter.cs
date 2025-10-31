using System;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ProgressCrystalReport.Utils;

namespace ProgressCrystalReport.Services
{
    /// <summary>
    /// Gestore dell'esportazione dei report
    /// </summary>
    public class ReportExporter
    {
        /// <summary>
        /// Determina il formato di esportazione in base all'estensione del file
        /// </summary>
        public ExportFormatType DetermineExportFormat(string outputPath)
        {
            var extension = Path.GetExtension(outputPath).ToLower();
            LogHelper.LogDebug($"Determinazione formato dal file: {outputPath}, estensione: {extension}");

            var formatType = extension switch
            {
                ".pdf" => ExportFormatType.PortableDocFormat,
                ".doc" or ".docx" => ExportFormatType.WordForWindows,
                ".xls" or ".xlsx" => ExportFormatType.Excel,
                ".rtf" => ExportFormatType.RichText,
                ".html" or ".htm" => ExportFormatType.HTML40,
                ".csv" => ExportFormatType.CharacterSeparatedValues,
                _ => GetDefaultFormat(extension)
            };

            LogHelper.LogInfo($"Formato di esportazione selezionato: {formatType}");
            return formatType;
        }

        /// <summary>
        /// Ottiene il formato predefinito quando l'estensione non è riconosciuta
        /// </summary>
        private static ExportFormatType GetDefaultFormat(string extension)
        {
            LogHelper.LogWarning($"Estensione non riconosciuta: {extension}. Utilizzo formato PDF predefinito.");
            return ExportFormatType.PortableDocFormat;
        }

        /// <summary>
        /// Esporta il report nel formato specificato
        /// </summary>
        public void ExportReport(ReportDocument reportDocument, string outputPath, ExportFormatType formatType)
        {
            try
            {
                LogHelper.LogInfo($"Inizio esportazione in formato {formatType} su {outputPath}");

                // Configura le opzioni di esportazione
                var exportOptions = reportDocument.ExportOptions;
                exportOptions.ExportFormatType = formatType;
                exportOptions.DestinationOptions = new DiskFileDestinationOptions
                {
                    DiskFileName = outputPath
                };

                // Esporta il report
                LogHelper.LogDebug("Esecuzione export...");
                reportDocument.Export();
                LogHelper.LogInfo("Esportazione completata con successo");
            }
            catch (Exception ex)
            {
                LogHelper.LogError($"Errore durante l'esportazione: {ex.Message}", ex);
                throw new Exception($"Errore durante l'esportazione del report: {ex.Message}", ex);
            }
        }
    }
}
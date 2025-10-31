// Services/ReportExecutor.cs (continuazione)
using System;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ProgressCrystalReport.Models;
using ProgressCrystalReport.Utils;
using System.IO;
using System.Diagnostics;

namespace ProgressCrystalReport.Services
{
    /// <summary>
    /// Gestore dell'esecuzione dei report
    /// </summary>
    public class ReportExecutor
    {
        private readonly ParameterManager _parameterManager;
        private readonly ReportExporter _reportExporter;

        public ReportExecutor()
        {
            _parameterManager = new ParameterManager();
            _reportExporter = new ReportExporter();
        }

        /// <summary>
        /// Esegue il report con i parametri specificati
        /// </summary>
        public void ExecuteReport(ApplicationParameters appParams)
        {
            LogHelper.LogAndDisplay("Avvio del report in corso...");

            // Verifica i percorsi e i parametri
            ValidateParameters(appParams);

            // Carica parametri dal file se specificato
            _parameterManager.LoadParametersFromFile(appParams);

            // Crea l'istanza del report con gestione automatica delle risorse
            using ReportDocument reportDocument = new();

            try
            {
                // Carica il file del report (.rpt)
                LogHelper.LogAndDisplay($"Caricamento del report: {appParams.ReportPath}");
                reportDocument.Load(appParams.ReportPath);

                // Configura la connessione ODBC
                var connectionInfo = CreateConnectionInfo(appParams);

                // Configura i parametri
                _parameterManager.SetReportParameters(reportDocument, appParams);

                // Configura la connessione ODBC
                LogHelper.LogAndDisplay("Configurazione connessione ODBC...");
                SetDBLogonForReport(connectionInfo, reportDocument);

                // Aggiorna il report (recupera i dati)
                LogHelper.LogAndDisplay("Recupero dei dati...");
                reportDocument.Refresh();

                // Gestisci l'output
                HandleOutput(reportDocument, appParams);

                LogHelper.LogAndDisplay("Operazione completata con successo.");
            }
            catch (Exception ex)
            {
                LogHelper.LogError($"Errore durante la generazione del report: {ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// Verifica che i parametri siano validi
        /// </summary>
        private void ValidateParameters(ApplicationParameters appParams)
        {
            // Controlla che il file del report esista
            if (!FileHelper.FileExists(appParams.ReportPath))
            {
                LogHelper.LogError($"File del report non trovato: {appParams.ReportPath}");
                Console.WriteLine($"ERRORE: Il file del report '{appParams.ReportPath}' non esiste.");
                throw new FileNotFoundException($"Il file del report non esiste: {appParams.ReportPath}");
            }

            LogHelper.LogInfo($"Report path: {appParams.ReportPath}");
            LogHelper.LogInfo($"DSN ODBC: {appParams.OdbcDsn}");
            if (!string.IsNullOrEmpty(appParams.Username)) LogHelper.LogInfo($"Username ODBC: {appParams.Username}");
            if (!string.IsNullOrEmpty(appParams.OutputPath)) LogHelper.LogInfo($"Output path: {appParams.OutputPath}");
        }

        /// <summary>
        /// Crea l'oggetto ConnectionInfo
        /// </summary>
        private static ConnectionInfo CreateConnectionInfo(ApplicationParameters appParams) => new()
        {
            ServerName = appParams.OdbcDsn,
            DatabaseName = "", // Potrebbe non essere necessario con ODBC
            UserID = appParams.Username ?? string.Empty,
            Password = appParams.Password ?? string.Empty
        };

        /// <summary>
        /// Imposta le credenziali per tutte le tabelle nel report
        /// </summary>
        private void SetDBLogonForReport(ConnectionInfo connectionInfo, ReportDocument reportDocument)
        {
            LogHelper.LogDebug("Applicazione informazioni di connessione alle tabelle...");
            try
            {
                // Applica le informazioni di login a tutte le tabelle nel report
                foreach (Table table in reportDocument.Database.Tables)
                {
                    TableLogOnInfo tableLogonInfo = table.LogOnInfo;
                    tableLogonInfo.ConnectionInfo = connectionInfo;
                    table.ApplyLogOnInfo(tableLogonInfo);
                    LogHelper.LogDebug($"Applicata connessione alla tabella: {table.Name}");
                }

                // Per i subreport
                foreach (ReportDocument subreport in reportDocument.Subreports)
                {
                    LogHelper.LogDebug($"Applicazione connessione al subreport: {subreport.Name}");
                    foreach (Table table in subreport.Database.Tables)
                    {
                        TableLogOnInfo tableLogonInfo = table.LogOnInfo;
                        tableLogonInfo.ConnectionInfo = connectionInfo;
                        table.ApplyLogOnInfo(tableLogonInfo);
                        LogHelper.LogDebug($"Applicata connessione alla tabella del subreport: {table.Name}");
                    }
                }
                LogHelper.LogInfo("Connessione applicata a tutte le tabelle");
            }
            catch (Exception ex)
            {
                LogHelper.LogError($"Errore nell'applicazione della connessione: {ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// Gestisce l'output del report
        /// </summary>
        private void HandleOutput(ReportDocument reportDocument, ApplicationParameters appParams)
        {
            if (string.IsNullOrEmpty(appParams.OutputPath))
            {
                ExportAndOpenDefaultOutput(reportDocument);
            }
            else
            {
                ExportToSpecifiedPath(reportDocument, appParams.OutputPath);
            }
        }

        /// <summary>
        /// Esporta in PDF predefinito e apre il file
        /// </summary>
        private void ExportAndOpenDefaultOutput(ReportDocument reportDocument)
        {
            var defaultPath = FileHelper.GenerateDefaultOutputPath();
            LogHelper.LogAndDisplay($"Nessun percorso di output specificato. Esportazione in: {defaultPath}");
            _reportExporter.ExportReport(reportDocument, defaultPath, ExportFormatType.PortableDocFormat);

            // Apri il PDF con l'applicazione predefinita
            LogHelper.LogAndDisplay("Apertura del file...");
            Process.Start(new ProcessStartInfo
            {
                FileName = defaultPath,
                UseShellExecute = true
            });
        }

        /// <summary>
        /// Esporta nel percorso specificato
        /// </summary>
        private void ExportToSpecifiedPath(ReportDocument reportDocument, string outputPath)
        {
            LogHelper.LogAndDisplay($"Esportazione del report in: {outputPath}");

            // Assicurati che la directory di output esista
            FileHelper.EnsureDirectoryExists(outputPath);

            // Determina il formato di esportazione in base all'estensione del file
            var formatType = _reportExporter.DetermineExportFormat(outputPath);
            LogHelper.LogDebug($"Formato di esportazione: {formatType}");
            _reportExporter.ExportReport(reportDocument, outputPath, formatType);

            LogHelper.LogAndDisplay($"Report esportato con successo in: {outputPath}");
        }
    }
}

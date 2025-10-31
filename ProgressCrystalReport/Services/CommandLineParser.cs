// Services/CommandLineParser.cs
using System;
using System.Collections.Generic;
using ProgressCrystalReport.Models;
using ProgressCrystalReport.Utils;
using System.Configuration;

namespace ProgressCrystalReport.Services
{
    /// <summary>
    /// Gestore del parsing dei parametri di riga di comando
    /// </summary>
    public class CommandLineParser
    {
        /// <summary>
        /// Analizza gli argomenti della riga di comando
        /// </summary>
        public ApplicationParameters Parse(string[] args)
        {
            LogHelper.LogDebug($"Parsing di {args.Length} parametri");

            var (parsedParams, reportParams) = ParseParametri(args);
            ApplicationParameters appParams = new();

            // Verifica presenza dei parametri obbligatori o recupero dei valori di default
            ResolveReportPath(parsedParams, appParams);
            ResolveOdbcDsn(parsedParams, appParams);

            // Parametri opzionali
            appParams.Username = parsedParams.GetValueOrDefault("-u", string.Empty);
            appParams.Password = parsedParams.GetValueOrDefault("-p", string.Empty);

            // Output path
            ResolveOutputPath(parsedParams, appParams);

            // Parametri del file
            if (parsedParams.ContainsKey("-f"))
            {
                appParams.ParameterFilePath = parsedParams["-f"];
                // I parametri effettivi verranno caricati successivamente
            }

            // Aggiungi i parametri del report parsati da -P:nome
            appParams.ReportParameters.AddRange(reportParams.Values);

            return appParams;
        }

        /// <summary>
        /// Mostra il messaggio di aiuto
        /// </summary>
        public void ShowHelp()
        {
            LogHelper.LogInfo("Visualizzazione messaggio di aiuto");
            Console.WriteLine("=== PROGRESSCRYSTALREPORT - AIUTO ===");
            Console.WriteLine("Utilizzo: ProgressCrystalReport.exe [opzioni]");
            Console.WriteLine("\nOpzioni:");
            Console.WriteLine("  -r <percorso>       Percorso completo del file report (.rpt) [OBBLIGATORIO]");
            Console.WriteLine("  -d <nome>           Nome DSN ODBC [OBBLIGATORIO]");
            Console.WriteLine("  -u <username>       Username per la connessione ODBC");
            Console.WriteLine("  -p <password>       Password per la connessione ODBC");
            Console.WriteLine("  -o <percorso>       Percorso di output per il report esportato");
            Console.WriteLine("  -P:<nome> <valore>  Parametro per il report (es. -P:CustomerID 12345)");
            Console.WriteLine("  -f <file>           File di parametri separati da CHAR(1)");
            Console.WriteLine("  -h, --help          Mostra questo messaggio di aiuto");
            Console.WriteLine("\nEsempio:");
            Console.WriteLine("  ProgressCrystalReport.exe -r \"C:\\report.rpt\" -d \"MioDSN\" -u \"admin\" -p \"password\" -o \"C:\\output.pdf\" -P:Data \"2023-01-01\"");
            Console.WriteLine("  ProgressCrystalReport.exe -r \"C:\\report.rpt\" -d \"MioDSN\" -f \"parametri.txt\"");
        }

        /// <summary>
        /// Parsing dei parametri della riga di comando
        /// </summary>
        private (Dictionary<string, string> StandardParams, Dictionary<string, string> ReportParams) ParseParametri(string[] args)
        {
            Dictionary<string, string> parametri = [];
            Dictionary<string, string> reportParams = [];

            for (int i = 0; i < args.Length; i++)
            {
                if (args[i].StartsWith("-P:", StringComparison.OrdinalIgnoreCase))
                {
                    // Parametro del report (es. -P:CustomerID 12345)
                    string paramName = args[i][3..]; // Rimuove "-P:"
                    string paramValue = string.Empty;

                    // Controlla se c'è un valore dopo il parametro
                    if (i + 1 < args.Length && !args[i + 1].StartsWith("-"))
                    {
                        paramValue = args[i + 1];
                        i++; // Avanza all'argomento successivo
                    }

                    reportParams[paramName] = paramValue;
                    LogHelper.LogDebug($"Parametro report trovato: {paramName}={paramValue}");
                }
                else if (args[i].StartsWith("-"))
                {
                    // Parametro standard
                    string chiave = args[i];
                    string valore = string.Empty;

                    // Controlla se c'è un valore dopo la chiave
                    if (i + 1 < args.Length && !args[i + 1].StartsWith("-"))
                    {
                        valore = args[i + 1];
                        i++; // Avanza all'argomento successivo
                    }

                    parametri[chiave] = valore;
                    LogHelper.LogDebug($"Parametro trovato: {chiave}={valore}");
                }
            }

            return (parametri, reportParams);
        }

        /// <summary>
        /// Risolve il percorso del report
        /// </summary>
        private void ResolveReportPath(Dictionary<string, string> parsedParams, ApplicationParameters appParams)
        {
            appParams.ReportPath = ResolveParameter(parsedParams, "-r", "DefaultReportPath", true, "report");
        }

        /// <summary>
        /// Risolve il DSN ODBC
        /// </summary>
        private void ResolveOdbcDsn(Dictionary<string, string> parsedParams, ApplicationParameters appParams)
        {
            appParams.OdbcDsn = ResolveParameter(parsedParams, "-d", "DefaultOdbcDsn", true, "DSN");
        }

        /// <summary>
        /// Risolve il percorso di output
        /// </summary>
        private void ResolveOutputPath(Dictionary<string, string> parsedParams, ApplicationParameters appParams)
        {
            appParams.OutputPath = ResolveParameter(parsedParams, "-o", "DefaultOutputPath", false, "output");
        }

        /// <summary>
        /// Risolve un parametro dalla riga di comando o dal config
        /// </summary>
        private static string ResolveParameter(Dictionary<string, string> parsedParams, string paramKey,
            string configKey, bool isRequired, string paramName)
        {
            if (parsedParams.TryGetValue(paramKey, out var value))
            {
                return value;
            }

            // Cerca il valore di default nel config
            var defaultValue = ConfigurationManager.AppSettings[configKey];
            if (!string.IsNullOrEmpty(defaultValue))
            {
                LogHelper.LogInfo($"Nessun parametro {paramKey} specificato, utilizzo valore predefinito: {defaultValue}");
                return defaultValue;
            }

            if (isRequired)
            {
                LogHelper.LogError($"Parametro obbligatorio {paramKey} mancante e nessun valore predefinito");
                Console.WriteLine($"ERRORE: Il parametro {paramKey} ({paramName}) è obbligatorio.");
            }

            return string.Empty;
        }
    }
}
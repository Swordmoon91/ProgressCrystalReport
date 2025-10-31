// Models/ApplicationParameters.cs
using System.Collections.Generic;

namespace ProgressCrystalReport.Models
{
    /// <summary>
    /// Rappresenta i parametri dell'applicazione forniti da riga di comando
    /// </summary>
    public class ApplicationParameters
    {
        // Parametri obbligatori
        public string ReportPath { get; set; } = string.Empty;
        public string OdbcDsn { get; set; } = string.Empty;

        // Parametri opzionali
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string OutputPath { get; set; } = string.Empty;
        public string ParameterFilePath { get; set; } = string.Empty;

        // Parametri del report
        public List<string> ReportParameters { get; set; } = [];

        /// <summary>
        /// Verifica che i parametri obbligatori siano presenti
        /// </summary>
        public bool IsValid() => !string.IsNullOrEmpty(ReportPath) && !string.IsNullOrEmpty(OdbcDsn);
    }
}
// Models/ConnectionConfig.cs
namespace ProgressCrystalReport.Models
{
    /// <summary>
    /// Rappresenta la configurazione di connessione per Crystal Reports
    /// </summary>
    public class ConnectionConfig
    {
        public string ServerName { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public string UserID { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
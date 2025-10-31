// Services/ParameterManager.cs
using System;
using System.Collections.Generic;
using CrystalDecisions.CrystalReports.Engine;
using ProgressCrystalReport.Models;
using ProgressCrystalReport.Utils;

namespace ProgressCrystalReport.Services
{
    /// <summary>
    /// Gestore dei parametri del report
    /// </summary>
    public class ParameterManager
    {
        /// <summary>
        /// Carica i parametri dal file se specificato
        /// </summary>
        public void LoadParametersFromFile(ApplicationParameters appParams)
        {
            if (!string.IsNullOrEmpty(appParams.ParameterFilePath))
            {
                LogHelper.LogInfo($"Lettura parametri dal file: {appParams.ParameterFilePath}");
                appParams.ReportParameters = FileHelper.ReadParametersFromFile(appParams.ParameterFilePath);
            }
        }

        /// <summary>
        /// Analizza e imposta i parametri del report
        /// </summary>
        public void SetReportParameters(ReportDocument reportDocument, ApplicationParameters appParams)
        {
            // Ottieni i parametri richiesti dal report
            var paramFields = reportDocument.DataDefinition.ParameterFields;

            LogHelper.LogAndDisplay($"Numero Parametri richiesti: {paramFields.Count}");

            // Estrai informazioni sui parametri
            var parameters = GetReportParameters(paramFields);

            // Mostra informazioni sui parametri
            DisplayParameterInfo(parameters);

            // Verifica se mancano parametri o ce ne sono troppi
            CheckParameterCount(appParams.ReportParameters, parameters);

            // Imposta i parametri
            SetParameters(reportDocument, parameters, appParams.ReportParameters);
        }

        /// <summary>
        /// Ottiene la lista dei parametri dal report
        /// </summary>
        private List<ReportParameter> GetReportParameters(ParameterFieldDefinitions paramFields)
        {
            List<ReportParameter> parameters = [];

            foreach (ParameterFieldDefinition param in paramFields)
            {
                ReportParameter reportParam = new()
                {
                    Name = param.Name,
                    Type = param.ParameterValueKind,
                    IsRequired = !param.IsOptionalPrompt,
                    IsMultiValue = param.EnableAllowMultipleValue,
                    Description = param.PromptText
                };

                // Se ci sono valori predefiniti, li salva
                if (param.DefaultValues != null && param.DefaultValues.Count > 0)
                {
                    reportParam.DefaultValue = param.DefaultValues[0].ToString();
                }

                parameters.Add(reportParam);

                LogHelper.LogDebug($"Parametro trovato: {reportParam.Name}, " +
                                   $"Tipo: {ParameterTypeConverter.GetParameterTypeName(reportParam.Type)}, " +
                                   $"Obbligatorio: {reportParam.IsRequired}, " +
                                   $"Multivalore: {reportParam.IsMultiValue}");
            }

            return parameters;
        }

        /// <summary>
        /// Visualizza informazioni sui parametri
        /// </summary>
        private void DisplayParameterInfo(List<ReportParameter> parameters)
        {
            Console.WriteLine("\nParametri richiesti dal report:");
            Console.WriteLine("{0,-25} {1,-15} {2,-10} {3,-10}", "Nome", "Tipo", "Obbligatorio", "Multivalore");
            Console.WriteLine(new string('-', 70));

            foreach (ReportParameter param in parameters)
            {
                Console.WriteLine("{0,-25} {1,-15} {2,-10} {3,-10}",
                                 param.Name,
                                 ParameterTypeConverter.GetParameterTypeName(param.Type),
                                 param.IsRequired ? "Sì" : "No",
                                 param.IsMultiValue ? "Sì" : "No");

                // Se ci sono valori predefiniti, mostrali
                if (!string.IsNullOrEmpty(param.DefaultValue))
                {
                    Console.WriteLine("  Valore predefinito: {0}", param.DefaultValue);
                }

                // Se ci sono descrizioni, mostrali
                if (!string.IsNullOrEmpty(param.Description))
                {
                    Console.WriteLine("  Descrizione: {0}", param.Description);
                }
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Verifica se mancano parametri o ce ne sono troppi
        /// </summary>
        private static void CheckParameterCount(List<string> reportParams, List<ReportParameter> parameters)
        {
            var requiredCount = parameters.Count;

            if (reportParams.Count < requiredCount)
            {
                var missingCount = requiredCount - reportParams.Count;
                LogHelper.LogAndDisplay($"ATTENZIONE: Mancano {missingCount} parametri, verranno aggiunte stringhe vuote", LogLevel.Warning);

                // Mostra quali parametri mancano e aggiungi stringhe vuote
                for (var i = reportParams.Count; i < requiredCount; i++)
                {
                    var paramName = i < parameters.Count ? parameters[i].Name : $"Parametro {i + 1}";
                    Console.WriteLine($"  Parametro mancante n. {i + 1}: {paramName}");
                    LogHelper.LogWarning($"Parametro mancante n. {i + 1}: {paramName}");
                    reportParams.Add(null);
                }
            }
            else if (reportParams.Count > requiredCount)
            {
                LogHelper.LogAndDisplay(
                    $"ATTENZIONE: Sono stati forniti {reportParams.Count} parametri ma il report ne richiede solo {requiredCount}. I parametri extra verranno ignorati.",
                    LogLevel.Warning);
            }
        }

        /// <summary>
        /// Imposta i parametri sul report
        /// </summary>
        private static void SetParameters(ReportDocument reportDocument, List<ReportParameter> parameters, List<string> reportParams)
        {
            if (reportParams.Count == 0) return;

            var paramCount = Math.Min(reportParams.Count, parameters.Count);
            LogHelper.LogAndDisplay($"Impostazione parametri del report:");

            for (var i = 0; i < paramCount; i++)
            {
                var param = parameters[i];
                var paramValue = reportParams[i];

                Console.WriteLine($"  Parametro {i + 1} ({param.Name}): {paramValue}");
                LogHelper.LogDebug($"Parametro {i + 1} ({param.Name}): {paramValue}");

                SetSingleParameter(reportDocument, param, paramValue, i);
            }
        }

        /// <summary>
        /// Imposta un singolo parametro con fallback multipli
        /// </summary>
        private static void SetSingleParameter(ReportDocument reportDocument, ReportParameter param, string value, int index)
        {
            // Tentativo 1: Conversione al tipo corretto
            if (TrySetParameter(() =>
            {
                var convertedValue = ParameterTypeConverter.ConvertParameterValue(value, param.Type);
                reportDocument.SetParameterValue(param.Name, convertedValue);
                LogHelper.LogDebug($"Valore convertito al tipo {param.Type}: {convertedValue}");
            }, $"Parametro {param.Name} impostato con conversione tipo"))
            {
                return;
            }

            // Tentativo 2: Passa come stringa
            if (TrySetParameter(() =>
            {
                LogHelper.LogDebug($"Tentativo di impostare il parametro {param.Name} come stringa");
                reportDocument.SetParameterValue(param.Name, value);
            }, $"Parametro {param.Name} impostato come stringa"))
            {
                return;
            }

            // Tentativo 3: Usa l'indice
            if (!TrySetParameter(() =>
            {
                LogHelper.LogDebug($"Ultimo tentativo usando l'indice {index}");
                reportDocument.SetParameterValue(index, value);
            }, $"Parametro {param.Name} impostato usando indice"))
            {
                LogHelper.LogError($"Impossibile impostare il parametro {param.Name} con nessun metodo");
                Console.WriteLine($"  ERRORE: Impossibile impostare il parametro {param.Name}");
            }
        }

        /// <summary>
        /// Tenta di eseguire un'azione e gestisce le eccezioni
        /// </summary>
        private static bool TrySetParameter(Action action, string successMessage)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.LogDebug($"Tentativo fallito: {ex.Message}");
                return false;
            }
        }
    }
}
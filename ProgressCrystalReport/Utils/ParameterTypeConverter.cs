using System;
using CrystalDecisions.Shared;

namespace ProgressCrystalReport.Utils
{
    /// <summary>
    /// Classe di utilità per la conversione dei parametri
    /// </summary>
    public static class ParameterTypeConverter
    {
        /// <summary>
        /// Restituisce il nome leggibile del tipo di parametro
        /// </summary>
        public static string GetParameterTypeName(ParameterValueKind valueKind) => valueKind switch
        {
            ParameterValueKind.BooleanParameter => "Boolean",
            ParameterValueKind.CurrencyParameter => "Currency",
            ParameterValueKind.DateParameter => "Date",
            ParameterValueKind.DateTimeParameter => "DateTime",
            ParameterValueKind.NumberParameter => "Number",
            ParameterValueKind.StringParameter => "String",
            ParameterValueKind.TimeParameter => "Time",
            _ => valueKind.ToString()
        };

        /// <summary>
        /// Converte una stringa nel tipo appropriato per un parametro Crystal Reports
        /// </summary>
        public static object ConvertParameterValue(string value, ParameterValueKind parameterType)
        {
            if (string.IsNullOrEmpty(value))
            {
                return parameterType == ParameterValueKind.StringParameter ? string.Empty : DBNull.Value;
            }

            try
            {
                return parameterType switch
                {
                    ParameterValueKind.BooleanParameter => ConvertToBoolean(value),
                    ParameterValueKind.NumberParameter => double.TryParse(value, out var doubleResult) ? doubleResult : 0,
                    ParameterValueKind.CurrencyParameter => decimal.TryParse(value, out var decimalResult) ? decimalResult : 0m,
                    ParameterValueKind.DateParameter => DateTime.TryParse(value, out var dateResult) ? dateResult.Date : DBNull.Value,
                    ParameterValueKind.DateTimeParameter => DateTime.TryParse(value, out var dateTimeResult) ? dateTimeResult : DBNull.Value,
                    ParameterValueKind.TimeParameter => DateTime.TryParse(value, out var timeResult) ? timeResult.TimeOfDay : DBNull.Value,
                    _ => value
                };
            }
            catch (Exception ex)
            {
                LogHelper.LogWarning($"Errore durante la conversione del valore '{value}' al tipo {parameterType}: {ex.Message}");
                return value;
            }
        }

        /// <summary>
        /// Converte una stringa a booleano supportando vari formati
        /// </summary>
        private static bool ConvertToBoolean(string value)
        {
            if (bool.TryParse(value, out var result))
                return result;

            var upperValue = value.Trim().ToUpperInvariant();
            return upperValue is "SI" or "S" or "1" or "TRUE" or "T" or "Y" or "YES";
        }
    }
}
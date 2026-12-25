using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    public class DailyExchangeRates
    {
        public string Date { get; set; } = string.Empty;

        public string Base { get; set; } = string.Empty;

        public Dictionary<string, decimal> Rates { get; set; }

        public DailyExchangeRates()
        {
            Rates = new Dictionary<string, decimal>();
        }
    }
}
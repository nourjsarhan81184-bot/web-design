namespace CurrencyConverter.Models
{
    public class CurrencyRate
    {
        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public decimal Rate { get; set; }

        public CurrencyRate()
        {
        }

        public CurrencyRate(string code, string name, decimal rate)
        {
            Code = code;
            Name = name;
            Rate = rate;
        }
    }
}
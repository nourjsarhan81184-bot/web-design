namespace CurrencyConverter.Services
{
    internal class ConversionService
    {
        public decimal Convert(decimal amount, decimal sourceRate, decimal targetRate)
        {
            if (amount < 0)
                throw new ArgumentException("المبلغ لا يمكن أن يكون سالباً.");

            if (sourceRate <= 0 || targetRate <= 0)
                throw new ArgumentException("أسعار العملات غير صحيحة.");

            return amount * (targetRate / sourceRate);
        }
    }
}
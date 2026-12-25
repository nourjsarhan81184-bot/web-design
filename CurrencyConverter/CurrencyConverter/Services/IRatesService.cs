using System;
using System.Collections.Generic;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public interface IRatesService
    {
        SortedList<DateTime, DailyExchangeRates> Archive { get; }

        void LoadInitialFiles();

        void ImportFiles(IEnumerable<string> filePaths);
    }
}
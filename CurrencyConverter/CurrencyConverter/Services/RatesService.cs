using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class RatesService : IRatesService
    {
        public SortedList<DateTime, DailyExchangeRates> Archive { get; private set; }

        public RatesService()
        {
            Archive = new SortedList<DateTime, DailyExchangeRates>();
        }

        public void LoadInitialFiles()
        {
            string dataFolder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data"
            );

            if (!Directory.Exists(dataFolder))
            {
                throw new DirectoryNotFoundException(
                    "مجلد Data غير موجود."
                );
            }

            string[] files = Directory.GetFiles(dataFolder, "*.json");

            if (files.Length == 0)
            {
                throw new FileNotFoundException(
                    "لم يتم العثور على ملفات الأسعار."
                );
            }

            foreach (string file in files)
            {
                LoadFile(file);
            }
        }

        public void ImportFiles(IEnumerable<string> filePaths)
        {
            foreach (string filePath in filePaths)
            {
                LoadFile(filePath);
            }
        }

        private void LoadFile(string filePath)
        {
            string json = File.ReadAllText(filePath);

            DailyExchangeRates? dailyRates =
                JsonSerializer.Deserialize<DailyExchangeRates>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );

            if (dailyRates == null)
            {
                throw new InvalidDataException(
                    "ملف الأسعار فارغ أو غير صالح."
                );
            }

            if (!DateTime.TryParseExact(
                dailyRates.Date,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date))
            {
                throw new InvalidDataException(
                    "تاريخ ملف الأسعار غير صحيح."
                );
            }

            if (dailyRates.Base != "USD")
            {
                throw new InvalidDataException(
                    "العملة الأساسية يجب أن تكون USD."
                );
            }

            if (dailyRates.Rates == null ||
                dailyRates.Rates.Count == 0)
            {
                throw new InvalidDataException(
                    "لا توجد أسعار عملات في الملف."
                );
            }

            if (!dailyRates.Rates.TryGetValue("USD", out decimal usdRate)
                || usdRate != 1m)
            {
                throw new InvalidDataException(
                    "يجب أن يكون سعر USD مساوياً لـ 1."
                );
            }

            foreach (var rate in dailyRates.Rates)
            {
                if (string.IsNullOrWhiteSpace(rate.Key) ||
                    rate.Value <= 0)
                {
                    throw new InvalidDataException(
                        "توجد بيانات عملة أو أسعار غير صحيحة."
                    );
                }
            }

            Archive[date] = dailyRates;
        }
    }
}  
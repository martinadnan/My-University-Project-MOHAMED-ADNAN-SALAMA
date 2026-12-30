using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class RateRepository
    {
        private readonly SortedList<DateTime, RateFile> archive;

        private readonly Dictionary<string, string> currencyNames;

        public List<string> LastImportErrors { get; private set; }

        public RateRepository()
        {
            archive = new SortedList<DateTime, RateFile>();

            LastImportErrors = new List<string>();

            currencyNames = new Dictionary<string, string>
            {
                { "USD", "الدولار الأمريكي" },
                { "ILS", "الشيكل الإسرائيلي" },
                { "JOD", "الدينار الأردني" },
                { "EGP", "الجنيه المصري" },
                { "SAR", "الريال السعودي" },
                { "AED", "الدرهم الإماراتي" },
                { "KWD", "الدينار الكويتي" },
                { "QAR", "الريال القطري" },
                { "BHD", "الدينار البحريني" },
                { "OMR", "الريال العماني" },
                { "TRY", "الليرة التركية" }
            };
        }

        // استيراد ملفات JSON
        public int ImportFiles(string[] filePaths)
        {
            int importedCount = 0;

            LastImportErrors.Clear();

            if (filePaths == null)
                return 0;

            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            foreach (string filePath in filePaths)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(filePath))
                        continue;

                    if (!File.Exists(filePath))
                    {
                        LastImportErrors.Add(
                            "الملف غير موجود: " + filePath);

                        continue;
                    }

                    string json = File.ReadAllText(filePath);

                    RateFile rateFile =
                        serializer.Deserialize<RateFile>(json);

                    if (rateFile == null)
                        throw new Exception("محتوى الملف فارغ أو غير صالح.");

                    if (rateFile.Date == DateTime.MinValue)
                        throw new Exception("تاريخ البيانات غير صحيح.");

                    if (string.IsNullOrWhiteSpace(rateFile.BaseCurrency))
                        throw new Exception("العملة الأساسية غير محددة.");

                    if (rateFile.Rates == null ||
                        rateFile.Rates.Count == 0)
                    {
                        throw new Exception("لا توجد أسعار عملات في الملف.");
                    }

                    rateFile.BaseCurrency =
                        rateFile.BaseCurrency.Trim().ToUpperInvariant();

                    Dictionary<string, decimal> cleanRates =
                        new Dictionary<string, decimal>();

                    foreach (KeyValuePair<string, decimal> item
                        in rateFile.Rates)
                    {
                        string code = item.Key.Trim().ToUpperInvariant();

                        if (string.IsNullOrWhiteSpace(code))
                            continue;

                        if (item.Value <= 0)
                        {
                            throw new Exception(
                                "السعر غير صالح للعملة: " + code);
                        }

                        cleanRates[code] = item.Value;
                    }

                    if (!cleanRates.ContainsKey(rateFile.BaseCurrency))
                    {
                        cleanRates[rateFile.BaseCurrency] = 1m;
                    }

                    rateFile.Rates = cleanRates;

                    if (archive.ContainsKey(rateFile.Date))
                    {
                        archive[rateFile.Date] = rateFile;
                    }
                    else
                    {
                        archive.Add(rateFile.Date, rateFile);
                    }

                    importedCount++;
                }
                catch (Exception ex)
                {
                    LastImportErrors.Add(
                        Path.GetFileName(filePath) + ": " + ex.Message);
                }
            }

            return importedCount;
        }

        // الحصول على جميع الملفات مرتبة حسب التاريخ
        public List<RateFile> GetAllFiles()
        {
            return archive.Values.ToList();
        }

        // الحصول على أحدث ملف
        public RateFile GetLatestFile()
        {
            if (archive.Count == 0)
                return null;

            return archive.Values[archive.Count - 1];
        }

        // الحصول على ملف بتاريخ محدد
        public RateFile GetFile(DateTime date)
        {
            if (archive.ContainsKey(date.Date))
                return archive[date.Date];

            return null;
        }

        // الحصول على أسعار العملات في تاريخ محدد
        public List<CurrencyRate> GetRates(DateTime date)
        {
            RateFile file = GetFile(date);

            List<CurrencyRate> result =
                new List<CurrencyRate>();

            if (file == null)
                return result;

            foreach (KeyValuePair<string, decimal> item
                in file.Rates.OrderBy(x => x.Key))
            {
                string name;

                if (!currencyNames.TryGetValue(item.Key, out name))
                {
                    name = item.Key;
                }

                result.Add(
                    new CurrencyRate(
                        item.Key,
                        name,
                        item.Value
                    )
                );
            }

            return result;
        }

        // عدد الملفات المستوردة
        public int GetFileCount()
        {
            return archive.Count;
        }

        // مسح البيانات المحملة من الذاكرة
        public void Clear()
        {
            archive.Clear();
            LastImportErrors.Clear();
        }
    }
}
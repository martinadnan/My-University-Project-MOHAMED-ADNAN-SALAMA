
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;

namespace CurrencyConverter
{
    public abstract class RateRepositoryBase : IRateRepository
    {
        protected readonly JavaScriptSerializer Serializer =
            new JavaScriptSerializer();

        public abstract SortedList<DateTime, RateFile> LoadAll(string folder);

        public abstract void ImportFiles(string[] files, string folder);

        protected RateFile ReadOne(string path)
        {
            string json = File.ReadAllText(path);

            RateFile item = Serializer.Deserialize<RateFile>(json);

            DateTime parsedDate;

            if (item == null ||
                !DateTime.TryParseExact(
                    item.date,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsedDate))
            {
                throw new InvalidDataException(
                    "تاريخ الملف غير صحيح: " + Path.GetFileName(path));
            }

            if (item.rates == null ||
                !item.rates.ContainsKey("USD") ||
                item.rates["USD"] != 1m)
            {
                throw new InvalidDataException(
                    "يجب أن يحتوي الملف على USD بسعر 1.0");
            }

            foreach (var rate in item.rates)
            {
                if (string.IsNullOrWhiteSpace(rate.Key) ||
                    rate.Value <= 0)
                {
                    throw new InvalidDataException(
                        "يوجد رمز أو سعر عملة غير صالح.");
                }
            }

            item.@base = "USD";

            return item;
        }
    }
}

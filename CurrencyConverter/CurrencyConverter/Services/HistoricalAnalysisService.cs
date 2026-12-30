
using System;
using System.Collections.Generic;
using System.Linq;

namespace CurrencyConverter
{
    public class HistoricalAnalysisService
    {
        public List<KeyValuePair<DateTime, decimal>> GetSeries(
            SortedList<DateTime, RateFile> archive,
            string currency,
            DateTime from,
            DateTime to)
        {
            return archive
                .Where(x =>
                    x.Key.Date >= from.Date &&
                    x.Key.Date <= to.Date &&
                    x.Value.rates.ContainsKey(currency))
                .Select(x =>
                    new KeyValuePair<DateTime, decimal>(
                        x.Key,
                        x.Value.rates[currency]))
                .ToList();
        }
    }
}

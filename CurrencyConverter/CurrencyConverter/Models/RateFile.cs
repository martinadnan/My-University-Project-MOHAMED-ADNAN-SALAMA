using System;
using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    public class RateFile
    {
        public DateTime Date { get; set; }

        public string BaseCurrency { get; set; }

        public Dictionary<string, decimal> Rates { get; set; }

        public RateFile()
        {
            Date = DateTime.MinValue;
            BaseCurrency = "USD";
            Rates = new Dictionary<string, decimal>();
        }
    }
}
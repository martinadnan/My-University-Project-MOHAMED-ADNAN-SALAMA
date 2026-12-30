
using System;
using System.Collections.Generic;

namespace CurrencyConverter
{
    public interface IRateRepository
    {
        SortedList<DateTime, RateFile> LoadAll(string folder);

        void ImportFiles(string[] files, string folder);
    }
}


using System;
using System.Collections.Generic;
using System.Linq;

namespace CurrencyConverter
{
    public class FavoritesService
    {
        private List<Tuple<string, string>> pairs =
            new List<Tuple<string, string>>();

        public IList<Tuple<string, string>> All
        {
            get
            {
                return pairs.AsReadOnly();
            }
        }

        public bool Add(string from, string to)
        {
            bool exists = pairs.Any(
                p => p.Item1 == from && p.Item2 == to);

            if (exists)
            {
                return false;
            }

            pairs.Add(Tuple.Create(from, to));

            return true;
        }

        public void Remove(string from, string to)
        {
            pairs.RemoveAll(
                p => p.Item1 == from && p.Item2 == to);
        }

        public void Clear()
        {
            pairs.Clear();
        }
    }
}

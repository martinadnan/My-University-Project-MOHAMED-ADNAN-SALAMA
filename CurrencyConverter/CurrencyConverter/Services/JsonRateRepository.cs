
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public class JsonRateRepository : RateRepositoryBase
    {
        public override SortedList<DateTime, RateFile> LoadAll(string folder)
        {
            SortedList<DateTime, RateFile> result =
                new SortedList<DateTime, RateFile>();

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string[] files = Directory.GetFiles(folder, "*.json");

            foreach (string file in files)
            {
                try
                {
                    RateFile item = ReadOne(file);

                    DateTime date = DateTime.ParseExact(
                        item.date,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture);

                    result[date] = item;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "تعذر قراءة الملف: " +
                        Path.GetFileName(file) +
                        Environment.NewLine +
                        ex.Message,
                        "خطأ في قراءة البيانات",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }

            return result;
        }

        public override void ImportFiles(string[] files, string folder)
        {
            Directory.CreateDirectory(folder);

            foreach (string file in files)
            {
                RateFile item = ReadOne(file);

                string destination = Path.Combine(
                    folder,
                    item.date + ".json");

                File.Copy(file, destination, true);
            }
        }
    }
}

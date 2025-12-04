using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace lab6
{
    public class LuggageCatalog
    {
        public ObservableCollection<Passenger> Passengers { get; set; } = new ObservableCollection<Passenger>();

        private string FilePath
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "luggage_lab6.txt"
                );
            }
        }

        public void Add(Passenger p) => Passengers.Add(p);
        public void Remove(Passenger p) => Passengers.Remove(p);

        public List<Passenger> GetOverweightPassengers(double minWeight)
        {
            var result = new List<Passenger>();
            foreach (var p in Passengers)
                if (p.TotalWeight > minWeight)
                    result.Add(p);

            result.Sort(); 
            return result;
        }

        public void Save()
        {
            var lines = new List<string>();
            foreach (var p in Passengers)
                lines.Add($"{p.FullName}|{p.ItemsCount}|{p.TotalWeight}");
            File.WriteAllLines(FilePath, lines);
        }

        public void Load()
        {
            if (!File.Exists(FilePath)) return;

            Passengers.Clear();
            string[] lines = File.ReadAllLines(FilePath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length == 3)
                {
                    if (int.TryParse(parts[1], out int count) && double.TryParse(parts[2], out double weight))
                    {
                        try
                        {
                            var p = new Passenger(parts[0], count, weight);
                            Passengers.Add(p);
                        }
                        catch { }
                    }
                }
            }
        }
    }
}
using System;
using System.Text.RegularExpressions;

namespace lab6
{
    public class Passenger : IComparable<Passenger>
    {
        private string _fullName = "";

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ПІБ не може бути порожнім!");
                if (!Regex.IsMatch(value.Trim(), @"^[А-ЯІЄЇ][а-яієї]+\s+[А-ЯІЄЇ][а-яієї]+\s+[А-ЯІЄЇ][а-яієї]+$"))
                    throw new ArgumentException("Формат: Прізвище Ім'я По батькові");
                _fullName = value.Trim();
            }
        }

        public int ItemsCount { get; set; }
        public double TotalWeight { get; set; }

        public Passenger() { }

        public Passenger(string fullName, int itemsCount, double totalWeight)
        {
            FullName = fullName;
            ItemsCount = itemsCount > 0 ? itemsCount : throw new ArgumentException("Кількість речей > 0");
            TotalWeight = totalWeight > 0 ? totalWeight : throw new ArgumentException("Вага > 0");
        }

        public int CompareTo(Passenger other)
        {
            if (other == null) return 1;
            return this.ItemsCount.CompareTo(other.ItemsCount);
        }

        public override string ToString()
        {
            return $"{FullName} | Речей: {ItemsCount} | Вага: {TotalWeight:F1} кг";
        }
    }
}
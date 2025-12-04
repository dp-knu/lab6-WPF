using System;
using System.IO;
using System.Linq;
using Xunit;
using lab6;

namespace lab6.Tests
{
    public class PassengerTests
    {
        [Fact]
        public void Passenger_ValidData_CreatesSuccessfully()
        {
            var p = new Passenger("Іванов Іван Іванович", 5, 23.5);
            Assert.Equal("Іванов Іван Іванович", p.FullName);
            Assert.Equal(5, p.ItemsCount);
            Assert.Equal(23.5, p.TotalWeight);
        }

        [Theory]
        [InlineData("")]
        [InlineData("Іванов")]
        [InlineData("Іванов Іван")]
        [InlineData("іванов іван іванович")]
        public void Passenger_InvalidFullName_ThrowsArgumentException(string name)
        {
            Assert.Throws<ArgumentException>(() =>
                new Passenger(name, 3, 20));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void Passenger_InvalidItemsCount_ThrowsArgumentException(int count)
        {
            Assert.Throws<ArgumentException>(() =>
                new Passenger("Петров Петро Петрович", count, 20));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10.5)]
        public void Passenger_InvalidTotalWeight_ThrowsArgumentException(double weight)
        {
            Assert.Throws<ArgumentException>(() =>
                new Passenger("Сидоров Сидір Сидорович", 3, weight));
        }

        [Fact]
        public void Passenger_CompareTo_SortsByItemsCount_Correctly()
        {
            var p1 = new Passenger("А", 3, 20);
            var p2 = new Passenger("Б", 7, 30);
            var p3 = new Passenger("В", 5, 25);

            var list = new[] { p1, p2, p3 };
            Array.Sort(list);

            Assert.Equal(3, list[0].ItemsCount); // А
            Assert.Equal(5, list[1].ItemsCount); // В
            Assert.Equal(7, list[2].ItemsCount); // Б
        }
    }

    public class LuggageCatalogTests
    {
        private readonly string _testFilePath =
            Path.Combine(Path.GetTempPath(), "luggage_test.txt");

        public LuggageCatalogTests()
        {
            if (File.Exists(_testFilePath))
                File.Delete(_testFilePath);
        }

        [Fact]
        public void AddAndRemove_Passenger_WorksCorrectly()
        {
            var catalog = new LuggageCatalog();
            var p = new Passenger("Коваленко Анна Олегівна", 4, 22.0);

            catalog.Add(p);
            Assert.Single(catalog.Passengers);
            Assert.Contains(p, catalog.Passengers);

            catalog.Remove(p);
            Assert.Empty(catalog.Passengers);
        }

        [Fact]
        public void GetOverweightPassengers_FiltersAndSortsByItemsCount()
        {
            var catalog = new LuggageCatalog();
            catalog.Add(new Passenger("А", 2, 15));
            catalog.Add(new Passenger("Б", 6, 28));
            catalog.Add(new Passenger("В", 4, 25));
            catalog.Add(new Passenger("Г", 8, 18)); // не перевищує

            var result = catalog.GetOverweightPassengers(20);

            Assert.Equal(2, result.Count);
            Assert.Equal(4, result[0].ItemsCount); // В
            Assert.Equal(6, result[1].ItemsCount); // Б
        }

        [Fact]
        public void SaveAndLoad_PersistsDataCorrectly()
        {
            var catalog1 = new LuggageCatalog();
            catalog1.Add(new Passenger("Тестов Тест Тестович", 10, 35.5));
            catalog1.Add(new Passenger("Другий Другий Другийович", 3, 18.0));

            var field = typeof(LuggageCatalog).GetProperty("FilePath",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var method = typeof(LuggageCatalog).GetMethod("Save",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var loadMethod = typeof(LuggageCatalog).GetMethod("Load",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            method.Invoke(catalog1, null);

            var catalog2 = new LuggageCatalog();
            loadMethod.Invoke(catalog2, null);

            Assert.Equal(2, catalog2.Passengers.Count);
            Assert.Contains(catalog2.Passengers, p => p.FullName.Contains("Тестов"));
            Assert.Contains(catalog2.Passengers, p => p.TotalWeight == 35.5);
        }
    }
}
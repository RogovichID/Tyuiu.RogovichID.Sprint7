using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RogovichID.Sprint7.Project.V3.Lib;

namespace Tyuiu.RogovichID.Sprint7.Project.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private DataService service_RID = null!;

        [TestInitialize]
        public void Initialize_RID()
        {
            service_RID = new DataService();
        }

        [TestMethod]
        public void AddRecord_AssignsIdAndAddsRecord()
        {
            List<RecordData> records = new();
            RecordData record = new() { Category = "Предмет", Name = "Физика", Hours = 36 };

            service_RID.AddRecord(records, record);

            Assert.AreEqual(1, records.Count);
            Assert.AreEqual(1, records[0].Id);
        }

        [TestMethod]
        public void UpdateRecord_ChangesExistingRecord()
        {
            List<RecordData> records = new()
            {
                new RecordData { Id = 1, Category = "Предмет", Name = "Физика" }
            };
            RecordData updated = new() { Id = 1, Category = "Предмет", Name = "Высшая математика" };

            bool result = service_RID.UpdateRecord(records, updated);

            Assert.IsTrue(result);
            Assert.AreEqual("Высшая математика", records[0].Name);
        }

        [TestMethod]
        public void DeleteRecord_RemovesRecordById()
        {
            List<RecordData> records = new()
            {
                new RecordData { Id = 1, Category = "Кафедра", Name = "ИТ" }
            };

            bool result = service_RID.DeleteRecord(records, 1);

            Assert.IsTrue(result);
            Assert.AreEqual(0, records.Count);
        }

        [TestMethod]
        public void Search_FindsByFullNameIgnoringCase()
        {
            List<RecordData> records = new()
            {
                new RecordData { Id = 1, Category = "Преподаватель", FullName = "Иванов Иван Иванович" },
                new RecordData { Id = 2, Category = "Преподаватель", FullName = "Петров Пётр Петрович" }
            };

            List<RecordData> result = service_RID.Search(records, "ИВАНОВ");

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(1, result[0].Id);
        }

        [TestMethod]
        public void FilterByCategory_ReturnsOnlySelectedCategory()
        {
            List<RecordData> records = new()
            {
                new RecordData { Id = 1, Category = "Предмет", Name = "Физика" },
                new RecordData { Id = 2, Category = "Кафедра", Name = "ИТ" }
            };

            List<RecordData> result = service_RID.FilterByCategory(records, "Предмет");

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Предмет", result[0].Category);
        }

        [TestMethod]
        public void GetStatistics_CalculatesCountsAndHours()
        {
            List<RecordData> records = new()
            {
                new RecordData { Id = 1, Category = "Преподаватель" },
                new RecordData { Id = 2, Category = "Предмет", Hours = 40 },
                new RecordData { Id = 3, Category = "Предмет", Hours = 60 },
                new RecordData { Id = 4, Category = "Кафедра" },
                new RecordData { Id = 5, Category = "Аудитория" }
            };

            StatisticsData result = service_RID.GetStatistics(records);

            Assert.AreEqual(5, result.TotalRecords);
            Assert.AreEqual(1, result.Teachers);
            Assert.AreEqual(2, result.Subjects);
            Assert.AreEqual(1, result.Departments);
            Assert.AreEqual(1, result.Classrooms);
            Assert.AreEqual(100, result.TotalHours);
            Assert.AreEqual(50.0, result.AverageHours);
            Assert.AreEqual(40, result.MinHours);
            Assert.AreEqual(60, result.MaxHours);
        }

        [TestMethod]
        public void SaveAndLoadCsv_PreservesRecordsAndSpecialCharacters()
        {
            string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.csv");
            try
            {
                List<RecordData> source = new()
                {
                    new RecordData
                    {
                        Id = 1,
                        Category = "Преподаватель",
                        FullName = "Иванов Иван Иванович",
                        Address = "Тюмень, ул. Ленина",
                        Position = "Доцент"
                    }
                };

                service_RID.SaveToCsv(source, path);
                List<RecordData> loaded = service_RID.LoadFromCsv(path);

                Assert.AreEqual(1, loaded.Count);
                Assert.AreEqual("Тюмень, ул. Ленина", loaded[0].Address);
                Assert.AreEqual(source[0].FullName, loaded[0].FullName);
            }
            finally
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
        }

        [TestMethod]
        public void SortByName_ReturnsAlphabeticalOrder()
        {
            List<RecordData> records = new()
            {
                new RecordData { Id = 1, Category = "Предмет", Name = "Физика" },
                new RecordData { Id = 2, Category = "Предмет", Name = "Алгебра" }
            };

            List<RecordData> result = service_RID.SortByName(records);

            Assert.AreEqual("Алгебра", result[0].Name);
            Assert.AreEqual("Физика", result[1].Name);
        }
    }
}

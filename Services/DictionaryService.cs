using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Work_time_system.Models;

namespace Work_time_system.Services
{
    /// <summary>
    /// Сервис управления справочниками системы.
    /// Ведёт список отделов организации в файле departments.json.
    /// </summary>
    public class DictionaryService
    {
        private readonly string _deptFilePath = "departments.json";

        public List<Department> LoadDepartments()
        {
            if (!File.Exists(_deptFilePath))
            {
                var defaults = new List<Department>
                {
                    new Department { Id = 1, Name = "Отдел разработки" },
                    new Department { Id = 2, Name = "Отдел продаж" }
                };
                SaveDepartments(defaults);
                return defaults;
            }
            return JsonSerializer.Deserialize<List<Department>>(File.ReadAllText(_deptFilePath));
        }

        public void SaveDepartments(List<Department> departments)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_deptFilePath, JsonSerializer.Serialize(departments, options));
        }

        /// <summary>
        /// Добавляет новый отдел в справочник.
        /// </summary>
        public void AddDepartment(string name)
        {
            var list = LoadDepartments();
            var maxId = list.Count > 0 ? list.Max(d => d.Id) : 0;
            list.Add(new Department { Id = maxId + 1, Name = name });
            SaveDepartments(list);
        }

        /// <summary>
        /// Удаляет отдел из справочника.
        /// </summary>
        public void DeleteDepartment(int id)
        {
            var list = LoadDepartments();
            list.RemoveAll(d => d.Id == id);
            SaveDepartments(list);
        }
    }
}
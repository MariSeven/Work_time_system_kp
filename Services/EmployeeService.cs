using System.Collections.Generic;
using System.Linq;
using Work_time_system.Models;

namespace Work_time_system.Services
{
    /// <summary>
    /// Сервис работы со списком сотрудников организации.
    /// Предоставляет данные о сотрудниках и их текущих статусах.
    /// </summary>
    public class EmployeeService
    {
        private readonly List<Employee> _employees = new List<Employee>
        {
            new Employee { Id = 5, FullName = "Петров Павел Павлович",
                Position = "Разработчик", DepartmentId = 1, Status = EmployeeStatus.AtWork },
            new Employee { Id = 6, FullName = "Сидорова Анна Владимировна",
                Position = "Тестировщик", DepartmentId = 1, Status = EmployeeStatus.OnBreak },
            new Employee { Id = 7, FullName = "Орлов Николай Андреевич",
                Position = "Разработчик", DepartmentId = 2, Status = EmployeeStatus.AtWork },
            new Employee { Id = 8, FullName = "Козлова Елена Дмитриевна",
                Position = "Дизайнер", DepartmentId = 1, Status = EmployeeStatus.OnVacation },
            new Employee { Id = 9, FullName = "Новиков Сергей Александрович",
                Position = "Аналитик", DepartmentId = 1, Status = EmployeeStatus.OnSickLeave }
        };

        /// <summary>
        /// Возвращает список сотрудников указанного отдела.
        /// </summary>
        public List<Employee> GetEmployeesByDepartment(int departmentId)
        {
            return _employees.Where(e => e.DepartmentId == departmentId).ToList();
        }

        /// <summary>
        /// Возвращает список всех сотрудников организации.
        /// </summary>
        public List<Employee> GetAllEmployees()
        {
            return _employees;
        }
    }
}
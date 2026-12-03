using System;
using System.Collections.Generic;
using System.Linq;
using ClosedXML.Excel;
using Work_time_system.Models;

namespace Work_time_system.Services
{
    /// <summary>
    /// Сервис формирования отчётных документов.
    /// Генерирует файлы Excel (xlsx) с табелями, отчётами по переработкам
    /// и графиками отпусков с использованием библиотеки ClosedXML.
    /// </summary>
    public class ReportService
    {
        /// <summary>
        /// Формирует сводный табель учёта рабочего времени (форма Т-12/Т-13).
        /// </summary>
        /// <param name="records">Записи учёта времени всех сотрудников.</param>
        /// <param name="users">Список пользователей системы.</param>
        /// <param name="filePath">Путь для сохранения файла отчёта.</param>
        public void GenerateTimesheetReport(List<TimeRecord> records, List<User> users, string filePath)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Табель учёта рабочего времени");

            worksheet.Cell(1, 1).Value = "ТАБЕЛЬ УЧЁТА РАБОЧЕГО ВРЕМЕНИ";
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 14;
            worksheet.Range(1, 1, 1, 6).Merge();

            worksheet.Cell(2, 1).Value = $"Период: {DateTime.Now:MMMM yyyy}";
            worksheet.Range(2, 1, 2, 6).Merge();

            var headers = new[] { "ФИО", "Должность", "Отработано дней", "Отработано часов", "Переработки", "Отсутствия" };
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cell(4, i + 1).Value = headers[i];
                worksheet.Cell(4, i + 1).Style.Font.Bold = true;
                worksheet.Cell(4, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
            }

            int row = 5;
            foreach (var user in users)
            {
                var userRecords = records.Where(r => r.UserId == user.Id).ToList();
                var workDays = userRecords.Count(r => r.Status == "Завершено");
                var totalHours = userRecords.Where(r => r.Status == "Завершено").Sum(r => r.HoursWorked);
                var overtime = Math.Max(0, totalHours - 160);

                worksheet.Cell(row, 1).Value = user.FullName;
                worksheet.Cell(row, 2).Value = "Сотрудник";
                worksheet.Cell(row, 3).Value = workDays;
                worksheet.Cell(row, 4).Value = totalHours;
                worksheet.Cell(row, 5).Value = overtime;
                worksheet.Cell(row, 6).Value = 0;

                row++;
            }

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(filePath);
        }

        /// <summary>
        /// Формирует отчёт по переработкам сотрудников.
        /// Включает только сотрудников, превысивших месячную норму (160 часов).
        /// </summary>
        public void GenerateOvertimeReport(List<TimeRecord> records, List<User> users, string filePath)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Отчёт по переработкам");

            worksheet.Cell(1, 1).Value = "ОТЧЁТ ПО ПЕРЕРАБОТКАМ";
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 14;
            worksheet.Range(1, 1, 1, 4).Merge();

            var headers = new[] { "ФИО", "Норма часов", "Фактически отработано", "Переработка" };
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cell(3, i + 1).Value = headers[i];
                worksheet.Cell(3, i + 1).Style.Font.Bold = true;
                worksheet.Cell(3, i + 1).Style.Fill.BackgroundColor = XLColor.LightBlue;
            }

            int row = 4;
            foreach (var user in users)
            {
                var userRecords = records.Where(r => r.UserId == user.Id && r.Status == "Завершено").ToList();
                var totalHours = userRecords.Sum(r => r.HoursWorked);
                var norm = 160;
                var overtime = Math.Max(0, totalHours - norm);

                if (overtime > 0)
                {
                    worksheet.Cell(row, 1).Value = user.FullName;
                    worksheet.Cell(row, 2).Value = norm;
                    worksheet.Cell(row, 3).Value = totalHours;
                    worksheet.Cell(row, 4).Value = overtime;
                    worksheet.Cell(row, 4).Style.Font.FontColor = XLColor.Red;
                    row++;
                }
            }

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(filePath);
        }

        /// <summary>
        /// Формирует график отпусков по одобренным и_pending заявкам.
        /// </summary>
        public void GenerateVacationSchedule(List<Request> requests, List<User> users, string filePath)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("График отпусков");

            worksheet.Cell(1, 1).Value = "ГРАФИК ОТПУСКОВ";
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 14;
            worksheet.Range(1, 1, 1, 5).Merge();

            var headers = new[] { "ФИО", "Тип отсутствия", "С", "По", "Статус" };
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cell(3, i + 1).Value = headers[i];
                worksheet.Cell(3, i + 1).Style.Font.Bold = true;
                worksheet.Cell(3, i + 1).Style.Fill.BackgroundColor = XLColor.LightGreen;
            }

            int row = 4;
            var vacationRequests = requests
                .Where(r => r.Type == RequestType.Vacation)
                .OrderBy(r => r.StartDate)
                .ToList();

            foreach (var req in vacationRequests)
            {
                worksheet.Cell(row, 1).Value = req.EmployeeName;
                worksheet.Cell(row, 2).Value = "Отпуск";
                worksheet.Cell(row, 3).Value = req.StartDate.ToString("dd.MM.yyyy");
                worksheet.Cell(row, 4).Value = req.EndDate.ToString("dd.MM.yyyy");
                worksheet.Cell(row, 5).Value = req.StatusText;
                row++;
            }

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(filePath);
        }
    }
}
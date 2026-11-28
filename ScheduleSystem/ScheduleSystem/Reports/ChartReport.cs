using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ScheduleSystem.Repositories;
using ScheduleSystem.Reports.Builders;

namespace ScheduleSystem.Reports
{
    internal class ChartReport
    {
        private readonly ILessonRepository _lessonRepository;
        private readonly ILogger<ChartReport> _logger;

        public ChartReport(
            ILessonRepository lessonRepository,
            ILogger<ChartReport> logger)
        {
            _lessonRepository = lessonRepository ?? throw new ArgumentNullException(nameof(lessonRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public bool CreatePdf(string filePath, DateTime reportDate)
        {
            try
            {
                _logger.LogInformation("Формирование PDF-отчёта за дату: {Date}", reportDate.ToShortDateString());

                var lessons = _lessonRepository.ReadLessons()
                    .Where(l => l.LessonDate.Date == reportDate.Date)
                    .ToList();

                if (lessons.Count == 0)
                {
                    _logger.LogWarning("Занятий за дату {Date} не найдено", reportDate.ToShortDateString());
                    return false;
                }

                var groupedByType = lessons
                    .GroupBy(l => l.LessonType)
                    .Select(g => new
                    {
                        Type = g.Key.ToString(),
                        Count = g.Count()
                    })
                    .ToList();

                var categories = groupedByType.Select(x => x.Type).ToList();
                var values = groupedByType.Select(x => x.Count).ToList();

                var builder = new PdfBuilder(filePath)
                    .AddHeader($"Распределение занятий по типам")
                    .AddParagraph($"Дата: {reportDate.ToShortDateString()}")
                    .AddParagraph($"Всего занятий: {lessons.Count}")
                    .AddPieChart("Типы занятий", categories, values)
                    .AddLegendTable(categories, values);

                builder.Build();

                _logger.LogInformation("PDF-отчёт успешно сформирован: {FilePath}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании PDF-отчёта");
                return false;
            }
        }
    }
}
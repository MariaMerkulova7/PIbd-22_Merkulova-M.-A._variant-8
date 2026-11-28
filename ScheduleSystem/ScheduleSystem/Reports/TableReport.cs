using Microsoft.Extensions.Logging;
using ScheduleSystem.Entities;
using ScheduleSystem.Reports.Builders;
using ScheduleSystem.Repositories;
using ScheduleSystem.Repositories.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScheduleSystem.Reports
{
    internal class TableReport
    {
        private readonly IDisciplineRepository _disciplineRepository;
        private readonly ICurriculumRepository _curriculumRepository;
        private readonly ILessonRepository _lessonRepository;
        private readonly ITeacherRepository _teacherRepository;
        private readonly ILogger<TableReport> _logger;

        public TableReport(
            IDisciplineRepository disciplineRepository,
            ICurriculumRepository curriculumRepository,
            ILessonRepository lessonRepository,
            ITeacherRepository teacherRepository,
            ILogger<TableReport> logger)
        {
            _disciplineRepository = disciplineRepository ?? throw new ArgumentNullException(nameof(disciplineRepository));
            _curriculumRepository = curriculumRepository ?? throw new ArgumentNullException(nameof(curriculumRepository));
            _lessonRepository = lessonRepository ?? throw new ArgumentNullException(nameof(lessonRepository));
            _teacherRepository = teacherRepository ?? throw new ArgumentNullException(nameof(teacherRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public bool CreateExcel(string filePath, int disciplineId, DateTime startDate, DateTime endDate)
        {
            try
            {
                var discipline = _disciplineRepository.ReadDisciplineById(disciplineId);
                _logger.LogInformation("Формирование отчёта по дисциплине: {DisciplineName}, период: {StartDate} - {EndDate}",
                    discipline.Name, startDate.ToShortDateString(), endDate.ToShortDateString());

                // Получаем учебные планы по дисциплине
                var curriculums = _curriculumRepository.ReadCurriculums()
                    .Where(c => c.DisciplineId == disciplineId)
                    .ToList();

                // Получаем занятия по дисциплине за период
                var lessons = _lessonRepository.ReadLessons()
                    .Where(l => l.DisciplineId == disciplineId &&
                               l.LessonDate >= startDate &&
                               l.LessonDate <= endDate)
                    .ToList();

                // Формируем данные для таблицы
                var data = new List<string[]>
                {
                    new[] { "Преподаватель", "Дата", "План (часы)", "Факт (кол-во занятий)" }
                };

                int totalPlanHours = 0;
                int totalFactLessons = 0;

                // Добавляем данные из Curriculum (плановые часы)
                foreach (var curriculum in curriculums)
                {
                    var teacher = _teacherRepository.ReadTeacherById(curriculum.TeacherId);
                    var teacherName = $"{teacher.LastName} {teacher.FirstName}";
                    var planHours = curriculum.LectureHours + curriculum.LaboratoryHours;
                    totalPlanHours += planHours;

                    data.Add(new[]
                    {
                        teacherName,
                        "План",
                        planHours.ToString(),
                        "-"
                    });
                }

                // Добавляем данные из Lesson (фактические занятия)
                var lessonsByDate = lessons
                    .GroupBy(l => l.LessonDate)
                    .Select(g => new { Date = g.Key, Count = g.Count() })
                    .ToList();

                foreach (var lessonGroup in lessonsByDate)
                {
                    totalFactLessons += lessonGroup.Count;
                    data.Add(new[]
                    {
                        "-",
                        lessonGroup.Date.ToShortDateString(),
                        "-",
                        lessonGroup.Count.ToString()
                    });
                }

                // Строка "Итого"
                data.Add(new[] { "Итого", "", totalPlanHours.ToString(), totalFactLessons.ToString() });

                var builder = new ExcelBuilder(filePath)
                    .AddHeader($"Нагрузка по дисциплине: {discipline.Name}")
                    .AddParagraph($"Период: {startDate.ToShortDateString()} - {endDate.ToShortDateString()}")
                    .AddTable([2400, 1200, 1200, 1200], data);

                builder.Build();
                _logger.LogInformation("Excel-отчёт успешно сформирован: {FilePath}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании Excel-отчёта");
                return false;
            }
        }
    }
}
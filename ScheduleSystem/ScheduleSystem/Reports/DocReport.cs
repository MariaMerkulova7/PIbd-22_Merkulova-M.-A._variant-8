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
    internal class DocReport
    {
        private readonly IAudienceRepository _audienceRepository;
        private readonly IStudentGroupRepository _studentGroupRepository;
        private readonly ITeacherRepository _teacherRepository;
        private readonly IDisciplineRepository _disciplineRepository;
        private readonly ILogger<DocReport> _logger;

        public DocReport(
            IAudienceRepository audienceRepository,
            IStudentGroupRepository studentGroupRepository,
            ITeacherRepository teacherRepository,
            IDisciplineRepository disciplineRepository,
            ILogger<DocReport> logger)
        {
            _audienceRepository = audienceRepository ?? throw new ArgumentNullException(nameof(audienceRepository));
            _studentGroupRepository = studentGroupRepository ?? throw new ArgumentNullException(nameof(studentGroupRepository));
            _teacherRepository = teacherRepository ?? throw new ArgumentNullException(nameof(teacherRepository));
            _disciplineRepository = disciplineRepository ?? throw new ArgumentNullException(nameof(disciplineRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public bool CreateDoc(string filePath, bool includeAudiences, bool includeGroups, bool includeTeachers, bool includeDisciplines)
        {
            try
            {
                var builder = new WordBuilder(filePath)
                    .AddHeader("Справочники системы расписания");

                if (includeAudiences)
                {
                    builder.AddParagraph("Аудитории")
                           .AddTable([2400, 1200, 2400], GetAudiences());
                }

                if (includeGroups)
                {
                    builder.AddParagraph("Группы студентов")
                           .AddTable([2400, 1200, 1200], GetGroups());
                }

                if (includeTeachers)
                {
                    builder.AddParagraph("Преподаватели")
                           .AddTable([2400, 2400, 2400, 2400], GetTeachers());
                }

                if (includeDisciplines)
                {
                    builder.AddParagraph("Дисциплины")
                           .AddTable([2400, 3600], GetDisciplines());
                }

                builder.Build();
                _logger.LogInformation("Отчёт по справочникам успешно сформирован: {FilePath}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании отчёта по справочникам");
                return false;
            }
        }

        private List<string[]> GetAudiences()
        {
            return
            [
                new[] { "Номер", "Вместимость", "Тип" },
        .._audienceRepository.ReadAudiences()
            .Select(x => new[] { x.Number, x.Capacity.ToString(), x.AudienceType.ToString() })
            ];
        }

        private List<string[]> GetGroups()
        {
            return
            [
                new[] { "Название", "Курс", "Кол-во студентов" },
        .._studentGroupRepository.ReadStudentGroups()
            .Select(x => new[] { x.GroupName, x.Course.ToString(), x.StudentCount.ToString() })
            ];
        }

        private List<string[]> GetTeachers()
        {
            return
            [
                new[] { "Имя", "Фамилия", "Отчество", "Кафедра" },
        .._teacherRepository.ReadTeachers()
            .Select(x => new[] { x.FirstName, x.LastName, x.MiddleName ?? string.Empty, x.Department ?? string.Empty })
            ];
        }

        private List<string[]> GetDisciplines()
        {
            return
            [
                new[] { "Название", "Описание" },
        .._disciplineRepository.ReadDisciplines()
            .Select(x => new[] { x.Name, x.Description ?? string.Empty })
            ];
        }
    }
}
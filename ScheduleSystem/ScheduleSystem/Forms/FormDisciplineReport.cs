using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Unity;

namespace ScheduleSystem.Forms
{
    public partial class FormDisciplineReport : Form
    {
        private readonly IUnityContainer _container;

        public FormDisciplineReport(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));

            // Заполняем ComboBox дисциплинами
            var disciplineRepository = _container.Resolve<Repositories.IDisciplineRepository>();
            comboBoxDiscipline.DataSource = disciplineRepository.ReadDisciplines();
            comboBoxDiscipline.DisplayMember = "Name";
            comboBoxDiscipline.ValueMember = "Id";
        }

        private void ButtonBuild_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxDiscipline.SelectedIndex < 0)
                {
                    throw new Exception("Не выбрана дисциплина");
                }

                var sfd = new SaveFileDialog()
                {
                    Filter = "Excel Files|*.xlsx"
                };

                if (sfd.ShowDialog() != DialogResult.OK)
                {
                    throw new Exception("Не выбран файл для отчёта");
                }

                var disciplineId = (int)comboBoxDiscipline.SelectedValue!;
                var startDate = dateTimePickerStart.Value.Date;
                var endDate = dateTimePickerEnd.Value.Date;

                if (_container.Resolve<Reports.TableReport>().CreateExcel(
                    sfd.FileName, disciplineId, startDate, endDate))
                {
                    MessageBox.Show("Отчёт сформирован", "Формирование отчёта",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Возникли ошибки при формировании отчёта. Подробности в логах",
                        "Формирование отчёта", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при создании отчёта",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
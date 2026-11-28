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
    public partial class FormLessonChartReport : Form
    {
        private readonly IUnityContainer _container;

        public FormLessonChartReport(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void ButtonBuild_Click(object sender, EventArgs e)
        {
            try
            {
                var sfd = new SaveFileDialog()
                {
                    Filter = "PDF Files|*.pdf"
                };

                if (sfd.ShowDialog() != DialogResult.OK)
                {
                    throw new Exception("Не выбран файл для отчёта");
                }

                var reportDate = dateTimePickerDate.Value.Date;

                if (_container.Resolve<Reports.ChartReport>().CreatePdf(sfd.FileName, reportDate))
                {
                    MessageBox.Show("Отчёт сформирован", "Формирование отчёта",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Занятий за выбранную дату не найдено", "Формирование отчёта",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
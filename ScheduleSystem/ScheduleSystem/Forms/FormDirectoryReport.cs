using ScheduleSystem.Reports;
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
    public partial class FormDirectoryReport : Form
    {
        private readonly IUnityContainer _container;

        public FormDirectoryReport(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void ButtonBuild_Click(object sender, EventArgs e)
        {
            try
            {
                if (!checkBoxAudiences.Checked && !checkBoxGroups.Checked &&
                    !checkBoxTeachers.Checked && !checkBoxDisciplines.Checked)
                {
                    throw new Exception("Не выбран ни один справочник для выгрузки");
                }

                var sfd = new SaveFileDialog()
                {
                    Filter = "Docx Files|*.docx"
                };

                if (sfd.ShowDialog() != DialogResult.OK)
                {
                    throw new Exception("Не выбран файл для отчёта");
                }

                if (_container.Resolve<DocReport>().CreateDoc(
                    sfd.FileName,
                    checkBoxAudiences.Checked,
                    checkBoxGroups.Checked,
                    checkBoxTeachers.Checked,
                    checkBoxDisciplines.Checked))
                {
                    MessageBox.Show("Документ сформирован", "Формирование документа",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Возникли ошибки при формировании документа. Подробности в логах",
                        "Формирование документа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
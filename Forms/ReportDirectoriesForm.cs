using System;
using System.Drawing;
using System.Windows.Forms;
using PolyclinicLab.Reports;
using PolyclinicLab.Reports.Interfaces;

namespace PolyclinicLab.Forms
{
    public class ReportDirectoriesForm : Form
    {
        private readonly IDirectoriesWordReport _report;
        private CheckBox chkDoctors;
        private CheckBox chkPatients;
        private CheckBox chkDiseases;

        public ReportDirectoriesForm(IDirectoriesWordReport report)
        {
            _report = report;

            this.Text = "Отчет: справочники в Word";
            this.Size = new Size(400, 250);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            this.Controls.Add(new Label { Text = "Справочники для выгрузки:", Location = new Point(20, 20), AutoSize = true });

            chkDoctors = new CheckBox { Text = "Врачи", Location = new Point(40, 50), AutoSize = true, Checked = true };
            chkPatients = new CheckBox { Text = "Пациенты", Location = new Point(40, 80), AutoSize = true, Checked = true };
            chkDiseases = new CheckBox { Text = "Болезни", Location = new Point(40, 110), AutoSize = true, Checked = true };
            this.Controls.Add(chkDoctors);
            this.Controls.Add(chkPatients);
            this.Controls.Add(chkDiseases);

            var btnGenerate = new Button { Text = "Сформировать", Location = new Point(120, 160), Width = 120 };
            btnGenerate.Click += BtnGenerate_Click;
            this.Controls.Add(btnGenerate);

            var btnClose = new Button { Text = "Закрыть", Location = new Point(250, 160), Width = 100, DialogResult = DialogResult.Cancel };
            this.Controls.Add(btnClose);
            this.CancelButton = btnClose;
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            var selection = new DirectorySelection
            {
                Doctors = chkDoctors.Checked,
                Patients = chkPatients.Checked,
                Diseases = chkDiseases.Checked
            };

            if (!selection.Doctors && !selection.Patients && !selection.Diseases)
            {
                MessageBox.Show("Выберите хотя бы один справочник.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Документ Word (*.docx)|*.docx",
                FileName = "Справочники.docx"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _report.Generate(selection, dialog.FileName);
                MessageBox.Show("Отчет сохранен:\n" + dialog.FileName, "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сформировать отчет: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

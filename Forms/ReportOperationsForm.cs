using System;
using System.Drawing;
using System.Windows.Forms;
using PolyclinicLab.Reports.Interfaces;

namespace PolyclinicLab.Forms
{
    public class ReportOperationsForm : Form
    {
        private readonly IOperationsExcelReport _report;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;

        public ReportOperationsForm(IOperationsExcelReport report)
        {
            _report = report;

            this.Text = "Отчет: операции в Excel";
            this.Size = new Size(420, 230);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            this.Controls.Add(new Label { Text = "Дата с:", Location = new Point(20, 30), AutoSize = true });
            dtpFrom = new DateTimePicker { Location = new Point(120, 27), Width = 250, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-30) };
            this.Controls.Add(dtpFrom);

            this.Controls.Add(new Label { Text = "Дата по:", Location = new Point(20, 70), AutoSize = true });
            dtpTo = new DateTimePicker { Location = new Point(120, 67), Width = 250, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            this.Controls.Add(dtpTo);

            var btnGenerate = new Button { Text = "Сформировать", Location = new Point(120, 120), Width = 120 };
            btnGenerate.Click += BtnGenerate_Click;
            this.Controls.Add(btnGenerate);

            var btnClose = new Button { Text = "Закрыть", Location = new Point(250, 120), Width = 100, DialogResult = DialogResult.Cancel };
            this.Controls.Add(btnClose);
            this.CancelButton = btnClose;
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("Дата начала не может быть позже даты окончания.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Книга Excel (*.xlsx)|*.xlsx",
                FileName = "Операции.xlsx"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _report.Generate(dtpFrom.Value.Date, dtpTo.Value.Date, dialog.FileName);
                MessageBox.Show("Отчет сохранен:\n" + dialog.FileName, "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сформировать отчет: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

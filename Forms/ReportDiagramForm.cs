using System;
using System.Drawing;
using System.Windows.Forms;
using PolyclinicLab.Reports.Interfaces;

namespace PolyclinicLab.Forms
{
    public class ReportDiagramForm : Form
    {
        private readonly IDiagramPdfReport _report;
        private DateTimePicker dtpDate;

        public ReportDiagramForm(IDiagramPdfReport report)
        {
            _report = report;

            this.Text = "Отчет: диаграмма приёмов в PDF";
            this.Size = new Size(420, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            this.Controls.Add(new Label { Text = "Дата приёма:", Location = new Point(20, 30), AutoSize = true });
            dtpDate = new DateTimePicker { Location = new Point(120, 27), Width = 250, Format = DateTimePickerFormat.Short, MaxDate = DateTime.Today, Value = DateTime.Today };
            this.Controls.Add(dtpDate);

            var btnGenerate = new Button { Text = "Сформировать", Location = new Point(120, 100), Width = 120 };
            btnGenerate.Click += BtnGenerate_Click;
            this.Controls.Add(btnGenerate);

            var btnClose = new Button { Text = "Закрыть", Location = new Point(250, 100), Width = 100, DialogResult = DialogResult.Cancel };
            this.Controls.Add(btnClose);
            this.CancelButton = btnClose;
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Документ PDF (*.pdf)|*.pdf",
                FileName = "Диаграмма.pdf"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _report.Generate(dtpDate.Value.Date, dialog.FileName);
                MessageBox.Show("Отчет сохранен:\n" + dialog.FileName, "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сформировать отчет: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

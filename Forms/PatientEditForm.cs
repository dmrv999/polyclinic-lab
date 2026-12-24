using System.Windows.Forms;

namespace PolyclinicLab.Forms
{
    public class PatientEditForm : Form
    {
        public PatientEditForm()
        {
            this.Text = "Пациент"; this.Size = new System.Drawing.Size(400, 250); this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            this.Controls.Add(new Label { Text = "ФИО:", Location = new System.Drawing.Point(20, 30), AutoSize = true });
            this.Controls.Add(new TextBox { Location = new System.Drawing.Point(120, 27), Width = 200 });
            this.Controls.Add(new Label { Text = "Контакты:", Location = new System.Drawing.Point(20, 70), AutoSize = true });
            this.Controls.Add(new TextBox { Location = new System.Drawing.Point(120, 67), Width = 200 });

            var btnSave = new Button { Text = "Сохранить", Location = new System.Drawing.Point(120, 150), Width = 100 };
            btnSave.Click += (s, e) => { MessageBox.Show("Успешно сохранено!"); this.Close(); };
            this.Controls.Add(btnSave);
        }
    }
}
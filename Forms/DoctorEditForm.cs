using System;
using System.Drawing;
using System.Windows.Forms;
using PolyclinicLab.Models;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Forms
{
    public class DoctorEditForm : Form
    {
        private readonly IDoctorRepository _repo;
        private readonly Doctor _existing;
        private TextBox txtName;
        private NumericUpDown numRate;

        public DoctorEditForm(IDoctorRepository repo, Doctor existing = null)
        {
            _repo = repo;
            _existing = existing;

            this.Text = existing == null ? "Новый врач" : "Изменение врача";
            this.Size = new Size(400, 230);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            this.Controls.Add(new Label { Text = "ФИО:", Location = new Point(20, 30), AutoSize = true });
            txtName = new TextBox { Location = new Point(190, 27), Width = 180 };
            this.Controls.Add(txtName);

            this.Controls.Add(new Label { Text = "Процент выздоровлений, %:", Location = new Point(20, 70), AutoSize = true });
            numRate = new NumericUpDown { Location = new Point(190, 67), Width = 180, Minimum = 0, Maximum = 100, DecimalPlaces = 0 };
            this.Controls.Add(numRate);

            if (existing != null)
            {
                txtName.Text = existing.FullName;
                numRate.Value = (decimal)(existing.RecoveryRate * 100);
            }

            var btnSave = new Button { Text = "Сохранить", Location = new Point(120, 130), Width = 100 };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Отмена", Location = new Point(230, 130), Width = 100, DialogResult = DialogResult.Cancel };
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int id = _existing == null ? 0 : _existing.Id;
                var doctor = Doctor.CreateEntity(id, txtName.Text.Trim(), (double)numRate.Value / 100.0);

                if (_existing == null) _repo.Create(doctor);
                else _repo.Update(doctor);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

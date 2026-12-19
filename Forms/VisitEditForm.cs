using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PolyclinicLab.Models;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Forms
{
    public class VisitEditForm : Form
    {
        private readonly IVisitRepository _visitRepo;
        private ComboBox cmbPatient;
        private ComboBox cmbDoctor;
        private DateTimePicker dtpDate;

        public VisitEditForm(IVisitRepository visitRepo, IPatientRepository patRepo, IDoctorRepository docRepo)
        {
            _visitRepo = visitRepo;

            this.Text = "Новый приём";
            this.Size = new Size(440, 260);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            this.Controls.Add(new Label { Text = "Пациент:", Location = new Point(20, 30), AutoSize = true });
            cmbPatient = new ComboBox { Location = new Point(120, 27), Width = 270, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPatient.DataSource = patRepo.ReadAll().ToList();
            cmbPatient.DisplayMember = "FullName";
            cmbPatient.ValueMember = "Id";
            this.Controls.Add(cmbPatient);

            this.Controls.Add(new Label { Text = "Врач:", Location = new Point(20, 70), AutoSize = true });
            cmbDoctor = new ComboBox { Location = new Point(120, 67), Width = 270, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDoctor.DataSource = docRepo.ReadAll().ToList();
            cmbDoctor.DisplayMember = "FullName";
            cmbDoctor.ValueMember = "Id";
            this.Controls.Add(cmbDoctor);

            this.Controls.Add(new Label { Text = "Дата приёма:", Location = new Point(20, 110), AutoSize = true });
            dtpDate = new DateTimePicker { Location = new Point(120, 107), Width = 270, Format = DateTimePickerFormat.Short, MaxDate = DateTime.Today, Value = DateTime.Today };
            this.Controls.Add(dtpDate);

            var btnSave = new Button { Text = "Сохранить", Location = new Point(120, 170), Width = 100 };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Отмена", Location = new Point(230, 170), Width = 100, DialogResult = DialogResult.Cancel };
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            var patient = cmbPatient.SelectedItem as Patient;
            var doctor = cmbDoctor.SelectedItem as Doctor;
            if (patient == null || doctor == null)
            {
                MessageBox.Show("Выберите пациента и врача!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                _visitRepo.Create(Visit.CreateOperation(0, patient.Id, doctor.Id, dtpDate.Value.Date));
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

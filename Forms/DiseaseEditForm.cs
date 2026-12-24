using System;
using System.Drawing;
using System.Windows.Forms;
using PolyclinicLab.Models;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Forms
{
    public class DiseaseEditForm : Form
    {
        private readonly IDiseaseRepository _repo;
        private readonly Disease _existing;
        private TextBox txtName;

        public DiseaseEditForm(IDiseaseRepository repo, Disease existing = null)
        {
            _repo = repo;
            _existing = existing;

            this.Text = existing == null ? "Новая болезнь" : "Изменение болезни";
            this.Size = new Size(400, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            this.Controls.Add(new Label { Text = "Название:", Location = new Point(20, 30), AutoSize = true });
            txtName = new TextBox { Location = new Point(120, 27), Width = 250 };
            this.Controls.Add(txtName);

            if (existing != null) txtName.Text = existing.Name;

            var btnSave = new Button { Text = "Сохранить", Location = new Point(120, 100), Width = 100 };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Отмена", Location = new Point(230, 100), Width = 100, DialogResult = DialogResult.Cancel };
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int id = _existing == null ? 0 : _existing.Id;
                var disease = Disease.CreateEntity(id, txtName.Text.Trim());

                if (_existing == null) _repo.Create(disease);
                else _repo.Update(disease);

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

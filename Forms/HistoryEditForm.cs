using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PolyclinicLab.Enums;
using PolyclinicLab.Models;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Forms
{
    public class HistoryEditForm : Form
    {
        private class DiseaseChoice
        {
            public Disease Disease { get; set; }
            public HealthStatus Status { get; set; }
        }

        private readonly IPatientRepository _patRepo;
        private readonly IDiseaseRepository _disRepo;
        private readonly IPatientDiseaseRepository _linkRepo;

        private readonly List<DiseaseChoice> _selected = new List<DiseaseChoice>();

        private ComboBox cmbPatient;
        private Label lblSymptoms;
        private TextBox txtDiseaseName;
        private ComboBox cmbStatus;
        private DataGridView grid;

        public HistoryEditForm(IPatientRepository patRepo, IDiseaseRepository disRepo, IPatientDiseaseRepository linkRepo)
        {
            _patRepo = patRepo;
            _disRepo = disRepo;
            _linkRepo = linkRepo;

            this.Text = "Добавление болезней пациенту";
            this.Size = new Size(560, 460);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            this.Controls.Add(new Label { Text = "Пациент:", Location = new Point(20, 30), AutoSize = true });
            cmbPatient = new ComboBox { Location = new Point(120, 27), Width = 380, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPatient.DataSource = _patRepo.ReadAll().ToList();
            cmbPatient.DisplayMember = "FullName";
            cmbPatient.ValueMember = "Id";
            cmbPatient.SelectedIndexChanged += (s, e) => UpdateSymptomsLabel();
            this.Controls.Add(cmbPatient);

            lblSymptoms = new Label { Location = new Point(120, 55), Size = new Size(380, 18), ForeColor = Color.DimGray };
            this.Controls.Add(lblSymptoms);
            UpdateSymptomsLabel();

            this.Controls.Add(new Label { Text = "Болезнь:", Location = new Point(20, 88), AutoSize = true });
            txtDiseaseName = new TextBox { Location = new Point(120, 85), Width = 200 };
            this.Controls.Add(txtDiseaseName);

            cmbStatus = new ComboBox { Location = new Point(330, 85), Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.DataSource = Enum.GetValues(typeof(HealthStatus)).Cast<HealthStatus>().ToList();
            cmbStatus.Format += (s, e) => { if (e.ListItem is HealthStatus status) e.Value = status.ToRussian(); };
            this.Controls.Add(cmbStatus);

            var btnAddDisease = new Button { Text = "Добавить", Location = new Point(120, 118), Width = 100 };
            btnAddDisease.Click += BtnAddDisease_Click;
            this.Controls.Add(btnAddDisease);

            var btnRemoveDisease = new Button { Text = "Удалить", Location = new Point(230, 118), Width = 100 };
            btnRemoveDisease.Click += BtnRemoveDisease_Click;
            this.Controls.Add(btnRemoveDisease);

            grid = new DataGridView
            {
                Location = new Point(120, 155),
                Size = new Size(380, 160),
                AllowUserToAddRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                AutoGenerateColumns = false,
                ColumnHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "DiseaseColumn", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            this.Controls.Add(grid);

            var btnSave = new Button { Text = "Сохранить", Location = new Point(230, 370), Width = 100 };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Отмена", Location = new Point(340, 370), Width = 100, DialogResult = DialogResult.Cancel };
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private void UpdateSymptomsLabel()
        {
            var patient = cmbPatient.SelectedItem as Patient;
            lblSymptoms.Text = patient == null ? "" : "Симптомы: " + patient.Symptoms.ToRussian();
        }

        private void BtnAddDisease_Click(object sender, EventArgs e)
        {
            string name = txtDiseaseName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название болезни!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_selected.Any(c => c.Disease.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Эта болезнь уже добавлена в список!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiseaseName.Clear();
                return;
            }

            var disease = _disRepo.ReadAll().FirstOrDefault(d => d.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (disease == null)
            {
                disease = Disease.CreateEntity(0, name);
                _disRepo.Create(disease);
            }

            _selected.Add(new DiseaseChoice { Disease = disease, Status = (HealthStatus)cmbStatus.SelectedItem });
            txtDiseaseName.Clear();
            RefreshGrid();
        }

        private void BtnRemoveDisease_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            int index = grid.CurrentRow.Index;
            if (index >= 0 && index < _selected.Count)
            {
                _selected.RemoveAt(index);
                RefreshGrid();
            }
        }

        private void RefreshGrid()
        {
            grid.Rows.Clear();
            foreach (var choice in _selected)
            {
                grid.Rows.Add(choice.Disease.Name + " — " + choice.Status.ToRussian());
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            var patient = cmbPatient.SelectedItem as Patient;
            if (patient == null)
            {
                MessageBox.Show("Выберите пациента! Если список пуст, сначала добавьте пациента в справочнике.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!_selected.Any())
            {
                MessageBox.Show("Добавьте хотя бы одну болезнь!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var alreadyLinked = new HashSet<int>(
                    _linkRepo.ReadAll().Where(l => l.PatientId == patient.Id).Select(l => l.DiseaseId));

                var links = _selected
                    .Where(c => !alreadyLinked.Contains(c.Disease.Id))
                    .Select(c => PatientDisease.CreateOperation(0, patient.Id, c.Disease.Id, c.Status, DateTime.Today))
                    .ToList();

                if (links.Count == 0)
                {
                    MessageBox.Show("Все выбранные болезни уже записаны этому пациенту.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _linkRepo.CreateRange(links);

                MessageBox.Show("Успешно сохранено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

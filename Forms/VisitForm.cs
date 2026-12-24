using System.Linq;
using System.Windows.Forms;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Forms
{
    public class VisitForm : Form
    {
        private readonly IVisitRepository _visitRepo;
        private readonly IPatientRepository _patRepo;
        private readonly IDoctorRepository _docRepo;
        private readonly DataGridView _grid;

        public VisitForm(IVisitRepository visitRepo, IPatientRepository patRepo, IDoctorRepository docRepo)
        {
            _visitRepo = visitRepo;
            _patRepo = patRepo;
            _docRepo = docRepo;

            this.Text = "Приёмы";
            this.WindowState = FormWindowState.Maximized;

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            this.Controls.Add(_grid);

            var panel = new Panel { Dock = DockStyle.Right, Width = 140, Padding = new Padding(10) };
            this.Controls.Add(panel);

            var btnAdd = new Button { Text = "Добавить", Dock = DockStyle.Top, Height = 40 };
            btnAdd.Click += (s, e) =>
            {
                new VisitEditForm(_visitRepo, _patRepo, _docRepo).ShowDialog();
                RefreshGrid();
            };
            var btnRefresh = new Button { Text = "Обновить", Dock = DockStyle.Top, Height = 40 };
            btnRefresh.Click += (s, e) => RefreshGrid();

            panel.Controls.Add(btnRefresh);
            panel.Controls.Add(btnAdd);
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            var patients = _patRepo.ReadAll().ToList();
            var doctors = _docRepo.ReadAll().ToList();

            _grid.DataSource = _visitRepo.ReadAll().Select(v => new
            {
                Id = v.Id,
                Дата = v.VisitDate.ToString("dd.MM.yyyy"),
                Пациент = patients.FirstOrDefault(p => p.Id == v.PatientId)?.FullName ?? "?",
                Врач = doctors.FirstOrDefault(d => d.Id == v.DoctorId)?.FullName ?? "?"
            }).ToList();
        }
    }
}

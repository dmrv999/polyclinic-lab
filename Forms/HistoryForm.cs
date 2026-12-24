using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using PolyclinicLab.Enums;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Forms
{
    public class HistoryForm : Form
    {
        private readonly IPatientDiseaseRepository _linkRepo;
        private readonly IPatientRepository _patRepo;
        private readonly IDiseaseRepository _disRepo;
        private readonly DataGridView _grid;

        public HistoryForm(IPatientDiseaseRepository linkRepo, IPatientRepository patRepo, IDiseaseRepository disRepo)
        {
            _linkRepo = linkRepo;
            _patRepo = patRepo;
            _disRepo = disRepo;

            this.Text = "История болезней";
            this.WindowState = FormWindowState.Maximized;

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true
            };
            this.Controls.Add(_grid);

            var panel = new Panel { Dock = DockStyle.Right, Width = 140, Padding = new Padding(10) };
            this.Controls.Add(panel);

            var btnAdd = new Button { Text = "Добавить", Dock = DockStyle.Top, Height = 40 };
            btnAdd.Click += (s, e) =>
            {
                new HistoryEditForm(_patRepo, _disRepo, _linkRepo).ShowDialog();
                RefreshGrid();
            };
            panel.Controls.Add(btnAdd);

            var btnRefresh = new Button { Text = "Обновить", Dock = DockStyle.Top, Height = 40 };
            btnRefresh.Click += (s, e) => RefreshGrid();
            panel.Controls.Add(btnRefresh);

            this.Load += (s, e) => RefreshGrid();
        }

        private void RefreshGrid()
        {
            var links = _linkRepo.ReadAll().ToList();
            var pats = _patRepo.ReadAll().ToList();
            var dis = _disRepo.ReadAll().ToList();

            var groupedData = links
                .Where(l => pats.Any(p => p.Id == l.PatientId))
                .GroupBy(l => l.PatientId)
                .Select(g =>
                {
                    var patient = pats.First(p => p.Id == g.Key);
                    return new
                    {
                        PatientName = patient.FullName,
                        SymptomsText = patient.Symptoms.ToRussian(),
                        Diseases = g.Select(l =>
                            (dis.FirstOrDefault(d => d.Id == l.DiseaseId)?.Name ?? "?") + " (" + l.Status.ToRussian() + ")").ToList()
                    };
                }).ToList();

            int maxDiseases = groupedData.Any() ? groupedData.Max(g => g.Diseases.Count) : 0;

            var table = new DataTable();
            table.Columns.Add("Пациент");
            table.Columns.Add("Симптомы");
            for (int i = 1; i <= maxDiseases; i++)
            {
                table.Columns.Add("Болезнь " + i);
            }

            foreach (var item in groupedData)
            {
                var row = table.NewRow();
                row["Пациент"] = item.PatientName;
                row["Симптомы"] = item.SymptomsText;
                for (int i = 0; i < maxDiseases; i++)
                {
                    row["Болезнь " + (i + 1)] = i < item.Diseases.Count ? item.Diseases[i] : "";
                }
                table.Rows.Add(row);
            }

            _grid.DataSource = table;
        }
    }
}

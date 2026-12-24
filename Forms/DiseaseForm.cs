using System.Linq;
using System.Windows.Forms;
using PolyclinicLab.Models;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Forms
{
    public class DiseaseForm : Form
    {
        private readonly IDiseaseRepository _repo;
        private readonly DataGridView _grid;

        public DiseaseForm(IDiseaseRepository repo)
        {
            _repo = repo;

            this.Text = "Болезни";
            this.WindowState = FormWindowState.Maximized;

            _grid = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
            this.Controls.Add(_grid);

            var panel = new Panel { Dock = DockStyle.Right, Width = 140, Padding = new Padding(10) };
            this.Controls.Add(panel);

            var btnAdd = new Button { Text = "Добавить", Dock = DockStyle.Top, Height = 40 };
            btnAdd.Click += (s, e) =>
            {
                new DiseaseEditForm(_repo).ShowDialog();
                RefreshGrid();
            };
            var btnEdit = new Button { Text = "Изменить", Dock = DockStyle.Top, Height = 40 };
            btnEdit.Click += (s, e) =>
            {
                var disease = GetSelected();
                if (disease == null) { MessageBox.Show("Выберите болезнь в таблице."); return; }
                new DiseaseEditForm(_repo, disease).ShowDialog();
                RefreshGrid();
            };
            var btnDel = new Button { Text = "Удалить", Dock = DockStyle.Top, Height = 40 };
            btnDel.Click += (s, e) =>
            {
                var disease = GetSelected();
                if (disease == null) { MessageBox.Show("Выберите болезнь в таблице."); return; }
                if (MessageBox.Show("Удалить болезнь \"" + disease.Name + "\"?", "Подтверждение",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _repo.Delete(disease.Id);
                    RefreshGrid();
                }
            };
            var btnRefresh = new Button { Text = "Обновить", Dock = DockStyle.Top, Height = 40 };
            btnRefresh.Click += (s, e) => RefreshGrid();

            panel.Controls.Add(btnRefresh); panel.Controls.Add(btnDel); panel.Controls.Add(btnEdit); panel.Controls.Add(btnAdd);
            RefreshGrid();
        }

        private Disease GetSelected()
        {
            if (_grid.CurrentRow == null) return null;
            return _repo.ReadById((int)_grid.CurrentRow.Cells["Id"].Value);
        }

        private void RefreshGrid()
        {
            _grid.DataSource = _repo.ReadAll().Select(d => new
            {
                Id = d.Id,
                Название = d.Name
            }).ToList();
        }
    }
}

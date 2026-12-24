using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using PolyclinicLab.Models;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Forms
{
    public class DoctorForm : Form
    {
        private readonly IDoctorRepository _repo;
        private readonly DataGridView _grid;

        public DoctorForm(IDoctorRepository repo)
        {
            _repo = repo;

            this.Text = "Врачи";
            this.WindowState = FormWindowState.Maximized;

            _grid = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
            this.Controls.Add(_grid);

            var panel = new Panel { Dock = DockStyle.Right, Width = 140, Padding = new Padding(10) };
            this.Controls.Add(panel);

            var btnAdd = new Button { Text = "Добавить", Dock = DockStyle.Top, Height = 40 };
            btnAdd.Click += (s, e) =>
            {
                new DoctorEditForm(_repo).ShowDialog();
                RefreshGrid();
            };
            var btnEdit = new Button { Text = "Изменить", Dock = DockStyle.Top, Height = 40 };
            btnEdit.Click += (s, e) =>
            {
                var doctor = GetSelected();
                if (doctor == null) { MessageBox.Show("Выберите врача в таблице."); return; }
                new DoctorEditForm(_repo, doctor).ShowDialog();
                RefreshGrid();
            };
            var btnDel = new Button { Text = "Удалить", Dock = DockStyle.Top, Height = 40 };
            btnDel.Click += (s, e) => DeleteSelected();
            var btnRefresh = new Button { Text = "Обновить", Dock = DockStyle.Top, Height = 40 };
            btnRefresh.Click += (s, e) => RefreshGrid();

            panel.Controls.Add(btnRefresh); panel.Controls.Add(btnDel); panel.Controls.Add(btnEdit); panel.Controls.Add(btnAdd);
            RefreshGrid();
        }

        private Doctor GetSelected()
        {
            if (_grid.CurrentRow == null) return null;
            return _repo.ReadById((int)_grid.CurrentRow.Cells["Id"].Value);
        }

        private void DeleteSelected()
        {
            var doctor = GetSelected();
            if (doctor == null) { MessageBox.Show("Выберите врача в таблице."); return; }
            if (MessageBox.Show("Удалить врача \"" + doctor.FullName + "\"?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                _repo.Delete(doctor.Id);
                RefreshGrid();
            }
            catch (DbUpdateException)
            {
                MessageBox.Show("Нельзя удалить врача: за ним закреплены пациенты или есть приёмы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshGrid()
        {
            _grid.DataSource = _repo.ReadAll().Select(d => new
            {
                Id = d.Id,
                ФИО = d.FullName,
                Выздоровления = (d.RecoveryRate * 100).ToString("0") + "%"
            }).ToList();
        }
    }
}

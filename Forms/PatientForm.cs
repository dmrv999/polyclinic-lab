using System.Linq;
using System.Windows.Forms;
using PolyclinicLab.Repositories.Interfaces;

namespace PolyclinicLab.Forms
{
    public class PatientForm : Form
    {
        public PatientForm(IPatientRepository patRepo, IDoctorRepository docRepo)
        {
            this.Text = "Пациенты"; this.WindowState = FormWindowState.Maximized;

            var grid = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false, ReadOnly = true };
            this.Controls.Add(grid);

            var panel = new Panel { Dock = DockStyle.Right, Width = 140, Padding = new Padding(10) };
            this.Controls.Add(panel);

            var btnAdd = new Button { Text = "Добавить", Dock = DockStyle.Top, Height = 40 };
            btnAdd.Click += (s, e) => { new PatientEditForm().ShowDialog(); };
            var btnEdit = new Button { Text = "Изменить", Dock = DockStyle.Top, Height = 40 };
            btnEdit.Click += (s, e) => { new PatientEditForm().ShowDialog(); };
            var btnDel = new Button { Text = "Удалить", Dock = DockStyle.Top, Height = 40 };
            btnDel.Click += (s, e) => MessageBox.Show("Удалено");
            var btnRefresh = new Button { Text = "Обновить", Dock = DockStyle.Top, Height = 40 };
            btnRefresh.Click += (s, e) => { grid.DataSource = patRepo.ReadAll().ToList(); };

            panel.Controls.Add(btnRefresh); panel.Controls.Add(btnDel); panel.Controls.Add(btnEdit); panel.Controls.Add(btnAdd);
            grid.DataSource = patRepo.ReadAll().ToList();
        }
    }
}
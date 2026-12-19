using System;
using System.Windows.Forms;
using Unity;

namespace PolyclinicLab.Forms
{
    public class MainForm : Form
    {
        private readonly IUnityContainer _container;

        public MainForm(IUnityContainer container)
        {
            _container = container;
            this.Text = "Учет пациентов в поликлинике";
            this.WindowState = FormWindowState.Maximized;
            this.IsMdiContainer = true;

            MenuStrip menu = new MenuStrip();

            ToolStripMenuItem dirMenu = new ToolStripMenuItem("Справочники");
            dirMenu.DropDownItems.Add("Пациенты", null, (s, e) => OpenForm<PatientForm>());
            dirMenu.DropDownItems.Add("Врачи", null, (s, e) => OpenForm<DoctorForm>());
            dirMenu.DropDownItems.Add("Болезни", null, (s, e) => OpenForm<DiseaseForm>());

            ToolStripMenuItem opMenu = new ToolStripMenuItem("Операции");
            opMenu.DropDownItems.Add("История болезней", null, (s, e) => OpenForm<HistoryForm>());
            opMenu.DropDownItems.Add("Приём", null, (s, e) => OpenForm<VisitForm>());

            ToolStripMenuItem repMenu = new ToolStripMenuItem("Отчеты");
            repMenu.DropDownItems.Add("Справочники в Word", null, (s, e) => OpenDialog<ReportDirectoriesForm>());
            repMenu.DropDownItems.Add("Операции в Excel", null, (s, e) => OpenDialog<ReportOperationsForm>());
            repMenu.DropDownItems.Add("Диаграмма приёмов в PDF", null, (s, e) => OpenDialog<ReportDiagramForm>());

            menu.Items.Add(dirMenu);
            menu.Items.Add(opMenu);
            menu.Items.Add(repMenu);
            this.MainMenuStrip = menu;
            this.Controls.Add(menu);
        }

        private void OpenForm<T>() where T : Form
        {
            foreach (Form child in this.MdiChildren) child.Close();
            var form = _container.Resolve<T>();
            form.MdiParent = this;
            form.Show();
        }

        private void OpenDialog<T>() where T : Form
        {
            using var form = _container.Resolve<T>();
            form.ShowDialog(this);
        }
    }
}

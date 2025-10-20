using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TimeTrackerApp
{
    public partial class ProjectForm : Form
    {
        public Project Project { get; private set; }
        public ProjectForm()
        {
            InitializeComponent();
            this.Text = "Добавить проект";
            Project = new Project();
        }
        public ProjectForm(Project projectToEdit)
        {
            InitializeComponent();
            this.Text = "Редактировать проект";
            Project = projectToEdit;
            txtName.Text = Project.Название;
            txtDescription.Text = Project.Описание;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Имя проекта не может быть пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Project.Название = txtName.Text;
            Project.Описание = txtDescription.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

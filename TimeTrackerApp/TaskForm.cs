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
    public partial class TaskForm : Form
    {
        public TaskItem TaskItem { get; private set; }
        public TaskForm()
        {
            InitializeComponent();
            this.Text = "Добавить задачу";
            TaskItem = new TaskItem();
        }
        public TaskForm(TaskItem taskToEdit)
        {
            InitializeComponent();
            this.Text = "Редактировать задачу";
            TaskItem = taskToEdit;
            txtName.Text = TaskItem.Название;
            txtDescription.Text = TaskItem.Описание;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Имя задачи не может быть пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TaskItem.Название = txtName.Text;
            TaskItem.Описание = txtDescription.Text;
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

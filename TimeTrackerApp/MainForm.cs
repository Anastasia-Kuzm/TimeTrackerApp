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
    public partial class MainForm : Form
    {
        private Project _selectedProject;
        private TaskItem _selectedTask;
        private DateTime _timerStartTime;
        private bool _isTimerRunning = false;
        public MainForm()
        {
            InitializeComponent();
            this.FormClosed += MainForm_FormClosed_1;
        }
        private void MainForm_Load_1(object sender, EventArgs e)
        {
            lblCurrentUser.Text = $"Текущий пользователь: {DataManager.CurrentUser?.Username ?? "N/A"}";
            RefreshProjects();
            RefreshTasks();
            taskTimer.Tick += TaskTimer_Tick;
            UpdateTimerControls();
        }
        private void MainForm_FormClosed_1(object sender, FormClosedEventArgs e)
        {
            DataManager.SaveData();
        }
        private void RefreshTasks()
        {
            dgvTasks.DataSource = null;
            if (_selectedProject != null)
            {
                dgvTasks.DataSource = DataManager.Tasks
                                                    .Where(t => t.ProjectId == _selectedProject.Id)
                                                    .Select(t => new { t.Id, t.Название, t.Описание, t.Status, TotalTime = TimeSpan.FromSeconds(t.TimeEntries.Sum(te => te.Duration.TotalSeconds)).ToString(@"hh\:mm\:ss") })
                                                    .ToList();
                dgvTasks.Columns["Id"].Visible = false;
            }
            dgvTasks.ClearSelection();
            _selectedTask = null;
            UpdateTimerControls();
        }
        private void dgvProjects_SelectionChanged_1(object sender, EventArgs e)
        {
            if (dgvProjects.SelectedRows.Count > 0)
            {
                int projectId = (int)dgvProjects.SelectedRows[0].Cells["Id"].Value;
                _selectedProject = DataManager.Projects.FirstOrDefault(p => p.Id == projectId);
                lblSelectedProject.Text = $"Задачи для проекта: {_selectedProject.Название}";
            }
            else
            {
                _selectedProject = null;
                lblSelectedProject.Text = "Выберите проект";
            }
            RefreshTasks();
            UpdateTimerControls();
        }
        private void RefreshProjects()
        {
            dgvProjects.DataSource = null;
            dgvProjects.DataSource = DataManager.Projects
                                                .Where(p => p.UserId == DataManager.CurrentUser.Id)
                                                .Select(p => new { p.Id, p.Название, p.Описание })
                                                .ToList();
            dgvProjects.Columns["Id"].Visible = false;
            dgvProjects.ClearSelection();
            _selectedProject = null;
            lblSelectedProject.Text = "Выберите проект";
            RefreshTasks();
        }
        private void btnAddProjects_Click(object sender, EventArgs e)
        {
            ProjectForm projectForm = new ProjectForm();
            if (projectForm.ShowDialog() == DialogResult.OK)
            {
                Project newProject = projectForm.Project;
                newProject.UserId = DataManager.CurrentUser.Id;
                DataManager.AddProject(newProject);
                RefreshProjects();
            }
        }

        private void btnEditProjects_Click(object sender, EventArgs e)
        {
            if (dgvProjects.SelectedRows.Count > 0)
            {
                int projectId = (int)dgvProjects.SelectedRows[0].Cells["Id"].Value;
                Project projectToEdit = DataManager.Projects.FirstOrDefault(p => p.Id == projectId);

                if (projectToEdit != null)
                {
                    ProjectForm projectForm = new ProjectForm(projectToEdit);
                    if (projectForm.ShowDialog() == DialogResult.OK)
                    {
                        DataManager.UpdateProject(projectForm.Project);
                        RefreshProjects();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите проект для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnDeleteProjects_Click(object sender, EventArgs e)
        {
            if (dgvProjects.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Вы уверены, что хотите удалить этот проект и все связанные с ним задачи?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int projectId = (int)dgvProjects.SelectedRows[0].Cells["Id"].Value;
                    DataManager.DeleteProject(projectId);
                    RefreshProjects();
                }
            }
            else
            {
                MessageBox.Show("Выберите проект для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnAddTask_Click_1(object sender, EventArgs e)
        {
            if (_selectedProject == null)
            {
                MessageBox.Show("Сначала выберите проект, к которому будет относиться задача.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TaskForm taskForm = new TaskForm();
            if (taskForm.ShowDialog() == DialogResult.OK)
            {
                TaskItem newTask = taskForm.TaskItem;
                newTask.ProjectId = _selectedProject.Id;
                DataManager.AddTask(newTask);
                RefreshTasks();
            }
        }
        private void btnEditTask_Click_1(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count > 0)
            {
                int taskId = (int)dgvTasks.SelectedRows[0].Cells["Id"].Value;
                TaskItem taskToEdit = DataManager.Tasks.FirstOrDefault(t => t.Id == taskId);

                if (taskToEdit != null)
                {
                    TaskForm taskForm = new TaskForm(taskToEdit);
                    if (taskForm.ShowDialog() == DialogResult.OK)
                    {
                        DataManager.UpdateTask(taskForm.TaskItem);
                        RefreshTasks();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите задачу для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnDeleteTask_Click_1(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Вы уверены, что хотите удалить эту задачу?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int taskId = (int)dgvTasks.SelectedRows[0].Cells["Id"].Value;
                    DataManager.DeleteTask(taskId);
                    RefreshTasks();
                }
            }
            else
            {
                MessageBox.Show("Выберите задачу для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void dgvTasks_SelectionChanged_1(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count > 0)
            {
                int taskId = (int)dgvTasks.SelectedRows[0].Cells["Id"].Value;
                _selectedTask = DataManager.Tasks.FirstOrDefault(t => t.Id == taskId);
            }
            else
            {
                _selectedTask = null;
            }
            UpdateTimerControls();
        }
        private void UpdateTimerControls()
        {
            btnStartTimer.Enabled = _selectedTask != null && !_isTimerRunning;
            btnStopTimer.Enabled = _isTimerRunning;

            if (!_isTimerRunning)
            {
                lblTimerDisplay.Text = "00:00:00";
            }
        }
        private void btnStartTimer_Click_1(object sender, EventArgs e)
        {
            if (_selectedTask == null)
            {
                MessageBox.Show("Выберите задачу, чтобы запустить таймер.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_isTimerRunning) return;

            _timerStartTime = DateTime.Now;
            _isTimerRunning = true;
            taskTimer.Start();
            _selectedTask.Status = "InProgress";
            DataManager.UpdateTask(_selectedTask);
            RefreshTasks();
            UpdateTimerControls();
        }
        private void btnStopTimer_Click_1(object sender, EventArgs e)
        {
            if (!_isTimerRunning) return;

            taskTimer.Stop();
            _isTimerRunning = false;
            DateTime endTime = DateTime.Now;

            if (_selectedTask != null)
            {
                _selectedTask.TimeEntries.Add(new TimeEntry { StartTime = _timerStartTime, EndTime = endTime });
                _selectedTask.Status = "Ожидание";
                DataManager.UpdateTask(_selectedTask);
                RefreshTasks();
            }
            UpdateTimerControls();
        }
        private void TaskTimer_Tick(object sender, EventArgs e)
        {
            if (_isTimerRunning)
            {
                TimeSpan elapsed = DateTime.Now - _timerStartTime;
                lblTimerDisplay.Text = elapsed.ToString(@"hh\:mm\:ss");
            }
        }
        private void btnGenerateReport_Click_1(object sender, EventArgs e)
        {
            rtbReport.Clear();
            rtbReport.AppendText($"Отчет о затраченном времени для пользователя: {DataManager.CurrentUser.Username}\n");
            rtbReport.AppendText("------------------------------------------------------------------\n\n");

            var userProjects = DataManager.Projects.Where(p => p.UserId == DataManager.CurrentUser.Id).ToList();

            if (!userProjects.Any())
            {
                rtbReport.AppendText("У вас пока нет проектов.\n");
                return;
            }

            foreach (var project in userProjects)
            {
                rtbReport.AppendText($"Проект: {project.Название} (ID: {project.Id})\n");
                rtbReport.AppendText($"  Описание: {project.Описание}\n");

                var projectTasks = DataManager.Tasks.Where(t => t.ProjectId == project.Id).ToList();

                if (!projectTasks.Any())
                {
                    rtbReport.AppendText("  Нет задач для этого проекта.\n\n");
                    continue;
                }

                TimeSpan projectTotalTime = TimeSpan.Zero;

                foreach (var task in projectTasks)
                {
                    rtbReport.AppendText($"  Задача: {task.Название} (ID: {task.Id})\n");
                    rtbReport.AppendText($"    Описание: {task.Описание}\n");
                    rtbReport.AppendText($"    Статус: {task.Status}\n");

                    TimeSpan taskTotalTime = TimeSpan.Zero;
                    if (task.TimeEntries.Any())
                    {
                        rtbReport.AppendText("    Записи времени:\n");
                        foreach (var entry in task.TimeEntries.OrderBy(te => te.StartTime))
                        {
                            rtbReport.AppendText($"      Начало: {entry.StartTime:dd.MM.yyyy HH:mm:ss}, Конец: {entry.EndTime:dd.MM.yyyy HH:mm:ss}, Длительность: {entry.Duration.ToString(@"hh\:mm\:ss")}\n");
                            taskTotalTime += entry.Duration;
                        }
                    }
                    else
                    {
                        rtbReport.AppendText("    Нет записей времени.\n");
                    }
                    rtbReport.AppendText($"    Общее время по задаче: {taskTotalTime.ToString(@"hh\:mm\:ss")}\n\n");
                    projectTotalTime += taskTotalTime;
                }
                rtbReport.AppendText($"  Общее время по проекту: {projectTotalTime.ToString(@"hh\:mm\:ss")}\n");
                rtbReport.AppendText("------------------------------------------------------------------\n\n");
            }
        }

        private void taskTimer_Tick_1(object sender, EventArgs e)
        {

        }

        private void dgvTasks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvProjects_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

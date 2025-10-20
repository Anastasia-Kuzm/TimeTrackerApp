namespace TimeTrackerApp
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblCurrentUser = new Label();
            tabControlMain = new TabControl();
            Projects = new TabPage();
            btnEditProjects = new Button();
            btnDeleteProjects = new Button();
            btnAddProjects = new Button();
            dgvProjects = new DataGridView();
            Tasks = new TabPage();
            lblTimerDisplay = new Label();
            btnStopTimer = new Button();
            btnStartTimer = new Button();
            btnDeleteTask = new Button();
            btnEditTask = new Button();
            btnAddTask = new Button();
            dgvTasks = new DataGridView();
            lblSelectedProject = new Label();
            Reports = new TabPage();
            rtbReport = new RichTextBox();
            btnGenerateReport = new Button();
            taskTimer = new System.Windows.Forms.Timer(components);
            tabControlMain.SuspendLayout();
            Projects.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProjects).BeginInit();
            Tasks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
            Reports.SuspendLayout();
            SuspendLayout();
            // 
            // lblCurrentUser
            // 
            lblCurrentUser.AutoSize = true;
            lblCurrentUser.Location = new Point(12, 9);
            lblCurrentUser.Name = "lblCurrentUser";
            lblCurrentUser.Size = new Size(0, 20);
            lblCurrentUser.TabIndex = 0;
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(Projects);
            tabControlMain.Controls.Add(Tasks);
            tabControlMain.Controls.Add(Reports);
            tabControlMain.Location = new Point(12, 32);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(776, 406);
            tabControlMain.TabIndex = 1;
            // 
            // Projects
            // 
            Projects.BackColor = Color.MintCream;
            Projects.Controls.Add(btnEditProjects);
            Projects.Controls.Add(btnDeleteProjects);
            Projects.Controls.Add(btnAddProjects);
            Projects.Controls.Add(dgvProjects);
            Projects.Location = new Point(4, 29);
            Projects.Name = "Projects";
            Projects.Padding = new Padding(3);
            Projects.Size = new Size(768, 373);
            Projects.TabIndex = 0;
            Projects.Text = "Проекты";
            // 
            // btnEditProjects
            // 
            btnEditProjects.BackColor = Color.PaleTurquoise;
            btnEditProjects.Location = new Point(6, 47);
            btnEditProjects.Name = "btnEditProjects";
            btnEditProjects.Size = new Size(268, 35);
            btnEditProjects.TabIndex = 2;
            btnEditProjects.Text = "Изменить проект";
            btnEditProjects.UseVisualStyleBackColor = false;
            btnEditProjects.Click += btnEditProjects_Click;
            // 
            // btnDeleteProjects
            // 
            btnDeleteProjects.BackColor = Color.PaleTurquoise;
            btnDeleteProjects.Location = new Point(6, 88);
            btnDeleteProjects.Name = "btnDeleteProjects";
            btnDeleteProjects.Size = new Size(268, 35);
            btnDeleteProjects.TabIndex = 2;
            btnDeleteProjects.Text = "Удалить проект";
            btnDeleteProjects.UseVisualStyleBackColor = false;
            btnDeleteProjects.Click += btnDeleteProjects_Click;
            // 
            // btnAddProjects
            // 
            btnAddProjects.BackColor = Color.PaleTurquoise;
            btnAddProjects.Location = new Point(6, 6);
            btnAddProjects.Name = "btnAddProjects";
            btnAddProjects.Size = new Size(268, 35);
            btnAddProjects.TabIndex = 1;
            btnAddProjects.Text = "Добавить проект";
            btnAddProjects.UseVisualStyleBackColor = false;
            btnAddProjects.Click += btnAddProjects_Click;
            // 
            // dgvProjects
            // 
            dgvProjects.BackgroundColor = Color.AliceBlue;
            dgvProjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProjects.Location = new Point(280, 6);
            dgvProjects.Name = "dgvProjects";
            dgvProjects.RowHeadersWidth = 51;
            dgvProjects.Size = new Size(482, 361);
            dgvProjects.TabIndex = 0;
            dgvProjects.CellContentClick += dgvProjects_CellContentClick;
            dgvProjects.SelectionChanged += dgvProjects_SelectionChanged_1;
            // 
            // Tasks
            // 
            Tasks.BackColor = Color.MintCream;
            Tasks.Controls.Add(lblTimerDisplay);
            Tasks.Controls.Add(btnStopTimer);
            Tasks.Controls.Add(btnStartTimer);
            Tasks.Controls.Add(btnDeleteTask);
            Tasks.Controls.Add(btnEditTask);
            Tasks.Controls.Add(btnAddTask);
            Tasks.Controls.Add(dgvTasks);
            Tasks.Controls.Add(lblSelectedProject);
            Tasks.Location = new Point(4, 29);
            Tasks.Name = "Tasks";
            Tasks.Padding = new Padding(3);
            Tasks.Size = new Size(768, 373);
            Tasks.TabIndex = 1;
            Tasks.Text = "Задачи";
            // 
            // lblTimerDisplay
            // 
            lblTimerDisplay.AutoSize = true;
            lblTimerDisplay.Font = new Font("Segoe UI", 14F);
            lblTimerDisplay.Location = new Point(6, 214);
            lblTimerDisplay.Name = "lblTimerDisplay";
            lblTimerDisplay.Size = new Size(78, 32);
            lblTimerDisplay.TabIndex = 7;
            lblTimerDisplay.Text = "label1";
            // 
            // btnStopTimer
            // 
            btnStopTimer.BackColor = Color.PaleTurquoise;
            btnStopTimer.Location = new Point(140, 160);
            btnStopTimer.Name = "btnStopTimer";
            btnStopTimer.Size = new Size(130, 51);
            btnStopTimer.TabIndex = 6;
            btnStopTimer.Text = "Остановить таймер";
            btnStopTimer.UseVisualStyleBackColor = false;
            btnStopTimer.Click += btnStopTimer_Click_1;
            // 
            // btnStartTimer
            // 
            btnStartTimer.BackColor = Color.PaleTurquoise;
            btnStartTimer.Location = new Point(6, 160);
            btnStartTimer.Name = "btnStartTimer";
            btnStartTimer.Size = new Size(130, 51);
            btnStartTimer.TabIndex = 5;
            btnStartTimer.Text = "Запустить таймер";
            btnStartTimer.UseVisualStyleBackColor = false;
            btnStartTimer.Click += btnStartTimer_Click_1;
            // 
            // btnDeleteTask
            // 
            btnDeleteTask.BackColor = Color.PaleTurquoise;
            btnDeleteTask.Location = new Point(6, 119);
            btnDeleteTask.Name = "btnDeleteTask";
            btnDeleteTask.Size = new Size(268, 35);
            btnDeleteTask.TabIndex = 4;
            btnDeleteTask.Text = "Удалить задачу";
            btnDeleteTask.UseVisualStyleBackColor = false;
            btnDeleteTask.Click += btnDeleteTask_Click_1;
            // 
            // btnEditTask
            // 
            btnEditTask.BackColor = Color.PaleTurquoise;
            btnEditTask.Location = new Point(6, 78);
            btnEditTask.Name = "btnEditTask";
            btnEditTask.Size = new Size(268, 35);
            btnEditTask.TabIndex = 3;
            btnEditTask.Text = "Изменить задачу";
            btnEditTask.UseVisualStyleBackColor = false;
            btnEditTask.Click += btnEditTask_Click_1;
            // 
            // btnAddTask
            // 
            btnAddTask.BackColor = Color.PaleTurquoise;
            btnAddTask.Location = new Point(6, 37);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(268, 35);
            btnAddTask.TabIndex = 2;
            btnAddTask.Text = "Добавить задачу";
            btnAddTask.UseVisualStyleBackColor = false;
            btnAddTask.Click += btnAddTask_Click_1;
            // 
            // dgvTasks
            // 
            dgvTasks.BackgroundColor = Color.AliceBlue;
            dgvTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTasks.Location = new Point(280, 9);
            dgvTasks.Name = "dgvTasks";
            dgvTasks.RowHeadersWidth = 51;
            dgvTasks.Size = new Size(482, 361);
            dgvTasks.TabIndex = 1;
            dgvTasks.CellContentClick += dgvTasks_CellContentClick;
            dgvTasks.SelectionChanged += dgvTasks_SelectionChanged_1;
            // 
            // lblSelectedProject
            // 
            lblSelectedProject.AutoSize = true;
            lblSelectedProject.Location = new Point(6, 3);
            lblSelectedProject.Name = "lblSelectedProject";
            lblSelectedProject.Size = new Size(0, 20);
            lblSelectedProject.TabIndex = 0;
            // 
            // Reports
            // 
            Reports.BackColor = Color.MintCream;
            Reports.Controls.Add(rtbReport);
            Reports.Controls.Add(btnGenerateReport);
            Reports.Location = new Point(4, 29);
            Reports.Name = "Reports";
            Reports.Padding = new Padding(3);
            Reports.Size = new Size(768, 373);
            Reports.TabIndex = 2;
            Reports.Text = "Отчёты";
            // 
            // rtbReport
            // 
            rtbReport.BackColor = Color.AliceBlue;
            rtbReport.Location = new Point(232, 6);
            rtbReport.Name = "rtbReport";
            rtbReport.Size = new Size(530, 361);
            rtbReport.TabIndex = 1;
            rtbReport.Text = "";
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.BackColor = Color.PaleTurquoise;
            btnGenerateReport.Location = new Point(6, 6);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(220, 36);
            btnGenerateReport.TabIndex = 0;
            btnGenerateReport.Text = "Создать отчёт";
            btnGenerateReport.UseVisualStyleBackColor = false;
            btnGenerateReport.Click += btnGenerateReport_Click_1;
            // 
            // taskTimer
            // 
            taskTimer.Interval = 1000;
            taskTimer.Tick += taskTimer_Tick_1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControlMain);
            Controls.Add(lblCurrentUser);
            Name = "MainForm";
            FormClosed += MainForm_FormClosed_1;
            Load += MainForm_Load_1;
            tabControlMain.ResumeLayout(false);
            Projects.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProjects).EndInit();
            Tasks.ResumeLayout(false);
            Tasks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
            Reports.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCurrentUser;
        private TabControl tabControlMain;
        private TabPage Projects;
        private Button btnAddProjects;
        private DataGridView dgvProjects;
        private TabPage Tasks;
        private TabPage Reports;
        private Button btnEditProjects;
        private Button btnDeleteProjects;
        private DataGridView dgvTasks;
        private Label lblSelectedProject;
        private Label lblTimerDisplay;
        private Button btnStopTimer;
        private Button btnStartTimer;
        private Button btnDeleteTask;
        private Button btnEditTask;
        private Button btnAddTask;
        private RichTextBox rtbReport;
        private Button btnGenerateReport;
        private System.Windows.Forms.Timer taskTimer;
    }
}
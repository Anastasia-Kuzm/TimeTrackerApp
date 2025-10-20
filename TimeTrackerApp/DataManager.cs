using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TimeTrackerApp
{
    public static class DataManager
    {
        private static string _dataDirectory = "Data";
        private static string _usersFilePath = Path.Combine(_dataDirectory, "users.json");
        private static string _projectsFilePath = Path.Combine(_dataDirectory, "projects.json");
        private static string _tasksFilePath = Path.Combine(_dataDirectory, "tasks.json");

        public static List<User> Users { get; private set; } = new List<User>();
        public static List<Project> Projects { get; private set; } = new List<Project>();
        public static List<TaskItem> Tasks { get; private set; } = new List<TaskItem>();

        public static User CurrentUser { get; set; }

        static DataManager()
        {
            if (!Directory.Exists(_dataDirectory))
            {
                Directory.CreateDirectory(_dataDirectory);
            }
            LoadData();
        }

        public static void LoadData()
        {
            Users = LoadFromFile<User>(_usersFilePath);
            Projects = LoadFromFile<Project>(_projectsFilePath);
            Tasks = LoadFromFile<TaskItem>(_tasksFilePath);
        }

        public static void SaveData()
        {
            SaveToFile(Users, _usersFilePath);
            SaveToFile(Projects, _projectsFilePath);
            SaveToFile(Tasks, _tasksFilePath);
        }

        private static List<T> LoadFromFile<T>(string filePath) where T : class
        {
            if (File.Exists(filePath))
            {
                try
                {
                    string jsonString = File.ReadAllText(filePath);
                    return JsonSerializer.Deserialize<List<T>>(jsonString) ?? new List<T>();
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show($"Ошибка при загрузке данных из {filePath}: {ex.Message}", "Ошибка", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                    return new List<T>();
                }
            }
            return new List<T>();
        }

        private static void SaveToFile<T>(List<T> data, string filePath) where T : class
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(data, options);
                File.WriteAllText(filePath, jsonString);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Ошибка при сохранении данных в {filePath}: {ex.Message}", "Ошибка", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }
        public static User RegisterUser(string username, string password)
        {
            if (Users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                return null;
            }

            int newId = Users.Any() ? Users.Max(u => u.Id) + 1 : 1;
            var newUser = new User { Id = newId, Username = username, Password = password };
            Users.Add(newUser);
            SaveData();
            return newUser;
        }

        public static User AuthenticateUser(string username, string password)
        {
            return Users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && u.Password == password);
        }

        public static void AddProject(Project project)
        {
            project.Id = Projects.Any() ? Projects.Max(p => p.Id) + 1 : 1;
            Projects.Add(project);
            SaveData();
        }

        public static void UpdateProject(Project project)
        {
            var existingProject = Projects.FirstOrDefault(p => p.Id == project.Id);
            if (existingProject != null)
            {
                existingProject.Название = project.Название;
                existingProject.Описание = project.Описание;
                SaveData();
            }
        }

        public static void DeleteProject(int projectId)
        {
            Projects.RemoveAll(p => p.Id == projectId);
            Tasks.RemoveAll(t => t.ProjectId == projectId);
            SaveData();
        }
        public static void AddTask(TaskItem task)
        {
            task.Id = Tasks.Any() ? Tasks.Max(t => t.Id) + 1 : 1;
            Tasks.Add(task);
            SaveData();
        }

        public static void UpdateTask(TaskItem task)
        {
            var existingTask = Tasks.FirstOrDefault(t => t.Id == task.Id);
            if (existingTask != null)
            {
                existingTask.Название = task.Название;
                existingTask.Описание = task.Описание;
                existingTask.Статус = task.Статус;
                existingTask.TimeEntries = task.TimeEntries;
                SaveData();
            }
        }

        public static void DeleteTask(int taskId)
        {
            Tasks.RemoveAll(t => t.Id == taskId);
            SaveData();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeTrackerApp
{
    public class TaskItem
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string Название { get; set; }
        public string Описание { get; set; }
        public string Статус { get; set; } = "Создан";//"Создан", "В процессе", "Завершён"
        public List<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();

        public TaskItem() { }
    }
}

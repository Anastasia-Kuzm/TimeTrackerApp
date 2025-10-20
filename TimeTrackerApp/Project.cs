using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeTrackerApp
{
    public class Project
    {
        public int Id { get; set; }
        public string Название { get; set; }
        public string Описание { get; set; }
        public int UserId { get; set; }

        public Project() { }
    }
}

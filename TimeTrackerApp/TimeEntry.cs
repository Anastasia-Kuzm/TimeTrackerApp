using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeTrackerApp
{
    public class TimeEntry
    {
        public DateTime Время_начала { get; set; }
        public DateTime Время_окончания { get; set; }
        public TimeSpan Duration => Время_окончания - Время_начала;

        public TimeEntry() { }
    }
}

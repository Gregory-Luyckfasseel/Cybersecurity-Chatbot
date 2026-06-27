using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10441344_PROG6221_GUI_POE
{
    class Task
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int? DaysToReminder { get; set; }
        public bool IsCompleted { get; set; } = false;

        public override string ToString()
        {
            return $"{Title} - {Description}" + (IsCompleted ? " (Completed)" : "");
        }
    }
}

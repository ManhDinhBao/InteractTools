using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InteractTools.Models
{
    public class MLogger
    {
        public DateTime LogTime { get; set; }
        public string Action { get; set; }

        public MLogger(DateTime logTime, string action)
        {
            LogTime = logTime;
            Action = action;
        }

        public override string ToString()
        {
            return $"{LogTime.ToString("dd/MM/yyyy HH:mm")} - {Action}";
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PCSMS
{
   public class InformationCallViewModel
    {
        public int MainId { get; set; }
        public int CustomerId { get; set; }
        public string RegistartionDate { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string PriorityTitle { get; set; }
        public string ReminderDate { get; set; }
        public string RegistredUserName { get; set; }
    }
}

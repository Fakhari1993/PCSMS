using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PCSMS
{
   public class ListMyCustomerViewModel
    {
        public int CallId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerTelephone { get; set; }
        public int Count { get; set; }
        public string Date_lastCallTime { get; set; }
        public string DateRegistration { get; set; }

    }
}

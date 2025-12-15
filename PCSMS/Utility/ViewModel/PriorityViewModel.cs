using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCSMS
{
   public class PriorityViewModel
    {
        [Required]
        public int PriorityId { get; set; }
        public string PriorityName { get; set; }
    }
}

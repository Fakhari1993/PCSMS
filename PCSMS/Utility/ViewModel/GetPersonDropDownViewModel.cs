using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCSMS
{
   public class GetPersonDropDownViewModel
    {
        [Required]
        public int PersonId { get; set; }
        public string PersonName { get; set; }
        public string TelephoneNumber { get; set; }
        public int PersonCode { get; set; }
    }
}

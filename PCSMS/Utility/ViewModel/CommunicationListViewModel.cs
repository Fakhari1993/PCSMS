using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCSMS
{
   public class CommunicationListViewModel
    {
        [Required]
        public int CustomerCode { get; set; }
        [Required]
        public string CustomerName { get; set; }
        [Display(Name ="تاریخ ثبت")]
        [Required]
        public string DateRegistration { get; set; }
        public int TitleId { get; set; }
        public string TitleName { get; set; }
        public int priorityId { get; set; }
        public int MainId { get; set; }
        [Display(Name ="اولویت")]
        public string priority { get; set; }
        public string ReminderDate { get; set; }
        public string UserAccept { get; set; } //نمی دونم برای چه فیلدی در دیتابیس است؟
        public byte StatusId { get; set; }
        public string StatusName { get; set; }
        public string Description { get; set; }

    }
}

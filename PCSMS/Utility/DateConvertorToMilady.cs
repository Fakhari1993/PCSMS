using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace PCSMS
{
   public static class DateConvertorToMilady
    {
        public static DateTime ToMilady(this DateTime dateTime) 
        {
            //var array = dateTime.Split('/');
            PersianCalendar pc = new PersianCalendar();
            DateTime dt = new DateTime(dateTime.Year,dateTime.Month,dateTime.Day,pc);
            return dt;
        }
    }
}

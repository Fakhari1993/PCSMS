using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCSMS
{
   public class MainServices:IMainRepository
    {
      private PCSMS_1Entities db;
        public MainServices(PCSMS_1Entities pcsms_1Entities1)
        {
            db = pcsms_1Entities1;
        }

        public void AddMain(Main main)
        {
            db.Main.Add(main);
        }

        public void DeleteMain(int MainId)
        {
           var main =  db.Main.Find(MainId);
            var attachlist = db.Attach.Where(d => d.MainId == MainId).ToList();
            foreach (var item in attachlist)
            {
                db.Attach.Remove(item);
            }
            db.Main.Remove(main);
        }

        public Main GetMainById(int MainId)
        {
            return db.Main.Find(MainId);
        }

        public void UpdateMain(Main main)
        {
            db.Entry(main).State = System.Data.EntityState.Modified;
           
        }
    }
}

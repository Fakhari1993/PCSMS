using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCSMS
{
    public class AttachServices : IAttachRepository
    {
        PCSMS_1Entities db;
        public AttachServices(PCSMS_1Entities pcsms_1Entities1)
        {
            db = pcsms_1Entities1;
        }
        public void AddAttach(Attach attach)
        {
            db.Attach.Add(attach);
        }

        public void DleteAttach(int attachID)
        {
            var selectedAttach = db.Attach.SingleOrDefault(d=>d.attachId==attachID);
            db.Attach.Remove(selectedAttach);
        }
    }
}

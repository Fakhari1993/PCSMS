using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCSMS
{
    interface IAttachRepository
    {
        void AddAttach(Attach attach);
        void DleteAttach(int attachID);
    }
}

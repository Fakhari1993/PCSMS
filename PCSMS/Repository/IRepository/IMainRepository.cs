using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCSMS
{
    interface IMainRepository
    {
        void AddMain(Main main);
        void DeleteMain(int MainId);
        Main GetMainById(int MainId);
        void UpdateMain(Main main);
    }
}

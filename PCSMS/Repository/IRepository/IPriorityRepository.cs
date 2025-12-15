using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCSMS
{
    interface IPriorityRepository
    {
        void AddPriority(string Name);
        List<PriorityViewModel> GetPriority();
        string GetNamePriorityByName(int PriorityId);
        int GetPriorityIdByName(string PriorityName);
    }
}

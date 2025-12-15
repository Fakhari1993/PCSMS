using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCSMS
{
    public class PriorityServices : IPriorityRepository
    {
        private PCSMS_1Entities _db;
        public PriorityServices(PCSMS_1Entities pcsms_1Entities1)
        {
            _db = pcsms_1Entities1;
        }
        public void AddPriority(string Name)
        {
            _db.Priority.Add(new Priority() { PriorityTitle = Name.Trim() });

        }

        public string GetNamePriorityByName(int PriorityId)
        {
            return _db.Priority.SingleOrDefault(d => d.PriorityId == PriorityId).PriorityTitle;
        }

        public List<PriorityViewModel> GetPriority()
        {
            try
            {
                return _db.Priority.Select(d => new PriorityViewModel() { PriorityId = d.PriorityId, PriorityName = d.PriorityTitle }).ToList();
            }
            catch (Exception)
            {
                return null;
            }
        }

        public int GetPriorityIdByName(string PriorityName)

        {
            return _db.Priority.SingleOrDefault(d => d.PriorityTitle.Trim() == PriorityName.Trim()).PriorityId;
        }
    }
}

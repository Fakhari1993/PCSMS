using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCSMS
{
    public class TitleServices : ITitleRepository
    {
        PCSMS_1Entities db;
        public TitleServices(PCSMS_1Entities pcsms_1)
        {
            db = pcsms_1;
        }
        public void AddTitle(string TitleName)
        {
            db.Title.Add(new Title() { TitleName = TitleName.Trim() });
        }

        public string GetNameTitleById(int TitleId)
        {
            return db.Title.SingleOrDefault(d => d.TitleID == TitleId).TitleName;
        }

        public int GetTitleIdByTitleName(string TitleName)
        {
          return db.Title.SingleOrDefault(d => d.TitleName.Trim() == TitleName.Trim()).TitleID;
        }

        public List<TitlesViewModel> GetTitles()
        {
            return db.Title.Select(d => new TitlesViewModel() { TitleId = d.TitleID, TitleName = d.TitleName }).ToList();
        }
    }
}

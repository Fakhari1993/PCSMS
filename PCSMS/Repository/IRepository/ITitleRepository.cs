using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCSMS
{
   public interface ITitleRepository
    {
         void AddTitle(string TitleName);
        List<TitlesViewModel> GetTitles();
        string GetNameTitleById(int TitleId);
        int GetTitleIdByTitleName(string TitleName);
        
    }
}

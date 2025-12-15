using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCSMS
{
  public interface IPersonRepository
    {
        List<GetPersonDropDownViewModel> GetPersonsForDropDown();
        Table_045_PersonInfo GetPersonInfo(int PersonId);
        string GetNameCustomerById(int CustomerId);
        Table_045_PersonInfo GetPersonByPersonCode(int PersonCode);
    }
}

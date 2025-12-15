using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCSMS
{
    public class PersonRepository : IPersonRepository
    {
        private PBASE_1Entities1 _db;
        public PersonRepository(PBASE_1Entities1 pBASE_1Entities)
        {
            _db = pBASE_1Entities;
        }

        public string GetNameCustomerById(int CustomerId)
        {
            var lit =_db.Table_045_PersonInfo.ToList();
            var sel = _db.Table_045_PersonInfo.Find(CustomerId);
            return _db.Table_045_PersonInfo.SingleOrDefault(d => d.ColumnId == CustomerId).Column02;
        }

        public Table_045_PersonInfo GetPersonByPersonCode(int PersonCode)
        {
            try
            {
                return _db.Table_045_PersonInfo.Where(d=>d.Table_045_PersonScope.Any(s=>s.Column02==1)).SingleOrDefault(d => d.Column01 == PersonCode);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public Table_045_PersonInfo GetPersonInfo(int PersonId)
        {
            try
            {
                var person = _db.Table_045_PersonInfo.SingleOrDefault(d => d.ColumnId == PersonId);
                return person;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public List<GetPersonDropDownViewModel> GetPersonsForDropDown()
        {
            //List<Table_045_PersonInfo> Test = new List<Table_045_PersonInfo>();
           return _db.Table_045_PersonInfo.Where(d => d.Table_045_PersonScope.Any(v=>v.Column02==1)).Select(d => new GetPersonDropDownViewModel() { TelephoneNumber = d.Column07, PersonCode = d.Column01, PersonId = d.ColumnId, PersonName = d.Column02 }).ToList();
            //foreach (var item in _db.Table_045_PersonInfo)
            //{
            //    foreach (var item2 in item.Table_045_PersonScope)
            //    {
            //        if (item2.Column02 == 1)
            //        {
            //            Test.Add(item);
            //        }
            //    }
            //}
            //List<GetPersonDropDownViewModel> viewmodel = new List<GetPersonDropDownViewModel>();
            //viewmodel = Test.Select(d => new GetPersonDropDownViewModel() { PersonId = d.ColumnId.ToString(), PersonName = d.Column02 }).ToList();
            //return viewmodel;
        }
    }
}

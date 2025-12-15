using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCSMS
{
    public class Utility : IUtility
    {
        private PCSMS_1Entities db;
        private PBASE_1Entities1 db2;

        public Utility(PCSMS_1Entities pcsms_1Entities, PBASE_1Entities1 pBASE_1Entities)
        {
            db2 = pBASE_1Entities;
            db = pcsms_1Entities;
        }
        public List<AttachForCallViewModel> GetAttachForCallViewModels(int MainId, int CustomerId)
        {
            return db.Attach.Where(d => d.MainId == MainId).Select(c => new AttachForCallViewModel() { AttachId = c.attachId, AttachName = c.attachname, AttachTitle = c.attachtitle, MainId = c.MainId }).ToList();
        }
        public List<CommunicationListViewModel> GetCommunicationListViewModels(string FromDate = null, string ToDate = null)
        {
            List<CommunicationListViewModel> list = new List<CommunicationListViewModel>();
            PersonRepository services = new PersonRepository(db2);
            if (!string.IsNullOrEmpty(FromDate) && !string.IsNullOrEmpty(ToDate))
            {
                try
                {
                    int fromdate = int.Parse(FromDate.Replace("/", ""));
                    int todate = int.Parse(ToDate.Replace("/", ""));
                    list = db.Main.Select(d => new CommunicationListViewModel()
                    {
                        //CustomerName = services.GetNameCustomerById(d.CustomerId),
                        MainId = d.Id,
                        CustomerCode = d.CustomerId,
                        DateRegistration = d.DateRegistration,
                        priority = d.Priority.PriorityTitle,
                        ReminderDate = d.ReminderDate,
                        priorityId = d.PriorityId,
                        TitleId = d.TitleId,
                        TitleName = d.Title.TitleName,
                        StatusId = d.StatusId.Value,
                        Description = d.Description,
                        UserAccept = d.RegistredUser,
                        //StatusName = GetStatusNameByStatusId(d.StatusId.Value)
                    }).ToList();
                    list = list.Where(d => int.Parse(d.DateRegistration.Replace("/", "")) >= int.Parse(FromDate.Replace("/", "")) && int.Parse(d.DateRegistration.Replace("/", "")) <= int.Parse(ToDate.Replace("/", ""))).ToList();

                }

                catch (Exception)
                {

                }

            }

            else
            {
                list = db.Main.Select(d => new CommunicationListViewModel()
                {
                    //CustomerName = services.GetNameCustomerById(d.CustomerId),
                    MainId = d.Id,
                    CustomerCode = d.CustomerId,
                    DateRegistration = d.DateRegistration,
                    priority = d.Priority.PriorityTitle,
                    ReminderDate = d.ReminderDate,
                    priorityId = d.PriorityId,
                    TitleId = d.TitleId,
                    TitleName = d.Title.TitleName,
                    StatusId = d.StatusId.Value,
                    Description = d.Description,
                    UserAccept = d.RegistredUser,
                    //StatusName = GetStatusNameByStatusId(d.StatusId.Value)
                }).ToList();
            }

            foreach (var item in list)
            {
                item.CustomerName = services.GetNameCustomerById(item.CustomerCode);
                if (item.StatusId == 1)
                {
                    item.StatusName = "باالقوه";
                }
                else if (item.StatusId == 2)
                {
                    item.StatusName = "باالفعل";
                }
            }

            return list.ToList();
        }
        public string GetStatusNameByStatusId(byte StatusId)
        {

            if (StatusId == 1)
            {
                return "باالقوه";
            }
            else
            {
                return "باالفعل";
            }


        }

        public List<CommunicationListViewModel> GetCommunicationListViewModelsForSearch(string FromDate, string ToDate)
        {
            var test = int.Parse(FromDate.Replace("/", ""));
            var list = this.GetCommunicationListViewModels();
            var Flist = list.Where(d => int.Parse(d.DateRegistration.Replace("/", "")) >= int.Parse(FromDate.Replace("/", "")) && int.Parse(d.DateRegistration.Replace("/", "")) <= int.Parse(ToDate.Replace("/", ""))).ToList();
            return Flist;
        }

        public int GetCountForCustomerByCustomerId(int CustomerId)
        {
            return db.Main.Where(c => c.CustomerId == CustomerId).Count();
        }
        public string GetDateOfLastCallForCustomerByCustomerId(int CustomerId)
        {
            var date = db.Main.Where(d => d.CustomerId == CustomerId).Select(c => c.DateRegistration).ToList();
            var d3 = new List<string>();
            foreach (var item in date)
            {
                d3.Add(item.Replace("/", ""));
            }
            List<int> d2 = new List<int>();
            foreach (var item2 in d3)
            {
                d2.Add(int.Parse(item2));
            }
            d2 = d2.OrderByDescending(d => d).ToList();
            var f = d2[0].ToString().Trim();
            var m = f.ToArray();
            string year = f.Substring(0, 4);
            string month = f.Substring(4, 2);
            string day = f.Substring(6, 2);
            string dateF = year + "/" + month + "/" + day;
            return dateF;
        }
        public List<InformationCallViewModel> GetInformationCallsByCustomerId(int CustomerId)
        {
            var model = db.Main.Where(d => d.CustomerId == CustomerId).Select(c => new InformationCallViewModel() { CustomerId = c.CustomerId, Description = c.Description, MainId = c.Id, PriorityTitle = c.Priority.PriorityTitle, RegistartionDate = c.DateRegistration, ReminderDate = c.ReminderDate, Subject = c.Title.TitleName, RegistredUserName = c.RegistredUser });
            return model.ToList();
        }
        public List<InformationCallViewModel> GetInformationCallsByCustomerIdInSelectedDate(int CustomerId, string FromDate, string ToDate)
        {

            var list = this.GetInformationCallsByCustomerId(CustomerId);
            int fromdate = int.Parse(FromDate.Replace("/", ""));
            int todate = int.Parse(ToDate.Replace("/", ""));
            var flist = list.Where(d => int.Parse(d.RegistartionDate.Replace("/", "")) >= fromdate && int.Parse(d.RegistartionDate.Replace("/", "")) <= todate).ToList();
            return flist;

        }
        public List<ListMyCustomerViewModel> GetListMyCustomerViewModels(string FromDate = null, string ToDate = null)
        {
            PersonRepository services = new PersonRepository(db2);
            var listF = new List<ListMyCustomerViewModel>();
            List<ListMyCustomerViewModel> list = new List<ListMyCustomerViewModel>();
               list = db.Main.Select(d => new ListMyCustomerViewModel() {DateRegistration=d.DateRegistration, CallId = d.Id, /*Count = this.GetCountForCustomerByCustomerId(d.CustomerId),*/ CustomerId = d.CustomerId, /*CustomerName = services.GetNameCustomerById(d.CustomerId),*/ CustomerTelephone = d.Telephonenumber/*, Date_lastCallTime = this.GetDateOfLastCallForCustomerByCustomerId(d.CustomerId) */}).ToList();

            if(!string.IsNullOrEmpty(FromDate)&&!string.IsNullOrEmpty(ToDate))
            {
                int fromdate = int.Parse(FromDate.Replace("/",""));
                int todate = int.Parse(ToDate.Replace("/",""));
                list = list.Where(d => int.Parse(d.DateRegistration.Replace("/", "")) >= fromdate && int.Parse(d.DateRegistration.Replace("/", "")) <= todate).ToList();
            }
            foreach (var item in list)
            {
                var date = this.GetDateOfLastCallForCustomerByCustomerId(item.CustomerId);
                var count = this.GetCountForCustomerByCustomerId(item.CustomerId);
                var name = services.GetNameCustomerById(item.CustomerId);
                item.CustomerName = name;
                item.Count = count;
                item.Date_lastCallTime = date;
                if (!listF.Any(d => d.CustomerId == item.CustomerId))
                {
                    listF.Add(item);
                }
            }

            return listF;

        }
    }
}

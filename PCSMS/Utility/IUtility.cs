using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCSMS
{
   public interface IUtility
    {
        List<CommunicationListViewModel> GetCommunicationListViewModels(string FromDate, string ToDate);
        List<CommunicationListViewModel> GetCommunicationListViewModelsForSearch(string FromDate,string ToDate);
        List<ListMyCustomerViewModel> GetListMyCustomerViewModels(string FromDate,string ToDate);
        int GetCountForCustomerByCustomerId(int CustomerId);
        string GetDateOfLastCallForCustomerByCustomerId(int CustomerId);
        List<InformationCallViewModel> GetInformationCallsByCustomerId(int CustomerId);
        List<InformationCallViewModel> GetInformationCallsByCustomerIdInSelectedDate(int CustomerId, string FromDate, string ToDate);
        List<AttachForCallViewModel> GetAttachForCallViewModels(int MainId,int CustomerId);
    }
}

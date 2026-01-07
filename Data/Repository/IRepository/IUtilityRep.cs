using KomunaliniuP.Common;
using KomunaliniuP.Model;
using System.Data;

namespace KomunaliniuP.Data.Repository.IRepository
{
    public interface IUtilityRep
    {
        List<UtilityService> GetAll();
        List<UtilityService> GetAll(Sort Sort);
        List<UtilityService> Search(string likeQuery);
        DataTable GetById(int serviceId);
        bool ExistsName(string name, int? excludeServiceId = null);
        void Insert(string name);
        bool Update(int serviceId, string newName);
        bool DeleteCascade(int serviceId); 
    }
}

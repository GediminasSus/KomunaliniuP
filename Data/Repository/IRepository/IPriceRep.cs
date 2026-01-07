using System.Data;

namespace KomunaliniuP.Data.Repository.IRepository
{
    public interface IPriceRep
    {
        DataTable GetCommunityById(int communityId); 
        DataTable GetPrice(int communityId, int serviceId); 
        bool PriceExists(int communityId, int serviceId);

        void InsertPrice(int communityId, int serviceId, decimal price);
        bool UpdatePrice(int communityId, int serviceId, decimal price);
        bool DeletePrice(int communityId, int serviceId);
    }
}

using KomunaliniuP.Common;
using KomunaliniuP.Model;
using System.Data;

namespace KomunaliniuP.Data.Repository.IRepository
{
    public interface ICommunityRep
    {
        List<Community> GetAll();
        List<Community> GetAll(Sort sort);
        List<Community> Search(string likeQuery);
        DataTable GetById(int communityId);
        bool ExistsNameAddress(string name, string address, int? excludeCommunityId = null);
        void Insert(string name, string address);
        bool Update(int communityId, string newName, string newAddress);
        bool DeleteCascade(int communityId);
    }
}

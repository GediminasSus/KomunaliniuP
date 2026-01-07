using KomunaliniuP.Common;
using System.Data;

namespace KomunaliniuP.Data.Repository.IRepository
{
    public interface IManViewRep
    {
        DataTable GetAll();
        DataTable GetAll(Sort sort);
        DataTable Search(string likeQuery);
    }
}

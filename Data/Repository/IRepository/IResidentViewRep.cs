using System.Data;

namespace KomunaliniuP.Data.Repository.IRepository
{
    public interface IResidentViewRep
    {
        DataTable GetForUser(int userId);
    }
}

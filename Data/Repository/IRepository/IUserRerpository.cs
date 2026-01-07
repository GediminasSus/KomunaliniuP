using KomunaliniuP.Model;

namespace KomunaliniuP.Data.Repository.IRepository
{
    public interface IUserRepository
    {
        User? FindByLogin(string loginName);
    }
}

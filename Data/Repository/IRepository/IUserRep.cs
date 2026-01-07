using KomunaliniuP.Model.Dto;
using System.Data;


namespace KomunaliniuP.Data.Repository.IRepository
{
    public interface IUserRep
    {
        DataTable GetUsers(bool showAdmins, bool showManagers, bool showResidents);
        DataTable SearchUsers(string likeQuery, bool showAdmins, bool showManagers, bool showResidents);
        bool EmailExists(string email);
        bool PhoneExists(string phone);
        bool LoginExists(string login);
        int GetRoleIdByName(string roleName);
        void InsertUser(UserCreateDto dto);
        DataTable GetUserById(int userId);
        bool DeleteUserById(int userId);
    }
}

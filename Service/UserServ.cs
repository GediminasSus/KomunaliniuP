using KomunaliniuP.Common;
using KomunaliniuP.Data.Repository.IRepository;
using KomunaliniuP.Model.Dto;
using System.Data;
using System.Text.RegularExpressions;

namespace KomunaliniuP.Service
{
    public class UserServ
    {
        private readonly IUserRep _repo;

        public UserServ(IUserRep repo)
        {
            _repo = repo;
        }

        public DataTable GetUsers(bool showAdmins, bool showManagers, bool showResidents)
        {
            try
            {
                return _repo.GetUsers(showAdmins, showManagers, showResidents);
            }
            catch
            {
                throw new AppException(ErrorCode.DatabaseError);
            }
        }
        public DataTable SearchUsers(string likeQuery, bool showAdmins, bool showManagers, bool showResidents)
        {
            try
            {
                return _repo.SearchUsers(likeQuery, showAdmins, showManagers, showResidents);
            }
            catch
            {
                throw new AppException(ErrorCode.DatabaseError);
            }
        }
        public string GenerateLogin(string name)
        {
            var baseLogin = Regex.Replace(name.Trim().ToLowerInvariant(), @"\s+", "");
            if (baseLogin.Length == 0) throw new AppException(ErrorCode.ValidationError);

            var login = baseLogin;
            int i = 1;

            while (_repo.LoginExists(login))
            {
                login = baseLogin + i;
                i++;
            }
            return login;
        }
        public void CreateUser(
            string name,
            string surname,
            bool isManager,
            int communityId,
            string phone,
            string email,
            string login,
            string passwordPlain)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(surname) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(passwordPlain))
                throw new AppException(ErrorCode.ValidationError);

            if (_repo.EmailExists(email))
                throw new AppException(ErrorCode.ValidationError);

            if (_repo.PhoneExists(phone))
                throw new AppException(ErrorCode.ValidationError);

            int roleId;
            try
            {
                roleId = _repo.GetRoleIdByName(isManager ? "MANAGER" : "RESIDENT");
            }
            catch
            {
                throw new AppException(ErrorCode.DatabaseError);
            }

            var dto = new UserCreateDto
            {
                Name = name,
                Surname = surname,
                RoleId = roleId,
                CommunityId = communityId,
                LoginName = login,
                PasswordHash = passwordPlain,
                PhoneNumber = phone,
                Email = email
            };

            try
            {
                _repo.InsertUser(dto);
            }
            catch
            {
                throw new AppException(ErrorCode.DatabaseError);
            }
        }

        public DataTable GetUserById(int id)
        {
            try
            {
                var table = _repo.GetUserById(id);
                return table;
            }
            catch
            {
                throw new AppException(ErrorCode.DatabaseError);
            }
        }

        public void DeleteUser(int id)
        {
            try
            {
                bool ok = _repo.DeleteUserById(id);
                if (!ok)
                    throw new AppException(ErrorCode.UserNotFound);
            }
            catch (AppException) { throw; }
            catch
            {
                throw new AppException(ErrorCode.DatabaseError);
            }
        }
    }
}

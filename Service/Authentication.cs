using KomunaliniuP.Common;
using KomunaliniuP.Data.Repository.IRepository;
using KomunaliniuP.Model;

namespace KomunaliniuP.Service
{
    public class Authentication
    {
        private readonly IUserRepository _users;

        public Authentication(IUserRepository users)
        {
            _users = users;
        }

        public User Login(string loginName, string password)
        {
            if (string.IsNullOrWhiteSpace(loginName))
                throw new AppException(ErrorCode.ValidationError);

            var user = _users.FindByLogin(loginName);
            if (user == null)
                throw new AppException(ErrorCode.UserNotFound);

            if (string.IsNullOrWhiteSpace(password))
                throw new AppException(ErrorCode.ValidationError);

            if (user.PasswordHash != password)
                throw new AppException(ErrorCode.InvalidPassword);

            return user;
        }
    }
}

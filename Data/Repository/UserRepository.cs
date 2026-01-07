using KomunaliniuP.Common;
using KomunaliniuP.Data.Repository.IRepository;
using KomunaliniuP.Model;
using MySqlConnector;

namespace KomunaliniuP.Data.Repsitory
{
    public class UserRepository : IUserRepository
    {
        private readonly DbConnection _db;

        public UserRepository(DbConnection db) => _db = db;

        public User? FindByLogin(string loginName)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"
                SELECT user_id, name, surname, role_id, community_id,
                login_name, password_hash, phone_number, email
                FROM users
                WHERE login_name = @login
                LIMIT 1;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@login", loginName);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            int roleId = reader.GetInt32("role_id");

            var role = (RoleType)roleId;

            User user = role switch
            {
                RoleType.Admin => new Admin(),
                RoleType.Manager => new Manager(),
                RoleType.Resident => new Resident(),
                _ => throw new AppException(ErrorCode.ValidationError, $"Unknown role_id: {roleId}")
            };

            user.Id = reader.GetInt32("user_id");
            user.Name = reader.GetString("name");
            user.Surname = reader.GetString("surname");
            user.LoginName = reader.GetString("login_name");
            user.PasswordHash = reader.GetString("password_hash");

            user.PhoneNumber = reader.IsDBNull(reader.GetOrdinal("phone_number"))
                ? null
                : reader.GetString("phone_number");

            user.Email = reader.IsDBNull(reader.GetOrdinal("email"))
                ? null
                : reader.GetString("email");

            user.CommunityId = reader.IsDBNull(reader.GetOrdinal("community_id"))
                ? null
                : reader.GetInt32("community_id");

            return user;
        }
    }
}

using KomunaliniuP.Data.Repository.IRepository;
using KomunaliniuP.Model.Dto;
using MySqlConnector;
using System.Data;

namespace KomunaliniuP.Data.Repository
{
    public class UserRep : IUserRep
    {
        private readonly DbConnection _db;

        public UserRep(DbConnection db) => _db = db;

        public DataTable GetUsers(bool showAdmins, bool showManagers, bool showResidents)
        {

            var roles = new List<string>();
            if (showAdmins) roles.Add("ADMIN");
            if (showManagers) roles.Add("MANAGER");
            if (showResidents) roles.Add("RESIDENT");

            if (roles.Count == 0)
                return new DataTable();

            using var conn = _db.CreateConnection();
            conn.Open();

            var inParams = roles.Select((_, i) => $"@r{i}").ToArray();
            string inClause = string.Join(", ", inParams);

            string sql = $@"
            SELECT *
            FROM v_admin_users_full
            WHERE role_name IN ({inClause})
            ORDER BY user_id;";

            using var cmd = new MySqlCommand(sql, conn);
            for (int i = 0; i < roles.Count; i++)
                cmd.Parameters.AddWithValue($"@r{i}", roles[i]);

            using var adapter = new MySqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public DataTable SearchUsers(string likeQuery, bool showAdmins, bool showManagers, bool showResidents)
        {
            var roles = new List<string>();
            if (showAdmins) roles.Add("ADMIN");
            if (showManagers) roles.Add("MANAGER");
            if (showResidents) roles.Add("RESIDENT");

            if (roles.Count == 0)
                return new DataTable();

            using var conn = _db.CreateConnection();
            conn.Open();

            var inParams = roles.Select((_, i) => $"@r{i}").ToArray();
            string inClause = string.Join(", ", inParams);

            string sql = $@"
                SELECT *
                FROM v_admin_users_full
                WHERE role_name IN ({inClause})
                AND (
                CAST(user_id AS CHAR) LIKE @q
                OR name LIKE @q
                OR surname LIKE @q
                OR login_name LIKE @q
                OR email LIKE @q
                OR phone_number LIKE @q
                )
                ORDER BY user_id;";

            using var cmd = new MySqlCommand(sql, conn);

            for (int i = 0; i < roles.Count; i++)
                cmd.Parameters.AddWithValue($"@r{i}", roles[i]);

            cmd.Parameters.AddWithValue("@q", likeQuery);

            using var adapter = new MySqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public bool EmailExists(string email)
        {
            using var conn = _db.CreateConnection();
            conn.Open();
            const string sql = "SELECT 1 FROM users WHERE email=@email LIMIT 1;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@email", email);
            return cmd.ExecuteScalar() != null;
        }
        public bool PhoneExists(string phone)
        {
            using var conn = _db.CreateConnection();
            conn.Open();
            const string sql = "SELECT 1 FROM users WHERE phone_number=@phone LIMIT 1;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@phone", phone);
            return cmd.ExecuteScalar() != null;
        }
        public bool LoginExists(string login)
        {
            using var conn = _db.CreateConnection();
            conn.Open();
            const string sql = "SELECT 1 FROM users WHERE login_name=@login LIMIT 1;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@login", login);
            return cmd.ExecuteScalar() != null;
        }
        public int GetRoleIdByName(string roleName)
        {
            using var conn = _db.CreateConnection();
            conn.Open();
            const string sql = "SELECT role_id FROM roles WHERE role_name=@name LIMIT 1;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", roleName);

            var obj = cmd.ExecuteScalar();
            if (obj == null) throw new Exception("Role not found.");
            return System.Convert.ToInt32(obj);
        }
        public void InsertUser(UserCreateDto dto)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"
            INSERT INTO users
            (name, surname, role_id, community_id, login_name, password_hash, phone_number, email)
            VALUES
            (@name, @surname, @role_id, @community_id, @login, @pass, @phone, @email);";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", dto.Name);
            cmd.Parameters.AddWithValue("@surname", dto.Surname);
            cmd.Parameters.AddWithValue("@role_id", dto.RoleId);
            cmd.Parameters.AddWithValue("@community_id", dto.CommunityId);
            cmd.Parameters.AddWithValue("@login", dto.LoginName);
            cmd.Parameters.AddWithValue("@pass", dto.PasswordHash);
            cmd.Parameters.AddWithValue("@phone", dto.PhoneNumber);
            cmd.Parameters.AddWithValue("@email", dto.Email);

            cmd.ExecuteNonQuery();
        }
        public DataTable GetUserById(int userId)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"
                SELECT user_id, name, surname, role_id, community_id, login_name, password_hash, phone_number, email
                FROM users
                WHERE user_id = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", userId);

            using var adapter = new MySqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public bool DeleteUserById(int userId)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"DELETE FROM users WHERE user_id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", userId);

            int affected = cmd.ExecuteNonQuery();
            return affected > 0;
        }

    }
}

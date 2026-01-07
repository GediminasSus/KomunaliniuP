using KomunaliniuP.Common;
using KomunaliniuP.Data.Repository.IRepository;
using KomunaliniuP.Model;
using MySqlConnector;
using System.Data;




namespace KomunaliniuP.Data.Repository
{
    public class UtilityRep : IUtilityRep
    {
        private readonly DbConnection _db;

        public UtilityRep(DbConnection db)
        {
            _db = db;
        }
        public List<UtilityService> GetAll() => GetAll(Sort.UtiNameDesc);
        public List<UtilityService> GetAll(Sort sort)
        {
            var result = new List<UtilityService>();

            using var conn = _db.CreateConnection();
            conn.Open();

            string orderBy = sort switch
            {
                Sort.UtiNameAsc => "name ASC",
                Sort.UtiNameDesc => "name DESC",
                Sort.UtiIdAsc => "service_id ASC",
                Sort.UtiIdDesc => "service_id DESC",
                _ => "name ASC"
            };

            string sql = $@"
                SELECT service_id, name
                FROM services
                ORDER BY {orderBy};";

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                result.Add(new UtilityService
                {
                    Id = reader.GetInt32("service_id"),
                    Name = reader.GetString("name")
                });
            }

            return result;
        }
        public List<UtilityService> Search(string likeQuery)
        {
            var result = new List<UtilityService>();

            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"
        SELECT service_id, name
        FROM services
        WHERE name LIKE @q
        ORDER BY name;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@q", likeQuery);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new UtilityService
                {
                    Id = reader.GetInt32("service_id"),
                    Name = reader.GetString("name")
                });
            }
            return result;
        }
        public DataTable GetById(int serviceId)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"
                SELECT service_id, name
                FROM services
                WHERE service_id = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", serviceId);

            using var ad = new MySqlDataAdapter(cmd);
            var table = new DataTable();
            ad.Fill(table);
            return table;
        }

        public bool ExistsName(string name, int? excludeServiceId = null)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            string sql = @"SELECT 1 FROM services WHERE name = @name";
            if (excludeServiceId != null) sql += " AND service_id <> @ex";
            sql += " LIMIT 1;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", name);
            if (excludeServiceId != null) cmd.Parameters.AddWithValue("@ex", excludeServiceId.Value);

            return cmd.ExecuteScalar() != null;
        }

        public void Insert(string name)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"INSERT INTO services (name) VALUES (@name);";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.ExecuteNonQuery();
        }

        public bool Update(int serviceId, string newName)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"UPDATE services SET name = @name WHERE service_id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", newName);
            cmd.Parameters.AddWithValue("@id", serviceId);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteCascade(int serviceId)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            using var tx = conn.BeginTransaction();
            try
            {
                using (var cmd = new MySqlCommand("DELETE FROM prices WHERE service_id = @id;", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", serviceId);
                    cmd.ExecuteNonQuery();
                }

                int affected;
                using (var cmd = new MySqlCommand("DELETE FROM services WHERE service_id = @id;", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", serviceId);
                    affected = cmd.ExecuteNonQuery();
                }

                tx.Commit();
                return affected > 0;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }

}

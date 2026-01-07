using KomunaliniuP.Common;
using KomunaliniuP.Data.Repository.IRepository;
using KomunaliniuP.Model;
using MySqlConnector;
using System.Data;


namespace KomunaliniuP.Data.Repository
{
    public class CommunityRep : ICommunityRep
    {
        public List<Community> GetAll() => GetAll(Sort.ComNameAsc);
        private readonly DbConnection _db;
        public CommunityRep(DbConnection db) => _db = db;

        public List<Community> GetAll(Sort sort)
        {
            var result = new List<Community>();

            using var conn = _db.CreateConnection();
            conn.Open();

            string orderBy = sort switch
            {
                Sort.ComNameAsc => "name ASC",
                Sort.ComNameDesc => "name DESC",
                Sort.ComIdAsc => "community_id ASC",
                Sort.ComIdDesc => "community_id DESC",
                _ => "name ASC"
            };

            string sql = $@"
                SELECT community_id, name, address
                FROM communities
                ORDER BY {orderBy};";

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                result.Add(new Community
                {
                    Id = reader.GetInt32("community_id"),
                    Name = reader.GetString("name"),
                    Address = reader.GetString("address")
                });
            }

            return result;
        }
        public List<Community> Search(string likeQuery)
        {
            var result = new List<Community>();

            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"
            SELECT community_id, name, address
            FROM communities
            WHERE name LIKE @q OR address LIKE @q
            ORDER BY name;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@q", likeQuery);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new Community
                {
                    Id = reader.GetInt32("community_id"),
                    Name = reader.GetString("name"),
                    Address = reader.GetString("address")
                });
            }
            return result;
        }

        public DataTable GetById(int communityId)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"
                SELECT community_id, name, address
                FROM communities
                WHERE community_id = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", communityId);

            using var ad = new MySqlDataAdapter(cmd);
            var table = new DataTable();
            ad.Fill(table);
            return table;
        }

        public bool ExistsNameAddress(string name, string address, int? excludeCommunityId = null)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            string sql = @"
                SELECT 1
                FROM communities
                WHERE name = @name AND address = @address";

            if (excludeCommunityId != null)
                sql += " AND community_id <> @excludeId";

            sql += " LIMIT 1;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@address", address);

            if (excludeCommunityId != null)
                cmd.Parameters.AddWithValue("@excludeId", excludeCommunityId.Value);

            return cmd.ExecuteScalar() != null;
        }

        public void Insert(string name, string address)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"
                INSERT INTO communities (name, address)
                VALUES (@name, @address);";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@address", address);
            cmd.ExecuteNonQuery();
        }

        public bool Update(int communityId, string newName, string newAddress)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"
                UPDATE communities
                SET name = @name, address = @address
                WHERE community_id = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", newName);
            cmd.Parameters.AddWithValue("@address", newAddress);
            cmd.Parameters.AddWithValue("@id", communityId);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteCascade(int communityId)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            using var tx = conn.BeginTransaction();

            try
            {

                using (var cmd = new MySqlCommand("DELETE FROM prices WHERE community_id = @id;", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", communityId);
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new MySqlCommand("DELETE FROM users WHERE community_id = @id;", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", communityId);
                    cmd.ExecuteNonQuery();
                }

                int affected;
                using (var cmd = new MySqlCommand("DELETE FROM communities WHERE community_id = @id;", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", communityId);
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

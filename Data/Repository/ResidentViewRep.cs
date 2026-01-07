using KomunaliniuP.Data.Repository.IRepository;
using MySqlConnector;
using System.Data;

namespace KomunaliniuP.Data.Repository
{
    public class ResidentViewRep : IResidentViewRep
    {
        private readonly DbConnection _db;

        public ResidentViewRep(DbConnection db) => _db = db;

        public DataTable GetForUser(int userId)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"
                SELECT
                    c.name AS community_name,
                    s.name AS service_name,
                    p.price AS community_price,
                    ROUND(p.price / NULLIF(cnt.residents, 0), 2) AS price_per_resident
                FROM users u
                JOIN communities c ON c.community_id = u.community_id
                JOIN prices p ON p.community_id = u.community_id
                JOIN services s ON s.service_id = p.service_id
                JOIN (
                    SELECT community_id, COUNT(*) AS residents
                    FROM users
                    GROUP BY community_id
                ) cnt ON cnt.community_id = u.community_id
                WHERE u.user_id = @userId
                ORDER BY s.name ASC;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@userId", userId);

            using var adapter = new MySqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }
}

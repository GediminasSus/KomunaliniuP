using KomunaliniuP.Common;
using KomunaliniuP.Data.Repository.IRepository;
using MySqlConnector;
using System.Data;

namespace KomunaliniuP.Data.Repository
{
    public class ManViewRep : IManViewRep
    {
        private readonly DbConnection _db;

        public ManViewRep(DbConnection db) => _db = db;

        public DataTable GetAll() => GetAll(Sort.ManComNameAsc);

        public DataTable GetAll(Sort sort)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            string orderBy = sort switch
            {
                Sort.ManComNameAsc => "community_name ASC",
                Sort.ManComNameDesc => "community_name DESC",
                Sort.ManComIdAsc => "community_id ASC",
                Sort.ManComIdDesc => "community_id DESC",
                _ => "community_name ASC"
            };

            string sql = $@"
                SELECT community_id, community_name, service_id, service_name, price, updated_at
                FROM v_manager_prices
                ORDER BY {orderBy};";

            using var cmd = new MySqlCommand(sql, conn);
            using var adapter = new MySqlDataAdapter(cmd);

            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public DataTable Search(string likeQuery)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"
                SELECT community_id, community_name, service_id, service_name, price, updated_at
                FROM v_manager_prices
                WHERE
                    community_name LIKE @q
                    OR service_name LIKE @q
                    OR CAST(community_id AS CHAR) LIKE @q
                    OR CAST(service_id AS CHAR) LIKE @q
                    OR CAST(price AS CHAR) LIKE @q
                ORDER BY community_name ASC, service_name ASC;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@q", likeQuery);

            using var adapter = new MySqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }
}

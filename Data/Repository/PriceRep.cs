using KomunaliniuP.Data.Repository.IRepository;
using MySqlConnector;
using System.Data;

namespace KomunaliniuP.Data.Repository
{
    public class PriceRep : IPriceRep
    {
        private readonly DbConnection _db;
        public PriceRep(DbConnection db) => _db = db;

        public DataTable GetCommunityById(int communityId)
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

        public DataTable GetPrice(int communityId, int serviceId)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"
                SELECT price_id, community_id, service_id, price
                FROM prices
                WHERE community_id = @cid AND service_id = @sid;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@cid", communityId);
            cmd.Parameters.AddWithValue("@sid", serviceId);

            using var ad = new MySqlDataAdapter(cmd);
            var table = new DataTable();
            ad.Fill(table);
            return table;
        }

        public bool PriceExists(int communityId, int serviceId)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"SELECT 1 FROM prices WHERE community_id=@cid AND service_id=@sid LIMIT 1;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@cid", communityId);
            cmd.Parameters.AddWithValue("@sid", serviceId);

            return cmd.ExecuteScalar() != null;
        }

        public void InsertPrice(int communityId, int serviceId, decimal price)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"
                INSERT INTO prices (community_id, service_id, price)
                VALUES (@cid, @sid, @price);";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@cid", communityId);
            cmd.Parameters.AddWithValue("@sid", serviceId);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.ExecuteNonQuery();
        }

        public bool UpdatePrice(int communityId, int serviceId, decimal price)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"
                UPDATE prices
                SET price = @price
                WHERE community_id=@cid AND service_id=@sid;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@cid", communityId);
            cmd.Parameters.AddWithValue("@sid", serviceId);
            cmd.Parameters.AddWithValue("@price", price);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeletePrice(int communityId, int serviceId)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string sql = @"DELETE FROM prices WHERE community_id=@cid AND service_id=@sid;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@cid", communityId);
            cmd.Parameters.AddWithValue("@sid", serviceId);

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}

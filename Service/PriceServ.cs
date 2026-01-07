using KomunaliniuP.Common;
using KomunaliniuP.Data.Repository.IRepository;
using System.Data;

namespace KomunaliniuP.Service
{
    public class PriceServ
    {
        private readonly IPriceRep _repo;
        public PriceServ(IPriceRep repo) => _repo = repo;

        public DataTable GetCommunityById(int id)
        {
            try { return _repo.GetCommunityById(id); }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }

        public decimal? GetPrice(int communityId, int serviceId)
        {
            try
            {
                var table = _repo.GetPrice(communityId, serviceId);
                if (table.Rows.Count == 0) return null;
                return System.Convert.ToDecimal(table.Rows[0]["price"]);
            }
            catch
            {
                throw new AppException(ErrorCode.DatabaseError);
            }
        }

        public void AddPrice(int communityId, int serviceId, decimal price)
        {
            if (price <= 0) throw new AppException(ErrorCode.ValidationError);

            try
            {
                if (_repo.PriceExists(communityId, serviceId))
                    throw new AppException(ErrorCode.ValidationError); 

                _repo.InsertPrice(communityId, serviceId, price);
            }
            catch (AppException) { throw; }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }

        public void UpdatePrice(int communityId, int serviceId, decimal price)
        {
            if (price <= 0) throw new AppException(ErrorCode.ValidationError);

            try
            {
                if (!_repo.PriceExists(communityId, serviceId))
                    throw new AppException(ErrorCode.ValidationError); 

                bool ok = _repo.UpdatePrice(communityId, serviceId, price);
                if (!ok) throw new AppException(ErrorCode.DatabaseError);
            }
            catch (AppException) { throw; }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }

        public void DeletePrice(int communityId, int serviceId)
        {
            try
            {
                if (!_repo.PriceExists(communityId, serviceId))
                    throw new AppException(ErrorCode.ValidationError);

                bool ok = _repo.DeletePrice(communityId, serviceId);
                if (!ok) throw new AppException(ErrorCode.DatabaseError);
            }
            catch (AppException) { throw; }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }
    }
}

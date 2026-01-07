using KomunaliniuP.Common;
using KomunaliniuP.Data.Repository.IRepository;
using System.Data;

namespace KomunaliniuP.Service
{
    public class ResidentViewServ
    {
        private readonly IResidentViewRep _repo;

        public ResidentViewServ(IResidentViewRep repo)
        {
            _repo = repo;
        }

        public DataTable GetForUser(int userId)
        {
            try { return _repo.GetForUser(userId); }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }
    }
}

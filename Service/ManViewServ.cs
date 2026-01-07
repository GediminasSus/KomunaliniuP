using KomunaliniuP.Common;
using KomunaliniuP.Data.Repository.IRepository;
using System.Data;

namespace KomunaliniuP.Service
{
    public class ManViewServ
    {
        private readonly IManViewRep _repo;

        public ManViewServ(IManViewRep repo)
        {
            _repo = repo;
        }

        public DataTable GetAll()
        {
            try { return _repo.GetAll(); }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }

        public DataTable GetAll(Sort sort)
        {
            try { return _repo.GetAll(sort); }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }
        public DataTable Search(string likeQuery)
        {
            try { return _repo.Search(likeQuery); }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }
    }
}

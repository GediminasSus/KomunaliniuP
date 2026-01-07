using KomunaliniuP.Common;
using KomunaliniuP.Data.Repository.IRepository;
using KomunaliniuP.Model;
using System.Data;

namespace KomunaliniuP.Service
{
    public class CommunityServ
    {
        private readonly ICommunityRep _repo;
        public CommunityServ(ICommunityRep repo)
        {
            _repo = repo;
        }

        public List<Community> GetAll(Sort sort)
        {
            try { return _repo.GetAll(sort); }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }
        public List<Community> GetAll()
        {
            try { return _repo.GetAll(); }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }
        public List<Community> Search(string likeQuery)
        {
            try { return _repo.Search(likeQuery); }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }
        public DataTable GetById(int id)
        {
            try { return _repo.GetById(id); }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }

        public void Create(string name, string address)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(address))
                throw new AppException(ErrorCode.ValidationError);

            try
            {
                if (_repo.ExistsNameAddress(name.Trim(), address.Trim(), null))
                    throw new AppException(ErrorCode.ValidationError);

                _repo.Insert(name.Trim(), address.Trim());
            }
            catch (AppException) { throw; }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }

        public void Update(int id, string newName, string newAddress)
        {
            if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newAddress))
                throw new AppException(ErrorCode.ValidationError);

            try
            {
                if (_repo.ExistsNameAddress(newName.Trim(), newAddress.Trim(), id))
                    throw new AppException(ErrorCode.ValidationError);

                bool ok = _repo.Update(id, newName.Trim(), newAddress.Trim());
                if (!ok) throw new AppException(ErrorCode.ValidationError); 
            }
            catch (AppException) { throw; }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }

        public void DeleteCascade(int id)
        {
            try
            {
                bool ok = _repo.DeleteCascade(id);
                if (!ok) throw new AppException(ErrorCode.ValidationError);
            }
            catch (AppException) { throw; }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }
    }
}
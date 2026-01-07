using KomunaliniuP.Common;
using KomunaliniuP.Data.Repository.IRepository;
using KomunaliniuP.Model;
using System.Data;

namespace KomunaliniuP.Service
{
    public class UtilityServ
    {
        private readonly IUtilityRep _repo;

        public UtilityServ(IUtilityRep repo)
        {
            _repo = repo;
        }

        public List<UtilityService> GetAll()
        {
            try
            {
                return _repo.GetAll();
            }
            catch
            {
                throw new AppException(ErrorCode.DatabaseError);
            }
        }
        public List<UtilityService> GetAll(Sort sort)
        {
            try { return _repo.GetAll(sort); }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }
        public List<UtilityService> Search(string likeQuery)
        {
            try { return _repo.Search(likeQuery); }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }
        public DataTable GetById(int id)
        {
            try { return _repo.GetById(id); }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }

        public void Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new AppException(ErrorCode.ValidationError);

            name = name.Trim();

            try
            {
                if (_repo.ExistsName(name, null))
                    throw new AppException(ErrorCode.ValidationError);

                _repo.Insert(name);
            }
            catch (AppException) { throw; }
            catch { throw new AppException(ErrorCode.DatabaseError); }
        }

        public void Update(int id, string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new AppException(ErrorCode.ValidationError);

            newName = newName.Trim();

            try
            {
                if (_repo.ExistsName(newName, id))
                    throw new AppException(ErrorCode.ValidationError);

                bool ok = _repo.Update(id, newName);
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

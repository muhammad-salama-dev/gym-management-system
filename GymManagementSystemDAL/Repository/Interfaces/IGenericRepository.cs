using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystemDAL.Entites;

namespace GymManagementSystemDAL.Repository.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        //  GetById
        TEntity? GetById(int Id);
        
        // GetAll
        IEnumerable<TEntity> GetAll(Func<TEntity , bool>? condition = null);

        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
    }
}

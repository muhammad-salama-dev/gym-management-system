using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystemDAL.Data.Context;
using GymManagementSystemDAL.Entites;
using GymManagementSystemDAL.Repository.Interfaces;

namespace GymManagementSystemDAL.Repository.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Dictionary<Type, object> _repositiores = new Dictionary<Type, object>();
        private readonly GymSystemDbContext _dbContext;

        public UnitOfWork(GymSystemDbContext dbContext , ISessionRepositry sessionRepositry, IMembershipRepository membershipRepository, IBookingRepository bookingRepository)
        {
            _dbContext = dbContext;
            SessionRepositry = sessionRepositry;
            MembershipRepository = membershipRepository;
            BookingRepository = bookingRepository;
        }

        public ISessionRepositry SessionRepositry { get; }
        public IMembershipRepository MembershipRepository { get; }

        public IBookingRepository BookingRepository { get; }


        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            var EntityType = typeof(TEntity);
            if (_repositiores.TryGetValue(EntityType, out var Repo))
                return (IGenericRepository<TEntity>) Repo;

            var NewRepo = new GenaricRepository<TEntity>(_dbContext);
            _repositiores[EntityType] = NewRepo;
            return NewRepo;
        }

        public int SaveChanges()
        {
            return _dbContext.SaveChanges();
        }
    }
}

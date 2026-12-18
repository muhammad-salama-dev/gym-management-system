using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystemDAL.Entites;

namespace GymManagementSystemDAL.Repository.Interfaces
{
    public interface IUnitOfWork
    {
        IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new();
        int SaveChanges();

        public ISessionRepositry SessionRepositry { get; }
        IMembershipRepository MembershipRepository { get; }
        IBookingRepository BookingRepository { get; }


    }
}

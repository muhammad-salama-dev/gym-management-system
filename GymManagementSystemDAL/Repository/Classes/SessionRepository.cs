using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystemDAL.Data.Context;
using GymManagementSystemDAL.Entites;
using GymManagementSystemDAL.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemDAL.Repository.Classes
{
    public class SessionRepository : GenaricRepository<Session> , ISessionRepositry
    {
        private readonly GymSystemDbContext _dbContext;

        public SessionRepository(GymSystemDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public IEnumerable<Session> GetAllSessionWithTrainerAndCategory()
        {
            return _dbContext.Sessions.Include(X => X.SessionTrainer)
                                      .Include(X => X.SessionCategory)
                                      .ToList();
        }

        public int GetCountOfBookedSlots(int sessionId)
        {
            return _dbContext.MemberSessions.Count(X => X.SessionId == sessionId);
        }

        public Session? GetSessionWithTrainerAndCategory(int sessionId)
        {
            return _dbContext.Sessions
                             .Include(X => X.SessionTrainer)
                             .Include(X => X.SessionCategory)
                             .FirstOrDefault(X => X.Id == sessionId);
        }
    }
}

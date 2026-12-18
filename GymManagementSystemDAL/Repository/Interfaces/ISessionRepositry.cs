using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystemDAL.Entites;

namespace GymManagementSystemDAL.Repository.Interfaces
{
    public interface ISessionRepositry : IGenericRepository<Session>
    {
        IEnumerable<Session> GetAllSessionWithTrainerAndCategory();
        int GetCountOfBookedSlots(int session);
        Session? GetSessionWithTrainerAndCategory(int sessionId);

    }
}

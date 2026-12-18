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
    public class BookingRepository : GenaricRepository<MemberSession>, IBookingRepository
    {
        private readonly GymSystemDbContext _context;

        public BookingRepository(GymSystemDbContext context) : base(context)
        {
            _context = context;
        }


        public IEnumerable<MemberSession> GetSessionById(int sessionId)
        {
            return _context.MemberSessions.Where(ms => ms.SessionId == sessionId).Include(ms => ms.Member).ToList();
        }

        public MemberSession? GetBookingByMemberAndSession(int memberId, int sessionId)
        {
            var booking = _context.MemberSessions
                                  .FirstOrDefault(ms => ms.MemberId == memberId && ms.SessionId == sessionId);
            return booking;
        }
    }
}

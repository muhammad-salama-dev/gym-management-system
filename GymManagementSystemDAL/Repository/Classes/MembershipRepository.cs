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
    public class MembershipRepository : GenaricRepository<MemberShip>, IMembershipRepository
    {
        private readonly GymSystemDbContext _context;

        public MembershipRepository(GymSystemDbContext context) : base(context)
        {
            _context = context;
        }
        public IEnumerable<MemberShip> GetAllMembershipWithMemberAndPlans(Func<MemberShip, bool>? filler = null)
        {
            var memberships = _context.MemberShips.Include(m => m.Member).Include(m => m.Plan)
                                                .Where(filler ?? (_ => true));
            return memberships;
        }

        public MemberShip? GetFirstOrDefault(Func<MemberShip, bool>? filler = null)
        {
            var membership = _context.MemberShips.FirstOrDefault(filler ?? (_ => true));
            return membership;
        }

    }
}

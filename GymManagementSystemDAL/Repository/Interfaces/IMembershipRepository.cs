using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystemDAL.Entites;

namespace GymManagementSystemDAL.Repository.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<MemberShip>
    {
        IEnumerable<MemberShip> GetAllMembershipWithMemberAndPlans(Func<MemberShip, bool>? filler = null);
        MemberShip? GetFirstOrDefault(Func<MemberShip, bool>? filler = null);

    }
}

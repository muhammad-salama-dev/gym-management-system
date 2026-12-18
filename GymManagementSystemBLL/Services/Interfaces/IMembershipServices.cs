using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystemBLL.ViewModels.MembershipsViewModel;

namespace GymManagementSystemBLL.Services.Interfaces
{
    public interface IMembershipServices
    {
        IEnumerable<MembershipViewModel> GetAllMemberShips();
        IEnumerable<PlanForSelectListViewModel> GetPlanForDropDown();
        IEnumerable<MemberForSelectListViewModel> GetMemberForDropDown();
        bool CreateMembership(CreateMembershipViewModel model);
        bool DeleteMembership(int memberId);
    }
}

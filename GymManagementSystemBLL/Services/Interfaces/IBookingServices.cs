using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystemBLL.ViewModels.BookingViewModels;
using GymManagementSystemBLL.ViewModels.MembershipsViewModel;
using GymManagementSystemBLL.ViewModels.SessionsViewModel;

namespace GymManagementSystemBLL.Services.Interfaces
{
    public interface IBookingServices
    {
        IEnumerable<SessionViewModel> GetAllSessionsWithTrainerAndCategory();
        IEnumerable<MemberForSessionViewModel> GetAllMembersSession(int id);
        public bool CreateBooking(CreateBookingViewModel model);
        IEnumerable<MemberForSelectListViewModel> GetMemberForDropDown(int id);
        bool DeleteBooking(int memberId, int sessionId);
        bool Attended(int memberId, int sessionId);

    }
}

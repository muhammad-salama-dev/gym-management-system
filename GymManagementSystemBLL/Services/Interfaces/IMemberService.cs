using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystemBLL.ViewModels;
using GymManagementSystemDAL.Entites;

namespace GymManagementSystemBLL.Services.Interfaces
{
    public interface IMemberService
    {
        IEnumerable<MemberViewModel> GetAllMembers();
        bool CreateMembers(CreateMemberViewModel createdMember);
        MemberViewModel? GetMemberDetails(int MemberId);
        HealthViewModel? GetMemberHealthRecordDetails(int MemberId);
        MemberToUpdateViewModel? MemberToUpdate(int MemberId);
        bool UpdateMemberDetails(int id , MemberToUpdateViewModel updateMember);
        bool RemoveMember(int MemberId);
    }
}

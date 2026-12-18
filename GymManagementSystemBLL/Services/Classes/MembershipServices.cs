using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using GymManagementSystemBLL.Services.Interfaces;
using GymManagementSystemBLL.ViewModels.MembershipsViewModel;
using GymManagementSystemDAL.Entites;
using GymManagementSystemDAL.Repository.Interfaces;

namespace GymManagementSystemBLL.Services.Classes
{
    public class MembershipServices : IMembershipServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MembershipServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public IEnumerable<MembershipViewModel> GetAllMemberShips()
        {
            var memberships = _unitOfWork.MembershipRepository.GetAllMembershipWithMemberAndPlans(m => m.Status.ToLower() == "active");
            var membershipVms = _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
            return membershipVms;
        }
        public bool CreateMembership(CreateMembershipViewModel model)
        {
            if (!IsMemberExits(model.MemberId) || !IsPlanExits(model.PlanId) || HasAcitveMembership(model.MemberId))
                return false;
            var membership = _unitOfWork.MembershipRepository;
            var membershipToCreate = _mapper.Map<MemberShip>(model);
            var plan = _unitOfWork.GetRepository<Plan>().GetById(model.PlanId);
            membershipToCreate.EndDate = DateTime.UtcNow.AddDays(plan!.DurationDays);
            membership.Add(membershipToCreate);
            return _unitOfWork.SaveChanges() > 0;
        }



        #region Helper Method
        private bool IsMemberExits(int memberId)
            => _unitOfWork.GetRepository<Member>().GetById(memberId) is not null;
        private bool IsPlanExits(int planId)
            => _unitOfWork.GetRepository<Plan>().GetById(planId) is not null;
        private bool HasAcitveMembership(int memberId)
            => _unitOfWork.MembershipRepository.GetAllMembershipWithMemberAndPlans(m => m.Status.ToLower() == "active" && m.MemberId == memberId).Any();

        public IEnumerable<PlanForSelectListViewModel> GetPlanForDropDown()
        {
            var plans = _unitOfWork.GetRepository<Plan>().GetAll(p => p.IsActive);
            var planSelectList = _mapper.Map<IEnumerable<PlanForSelectListViewModel>>(plans);
            return planSelectList;
        }

        public IEnumerable<MemberForSelectListViewModel> GetMemberForDropDown()
        {
            var members = _unitOfWork.GetRepository<Member>().GetAll();
            var memberSelectList = _mapper.Map<IEnumerable<MemberForSelectListViewModel>>(members);
            return memberSelectList;
        }

        public bool DeleteMembership(int memberId)
        {
            var membershipRepo = _unitOfWork.MembershipRepository;
            var membershipToDelete = membershipRepo.GetFirstOrDefault(m => m.MemberId == memberId && m.Status.ToLower() == "active");
            if (membershipToDelete is null)
                return false;
            membershipRepo.Delete(membershipToDelete);
            return _unitOfWork.SaveChanges() > 0;
        }
        #endregion

    }
}

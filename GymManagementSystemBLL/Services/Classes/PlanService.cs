using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystemBLL.Services.Interfaces;
using GymManagementSystemBLL.ViewModels.PlanViewModel;
using GymManagementSystemDAL.Entites;
using GymManagementSystemDAL.Repository.Interfaces;

namespace GymManagementSystemBLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PlanService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var Plans = _unitOfWork.GetRepository<Plan>().GetAll();

            if (Plans is null || !Plans.Any()) return [];

            return Plans.Select(X => new PlanViewModel
            {
                Id = X.Id,
                Name = X.Name,
                Description = X.Description,
                DurationDays = X.DurationDays,
                Price = X.Price,
                IsActive = X.IsActive
            });
        }
        public PlanViewModel GetPlanById(int Id)
        {
            var Plan = _unitOfWork.GetRepository<Plan>().GetById(Id);
            if (Plan is null) return null;
            return new PlanViewModel
            {
                Id = Plan.Id,
                Name = Plan.Name,
                Description = Plan.Description,
                DurationDays = Plan.DurationDays,
                Price = Plan.Price,
                IsActive = Plan.IsActive
            };
        }
        public UpdatePlanViewModel GetPlanToUpdate(int PlanId)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
            if (plan is null || plan.IsActive == false || HasActiveMembership(PlanId)) return null;

            return new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
        }
        public bool TogglePlanStatus(int PlanId)
        {
            var Repo = _unitOfWork.GetRepository<Plan>();

            var plan = Repo.GetById(PlanId);

            if (plan is null || HasActiveMembership(PlanId)) return false;

            plan.IsActive = plan.IsActive == true ? false : true;

            //if(plan.IsActive)
            //    plan.IsActive = false;
            //else
            //    plan.IsActive = true;

            plan.UpdatedAt = DateTime.Now;
            try
            {
                Repo.Update(plan);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception)
            {

                return false;
            }
        }
        public bool UpdatePlan(int PlanId, UpdatePlanViewModel updatePlan)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
            if (plan is null || HasActiveMembership(PlanId)) return false;

            try
            {
                // Tuples (C# New Feature)
                (plan.Description, plan.DurationDays, plan.Price, plan.UpdatedAt) =
                    (updatePlan.Description, updatePlan.DurationDays, updatePlan.Price, DateTime.UtcNow);

                _unitOfWork.GetRepository<Plan>().Update(plan);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception)
            {

                return false;
            }

        }

        #region Helper Methods

        private bool HasActiveMembership (int planId)
        {
            var ActiveMembership = _unitOfWork.GetRepository<MemberShip>()
                .GetAll(X => X.PlanId == planId && X.Status == "Active");
            return ActiveMembership.Any();
        }

        #endregion
    }
}

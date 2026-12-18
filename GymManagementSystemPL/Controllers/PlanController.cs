using GymManagementSystemBLL.Services.Interfaces;
using GymManagementSystemBLL.ViewModels.PlanViewModel;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemPL.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        #region Get All Plans

        public IActionResult Index()
        {
            var Plans = _planService.GetAllPlans();
            return View(Plans);
        }

        #endregion

        #region Get Plan Details

        public ActionResult Details(int id)
        {
            if(id == 0)
            {
                TempData["ErrorMessage"] = "Id Cannot 0 or Negative Number !";
                return RedirectToAction("Index");
            }
            var plan = _planService.GetPlanById(id);
            if(plan == null)
            {
                TempData["ErrorMessage"] = "Plan Not Found !";
                return RedirectToAction("Index");
            }
            return View(plan);
        }

        #endregion

        #region Edit Plan

        public ActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Cannot 0 or Negative Number !";
                return RedirectToAction("Index");
            }
            var plan = _planService.GetPlanToUpdate(id);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan Not Found !";
                return RedirectToAction("Index");
            }
            return View(plan);
        }

        [HttpPost]
        public ActionResult Edit([FromRoute] int id , UpdatePlanViewModel UpdatedPlan)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("WrongData", "Check Data Again !");
                return View(UpdatedPlan);
            }
            var Result = _planService.UpdatePlan(id, UpdatedPlan);
            if (!Result)
            {
                TempData["ErrorMessage"] = "Faild To Update Plan !";
                return RedirectToAction("Index");
            }
            TempData["SuccessMessage"] = "Plan Updated Successfully !";
            return RedirectToAction("Index");
        }

        #endregion

        #region Toggle Stutes - Soft Delete

        [HttpPost]
        public ActionResult Activate(int id)
        {
            var Result = _planService.TogglePlanStatus(id);
            if (Result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed Successfully !";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Faild To Change Plan Status !";
                return RedirectToAction("Index");
            }

        }

        #endregion
    }
}

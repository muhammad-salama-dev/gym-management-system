using GymManagementSystemBLL.Services.Interfaces;
using GymManagementSystemBLL.ViewModels.MembershipsViewModel;
using GymManagementSystemDAL.Entites;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystemPL.Controllers
{
    public class MembershipController(IMembershipServices _membershipServices) : Controller
    {
        public IActionResult Index()
        {
            var memberships = _membershipServices.GetAllMemberShips();
            return View(memberships);
        }

        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateMembershipViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = _membershipServices.CreateMembership(model);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership created successfully";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["ErrorMessage"] = "Membership cannot be created ";
                    return RedirectToAction(nameof(Index));
                }
            }
            TempData["ErrorMessage"] = "Membership cannot be created,Check your data ";
            LoadDropdowns();
            return View(model);
        }

        public IActionResult Cancel(int id)
        {
            var result = _membershipServices.DeleteMembership(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership deleted successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Membership cannot be deleted ";
                return RedirectToAction(nameof(Index));
            }
        }


        #region Helper Method
        public void LoadDropdowns()
        {
            var members = _membershipServices.GetMemberForDropDown();
            var plans = _membershipServices.GetPlanForDropDown();
            ViewBag.Members = new SelectList(members, "Id", "Name");
            ViewBag.Plans = new SelectList(plans, "Id", "Name");
        }
        #endregion

    }
}

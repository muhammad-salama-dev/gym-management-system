using GymManagementSystemBLL.Services.Classes;
using GymManagementSystemBLL.Services.Interfaces;
using GymManagementSystemBLL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemPL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]

    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        
        #region Get All Trainers

        public IActionResult Index()
        {
            var trainers = _trainerService.GetAllTrainer();
            return View(trainers);
        }

        #endregion

        #region Get Trainer Details

        public ActionResult TrainerDetail(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Cannot Be 0 or Negative Number !";
                return RedirectToAction(nameof(Index));
            }

            var trainerDetails = _trainerService.GetTrainerDetails(id);
            if (trainerDetails == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found !";
                return RedirectToAction(nameof(Index));
            }
            return View(trainerDetails);
        }

        #endregion

        #region Create New Trainer

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreateTrainer(CreateTrainerViewModel CreatedTrainer)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data And Missing Fields !");
                return View(nameof(Create), CreatedTrainer);
            }

            bool Result = _trainerService.CreateTrainer(CreatedTrainer);
            if (Result)
            {
                TempData["SuccessMessage"] = "Trainer Created Successfully !";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Create Trainer !";
            }

            return RedirectToAction(nameof(Index));

        }

        #endregion

        #region Edit Member

        public ActionResult TrainerEdit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Cannot Be 0 or Negative Number !";
                return RedirectToAction(nameof(Index));
            }
            var Trainer = _trainerService.GetTrainerToUpdate(id);
            if (Trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found !";
                return RedirectToAction(nameof(Index));
            }
            return View(Trainer);
        }

        [HttpPost]
        public ActionResult TrainerEdit(int id, TrainerToUpdateViewModel trainerToUpdate)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data And Missing Fields !");
                return View(trainerToUpdate);
            }

            var Result = _trainerService.UpdateTrainerDetails(id, trainerToUpdate);
            if (Result)
            {
                TempData["SuccessMessage"] = "Trainer Updated Successfully !";
            }
            else
            {
                TempData["ErrorMessage"] = "Faild To Update Trainer !";
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Delete Member

        public ActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Cannot Be 0 or Negative Number !";
                return RedirectToAction(nameof(Index));
            }

            var Trainer = _trainerService.GetTrainerDetails(id);
            if (Trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found !";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.TrainerId = id;
            ViewBag.TrainerName = Trainer.Name;
            return View();
        }

        public ActionResult DeleteConfirmed([FromForm] int id)
        {
            var Result = _trainerService.RemoveTrainer(id);
            if (Result)
            {
                TempData["SuccessMessage"] = "Trainer Deleted Successfully !";
            }
            else
            {
                TempData["ErrorMessage"] = "Faild To Delete Trainer !";
            }
            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}

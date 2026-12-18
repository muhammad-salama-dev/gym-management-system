using GymManagementSystemBLL.Services.Interfaces;
using GymManagementSystemBLL.ViewModels.SessionsViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystemPL.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        #region Get All Sessions

        public IActionResult Index()
        {
            var Sessions = _sessionService.GetAllSessions();
            return View(Sessions);
        }

        #endregion

        #region Get Session Details

        public ActionResult Details(int id)
        {
            if(id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Session Id";
                return RedirectToAction("Index");
            }
            var session = _sessionService.GetSessionById(id);
            if(session == null)
            {
                TempData["ErrorMessage"] = "Session Not Found !";
                return RedirectToAction("Index");
            }
            return View(session);
        }

        #endregion

        #region Create Session

        public ActionResult Create()
        {
            LoadDropDownsForCategory();
            LoadDropDownsForTrainer();
            return View();
        }

        [HttpPost]
        public ActionResult Create(CreateSessionViewModel CreatedSession)
        {
            if (!ModelState.IsValid)
            {
                LoadDropDownsForCategory();
                LoadDropDownsForTrainer();
                return View (CreatedSession);
            }

            var Result = _sessionService.CreateSession(CreatedSession);
            if (!Result)
            {
                TempData["ErrorMessage"] = "Faild to Create Session";
                LoadDropDownsForCategory();
                LoadDropDownsForTrainer();
                return View(CreatedSession);
            }
            else
            {
                TempData["SuccessMessage"] = "Session Created Successfully";
                LoadDropDownsForCategory();
                LoadDropDownsForTrainer();
                return RedirectToAction("Index");
            }
        }

        #endregion

        #region Edit Session

        public ActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Session Id";
                return RedirectToAction("Index");
            }
            var session = _sessionService.GetSessionToUpdate(id);
            if (session == null)
            {
                TempData["ErrorMessage"] = "Session Cannot Be Edit !";
                return RedirectToAction("Index");
            }
            LoadDropDownsForTrainer();
            return View(session);
        }

        [HttpPost]
        public ActionResult Edit([FromRoute] int id , UpdateSessionViewModel UpdateSession)
        {
            if(!ModelState.IsValid)
            {
                LoadDropDownsForTrainer();
                return View(UpdateSession);
            }
            var Result = _sessionService.UpdateSession(UpdateSession, id);
            if(Result)
            {
                TempData["SuccessMessage"] = "Session Updated Successfully";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Faild To Update Session !";
                LoadDropDownsForTrainer();
                return View(UpdateSession);
            }
        }

        #endregion

        #region Delete Session

        public ActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Session Id";
                return RedirectToAction("Index");
            }
            var session = _sessionService.GetSessionById(id);
            if (session == null)
            {
                TempData["ErrorMessage"] = "Session Not Found !";
                return RedirectToAction("Index");
            }
            ViewBag.SessionId = id;
            return View(session);
        }

        [HttpPost]
        public ActionResult DeleteConfirmed(int id)
        {
            var Result = _sessionService.RemoveSession(id);
            if (Result)
            {
                TempData["SuccessMessage"] = "Session Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Faild to Delete Session";
            }
            return RedirectToAction("Index");
        }

        #endregion

        #region Helper Methods
        private void LoadDropDownsForTrainer()
        {
            var Trainers = _sessionService.GetTrainerForSessions();
            ViewBag.Trainers = new SelectList(Trainers, "Id", "Name");
        }
        private void LoadDropDownsForCategory()
        {
            var Categories = _sessionService.GetCategoryForSessions();
            ViewBag.Categories = new SelectList(Categories, "Id", "Name");
        }

        #endregion

    }
}

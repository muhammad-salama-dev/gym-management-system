using ClosedXML.Excel;
using GymManagementSystemBLL.Services.Classes;
using GymManagementSystemBLL.Services.Interfaces;
using GymManagementSystemBLL.ViewModels.BookingViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystemPL.Controllers
{
    public class BookingController(IBookingServices _bookingServices) : Controller
    {
        public IActionResult Index()
        {
            var sessions = _bookingServices.GetAllSessionsWithTrainerAndCategory();
            return View(sessions);
        }

        public IActionResult GetMembersForUpcomingSession(int id)
        {
            var members = _bookingServices.GetAllMembersSession(id);
            return View(members);
        }
        public IActionResult GetMembersForOngoingSession(int id)
        {
            var members = _bookingServices.GetAllMembersSession(id);
            return View(members);
        }

        public IActionResult Create(int id)
        {
            var members = _bookingServices.GetMemberForDropDown(id);
            var membersSelectList = new SelectList(members, "Id", "Name");
            ViewBag.Members = membersSelectList;
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateBookingViewModel model)
        {
            var result = _bookingServices.CreateBooking(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Booking created successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to create booking.";
            }
            return RedirectToAction(nameof(GetMembersForUpcomingSession), new { id = model.SessionId });
        }

        public IActionResult Cancel(int memberId, int sessionId)
        {
            var result = _bookingServices.DeleteBooking(memberId, sessionId);
            if (result)
            {
                TempData["SuccessMessage"] = "Booking deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete booking.";
            }
            return RedirectToAction(nameof(GetMembersForUpcomingSession), new { id = sessionId });
        }

        [HttpPost]
        public IActionResult Attended(int memberId, int sessionId)
        {
            var result = _bookingServices.Attended(memberId, sessionId);
            if (result)
            {
                TempData["SuccessMessage"] = "Member marked as attended successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to mark member as attended.";
            }
            return RedirectToAction(nameof(GetMembersForOngoingSession), new { id = sessionId });
        }

        public IActionResult ExportAttendanceToExcel(int sessionId)
        {
            var attendanceList = _bookingServices.GetAllMembersSession(sessionId);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Attendance");

                worksheet.Cell(1, 1).Value = "Member ID";
                worksheet.Cell(1, 2).Value = "Member Name";
                worksheet.Cell(1, 3).Value = "Session ID";
                worksheet.Cell(1, 4).Value = "Attended";

                int row = 2;

                foreach (var item in attendanceList)
                {
                    worksheet.Cell(row, 1).Value = item.MemberId;
                    worksheet.Cell(row, 2).Value = item.MemberName;
                    worksheet.Cell(row, 3).Value = sessionId;
                    worksheet.Cell(row, 4).Value = item.IsAttended ? "Yes" : "No";
                    row++;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"Attendance_Session_{sessionId}.xlsx");
                }
            }
        }
    }
}

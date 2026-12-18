using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using GymManagementSystemBLL.Services.Interfaces;
using GymManagementSystemBLL.ViewModels.BookingViewModels;
using GymManagementSystemBLL.ViewModels.MembershipsViewModel;
using GymManagementSystemBLL.ViewModels.SessionsViewModel;
using GymManagementSystemDAL.Entites;
using GymManagementSystemDAL.Repository.Interfaces;

namespace GymManagementSystemBLL.Services.Classes
{
    public class BookingServices : IBookingServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BookingServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public bool CreateBooking(CreateBookingViewModel model)
        {
            var session = _unitOfWork.SessionRepositry.GetById(model.SessionId);
            if (session is null || session.StartDate <= DateTime.UtcNow)
                return false;
            var membershipRepo = _unitOfWork.MembershipRepository;
            var activeMembership = membershipRepo.GetFirstOrDefault(m => m.MemberId == model.MemberId && m.Status.ToLower() == "active");
            if (activeMembership is null)
                return false;
            var sessionRepo = _unitOfWork.SessionRepositry;
            var bookedSlots = sessionRepo.GetCountOfBookedSlots(model.SessionId);
            var availableSlots = session.Capacity - bookedSlots;
            if (availableSlots == 0)
                return false;
            var booking = _mapper.Map<MemberSession>(model);
            booking.IsAttended = false;
            _unitOfWork.BookingRepository.Add(booking);
            return _unitOfWork.SaveChanges() > 0;
        }

        public IEnumerable<MemberForSelectListViewModel> GetMemberForDropDown(int id)
        {
            var bookingRepo = _unitOfWork.BookingRepository;
            var bookedMemberIds = bookingRepo.GetAll(s => s.SessionId == id)
                                           .Select(ms => ms.MemberId).ToList();

            var membershipRepo = _unitOfWork.MembershipRepository;
            var activeMembersIds = membershipRepo.GetAll(m => m.Status.ToLower() == "active")
                                                .Select(m => m.MemberId).ToList();

            var membersAvailableToBook = _unitOfWork.GetRepository<Member>().GetAll(m => activeMembersIds.Contains(m.Id) && !bookedMemberIds.Contains(m.Id));

            var memberSelectList = _mapper.Map<IEnumerable<MemberForSelectListViewModel>>(membersAvailableToBook);
            return memberSelectList;
        }
        public IEnumerable<MemberForSessionViewModel> GetAllMembersSession(int id)
        {
            var bookingRepo = _unitOfWork.BookingRepository;
            var MemberForSession = bookingRepo.GetSessionById(id);
            var memberForSessionViewModel = _mapper.Map<IEnumerable<MemberForSessionViewModel>>(MemberForSession);
            return memberForSessionViewModel;
        }

        public IEnumerable<SessionViewModel> GetAllSessionsWithTrainerAndCategory()
        {
            var sessionRepo = _unitOfWork.SessionRepositry;
            var sessions = sessionRepo.GetAllSessionWithTrainerAndCategory();
            var sessionVms = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
            foreach (var session in sessionVms)
            {
                session.AvailableSlot = session.Capacity - sessionRepo.GetCountOfBookedSlots(session.Id);
            }
            return sessionVms;
        }

        public bool DeleteBooking(int memberId, int sessionId)
        {
            var bookingRepo = _unitOfWork.BookingRepository;
            var bookingToDelete = bookingRepo.GetBookingByMemberAndSession(memberId, sessionId);
            if (bookingToDelete is null)
                return false;
            bookingRepo.Delete(bookingToDelete);
            return _unitOfWork.SaveChanges() > 0;
        }

        public bool Attended(int memberId, int sessionId)
        {
            var bookingRepo = _unitOfWork.BookingRepository;
            var bookingToUpdate = bookingRepo.GetBookingByMemberAndSession(memberId, sessionId);
            if (bookingToUpdate is null)
                return false;
            bookingToUpdate.IsAttended = true;
            bookingRepo.Update(bookingToUpdate);
            return _unitOfWork.SaveChanges() > 0;
        }
    }
}

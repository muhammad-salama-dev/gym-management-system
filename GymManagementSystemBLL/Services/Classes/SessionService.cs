using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using GymManagementSystemBLL.Services.Interfaces;
using GymManagementSystemBLL.ViewModels.SessionsViewModel;
using GymManagementSystemDAL.Entites;
using GymManagementSystemDAL.Repository.Interfaces;

namespace GymManagementSystemBLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public bool CreateSession(CreateSessionViewModel createdSession)
        {
            try
            {
                // Check if Trainer Exist
                // Check if Category Exist
                // Check StartDate Before EndDate

                if (!IsTrainerExist(createdSession.TrainerId)) return false;
                if (!IsCategoryExist(createdSession.CategoryId)) return false;
                if (!IsDateTimeValid(createdSession.StartDate , createdSession.EndDate)) return false;
                if(createdSession.Capacity > 25 || createdSession.Capacity < 0) return false;

                var SessionEntity = _mapper.Map<Session>(createdSession);
                _unitOfWork.GetRepository<Session>().Add(SessionEntity);
                return _unitOfWork.SaveChanges() > 0;

            }
            catch (Exception)
            {

                return false;
            }
        }
        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            var Sessions = _unitOfWork.SessionRepositry.GetAllSessionWithTrainerAndCategory();
            if (!Sessions.Any()) return [];

            return Sessions.Select(X => new SessionViewModel
            {
                Id = X.Id,
                Description = X.Description,
                StartDate = X.StartDate,
                EndDate = X.EndDate,
                Capacity = X.Capacity,
                TrainerName = X.SessionTrainer.Name,
                CategoryName = X.SessionCategory.CategoryName,
                AvailableSlot = X.Capacity - _unitOfWork.SessionRepositry.GetCountOfBookedSlots(X.Id)
            });

        }
        public SessionViewModel? GetSessionById(int sessionId)
        {
            var Session = _unitOfWork.SessionRepositry.GetSessionWithTrainerAndCategory(sessionId);
            if (Session == null) return null;

            ///return new SessionViewModel
            ///{
            ///    Id = Session.Id,
            ///    Description = Session.Description,
            ///    StartDate = Session.StartDate,
            ///    EndDate = Session.EndDate,
            ///    Capacity = Session.Capacity,
            ///    TrainerName = Session.SessionTrainer.Name,
            ///    CategoryName = Session.SessionCategory.CategoryName,
            ///    AvailableSlot = Session.Capacity - _unitOfWork.SessionRepositry.GetCountOfBookedSlots(Session.Id)
            ///};
            ///

            var MappedSession = _mapper.Map<Session , SessionViewModel>(Session);
            MappedSession.AvailableSlot = MappedSession.Capacity - _unitOfWork.SessionRepositry.GetCountOfBookedSlots(MappedSession.Id);
            return MappedSession;
        }
        public UpdateSessionViewModel? GetSessionToUpdate(int sessionId)
        {
            var Session = _unitOfWork.SessionRepositry.GetById(sessionId);

            if (!IsSessionAvailableForUpdate(Session!)) return null;

            return _mapper.Map<UpdateSessionViewModel>(Session);
        }
        public bool UpdateSession(UpdateSessionViewModel updatedSession, int sessionId)
        {
            try
            {
                var Session = _unitOfWork.SessionRepositry.GetById(sessionId);
                if (!IsSessionAvailableForUpdate(Session!)) return false;
                if (!IsTrainerExist(updatedSession.TrainerId)) return false;
                if (!IsDateTimeValid(updatedSession.StartDate , updatedSession.EndDate)) return false;

                _mapper.Map(updatedSession, Session);
                Session!.UpdatedAt = DateTime.Now;
                _unitOfWork.SessionRepositry.Update(Session);
                return _unitOfWork.SaveChanges() > 0;   
            }
            catch (Exception)
            {

                return false;
            }
        }
        public bool RemoveSession(int sessionId)
        {
            try
            {
                var Session = _unitOfWork.SessionRepositry.GetById(sessionId);
                if (!IsSessionAvailableForDelete(Session!)) return false;

                _unitOfWork.SessionRepositry.Delete(Session!);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception)
            {

                return false;
            }
        }

        public IEnumerable<TrainerSelectViewModel> GetTrainerForSessions()
        {
            var Trainers = _unitOfWork.GetRepository<Trainer>().GetAll();
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(Trainers);
        }

        public IEnumerable<CategorySelectViewModel> GetCategoryForSessions()
        {
            var Categories = _unitOfWork.GetRepository<Category>().GetAll();
            return _mapper.Map<IEnumerable<CategorySelectViewModel>>(Categories);
        }


        #region Helper Methods
        private bool IsTrainerExist(int TrainerId)
        {
            return _unitOfWork.GetRepository<Trainer>().GetById(TrainerId) is not null;
        }
        private bool IsCategoryExist(int CategoryId)
        {
            return _unitOfWork.GetRepository<Category>().GetById(CategoryId) is not null;
        }
        private bool IsDateTimeValid(DateTime StartDate , DateTime EndDate)
        {
            return StartDate < EndDate;
        }
        private bool IsSessionAvailableForUpdate(Session session)
        {
            if (session is null) return false;

            // If Session Completed => Cannot Update
            if (session.EndDate < DateTime.Now) return false;
            // If Session Started => Cannot Update
            if (session.StartDate <= DateTime.Now) return false;
            // If Session Has Active Bookings => Cannot Update
            var ActiveBooking = _unitOfWork.SessionRepositry.GetCountOfBookedSlots(session.Id) > 0;
            if (ActiveBooking) return false;

            return true;
        }
        private bool IsSessionAvailableForDelete(Session session)
        {
            if (session is null) return false;

            //// If Session Completed => Cannot Delete
            //if (session.EndDate < DateTime.Now) return false;
            // If Session Upcoming => Cannot Delete
            if (session.StartDate > DateTime.Now) return false;
            // If Session Started => Cannot Delete
            if (session.StartDate <= DateTime.Now && session.EndDate > DateTime.Now) return false;
            // If Session Has Active Bookings => Cannot Delete
            var ActiveBooking = _unitOfWork.SessionRepositry.GetCountOfBookedSlots(session.Id) > 0;
            if (ActiveBooking) return false;

            return true;
        }


        #endregion
    }
}

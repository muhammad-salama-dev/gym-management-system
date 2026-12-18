using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystemBLL.Services.Interfaces;
using GymManagementSystemBLL.ViewModels;
using GymManagementSystemDAL.Entites;
using GymManagementSystemDAL.Repository.Classes;
using GymManagementSystemDAL.Repository.Interfaces;

namespace GymManagementSystemBLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrainerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public bool CreateTrainer(CreateTrainerViewModel createdTrainer)
        {
            try
            {

                // Check If Phon or Email are Uniqe
                if (IsEmailExist(createdTrainer.Email) || IsPhoneExist(createdTrainer.Phone)) return false;

                var trainer = new Trainer()
                {
                    Name = createdTrainer.Name,
                    Email = createdTrainer.Email,
                    Phone = createdTrainer.Phone,
                    Gender = createdTrainer.Gender,
                    DateOfBirth = createdTrainer.DateOfBirth,
                    Address = new Address()
                    {
                        BuildingNumber = createdTrainer.BuildingNumber,
                        Street = createdTrainer.Street,
                        City = createdTrainer.City
                    },
                    Specialites = createdTrainer.Specialization
                };
                _unitOfWork.GetRepository<Trainer>().Add(trainer);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public IEnumerable<TrainerViewModel> GetAllTrainer()
        {
            var Trainer = _unitOfWork.GetRepository<Trainer>().GetAll();
            if (Trainer == null || !Trainer.Any()) return [];

            var TrainerviewModel = Trainer.Select(X => new TrainerViewModel
            {
                Id = X.Id,
                Name = X.Name,
                Email = X.Email,
                Phone = X.Phone,
                SpecializationName = X.Specialites.ToString()
            });

            return TrainerviewModel;

        }
        public TrainerViewModel? GetTrainerDetails(int TrainerId)
        {
            var Trainer = _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
            if (Trainer == null) return null;

            var ViewModel = new TrainerViewModel()
            {
                Name = Trainer.Name,
                Email = Trainer.Email,
                Phone = Trainer.Phone,
                SpecializationName = Trainer.Specialites.ToString(),
                DateOfBirth = Trainer.DateOfBirth.ToShortDateString(),
                Address = $"{Trainer.Address.BuildingNumber} - {Trainer.Address.Street} - {Trainer.Address.City}"
            };

            var ActiveSessions = _unitOfWork.GetRepository<Session>().GetAll(X => X.TrainerId == TrainerId && X.SessionTrainer.CreatedAt > DateTime.Now)
                .FirstOrDefault();
            //if (ActiveSessions is null) return null;

            return ViewModel;
        }
        public TrainerToUpdateViewModel? GetTrainerToUpdate(int TrainerId)
        {
            var Trainer = _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
            if (Trainer is null) return null;
            return new TrainerToUpdateViewModel()
            {
                Email = Trainer.Email,
                Phone = Trainer.Phone,
                Name = Trainer.Name,
                BuildingNumber = Trainer.Address.BuildingNumber,
                Street = Trainer.Address.Street,
                City = Trainer.Address.City,
                Specialization = Trainer.Specialites
            };
        }
        public bool RemoveTrainer(int TrainerId)
        {
            var TrainerRepo = _unitOfWork.GetRepository<Trainer>();
            var TrainerSessionRepo = _unitOfWork.GetRepository<Session>();

            var Trainer = TrainerRepo.GetById(TrainerId);
            if (Trainer is null) return false;

            // Check
            //var HasActiveTrainerSessions =
            //    TrainerSessionRepo.GetAll(X => X.TrainerId == TrainerId && X.SessionTrainer.CreatedAt > DateTime.Now).Any();

            var SessionIDs = _unitOfWork.GetRepository<Session>()
                .GetAll(X => X.TrainerId == TrainerId).Select(X => X.Id);

            var HasActiveTrainerSessions = _unitOfWork.GetRepository<Session>()
                .GetAll(X => SessionIDs.Contains(X.Id) && X.StartDate > DateTime.Now).Any();

            if (HasActiveTrainerSessions) return false;

            // Remove
            var TrainerSession = TrainerSessionRepo.GetAll(X => X.TrainerId == TrainerId);
            try
            {
                if (TrainerSession.Any())
                {
                    foreach (var member in TrainerSession)
                    {
                        TrainerSessionRepo.Delete(member);
                    }
                }
                TrainerRepo.Delete(Trainer);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool UpdateTrainerDetails(int id, TrainerToUpdateViewModel updateTrainer)
        {
            try
            {
                var TrainerRepo = _unitOfWork.GetRepository<Trainer>();

                //if (IsEmailExist(updateTrainer.Email) || IsPhoneExist(updateTrainer.Phone)) return false;
                var emailExist = _unitOfWork.GetRepository<Trainer>()
                    .GetAll(X => X.Email == updateTrainer.Email && X.Id != id);

                var phoneExist = _unitOfWork.GetRepository<Trainer>()
                    .GetAll(X => X.Phone == updateTrainer.Phone && X.Id != id);

                var Trainer = TrainerRepo.GetById(id);
                if (Trainer is null) return false;

                Trainer.Email = updateTrainer.Email;
                Trainer.Phone = updateTrainer.Phone;
                Trainer.Address.BuildingNumber = updateTrainer.BuildingNumber;
                Trainer.Address.Street = updateTrainer.Street;
                Trainer.Address.City = updateTrainer.City;
                Trainer.UpdatedAt = DateTime.Now;
                Trainer.Specialites = updateTrainer.Specialization;

                TrainerRepo.Update(Trainer);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }


        #region Helper Methods

        private bool IsEmailExist(string email)
        {
            return _unitOfWork.GetRepository<Trainer>().GetAll(X => X.Email == email).Any();
        }

        private bool IsPhoneExist(string phone)
        {
            return _unitOfWork.GetRepository<Trainer>().GetAll(X => X.Phone == phone).Any();
        }

        #endregion


    }
}

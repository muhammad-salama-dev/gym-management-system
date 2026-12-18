using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystemBLL.Services.AttachmentService;
using GymManagementSystemBLL.Services.Interfaces;
using GymManagementSystemBLL.ViewModels;
using GymManagementSystemDAL.Data.Context;
using GymManagementSystemDAL.Entites;
using GymManagementSystemDAL.Repository.Interfaces;

namespace GymManagementSystemBLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAttachmentService _attachmentService;

        // Connection DB
        public MemberService(IUnitOfWork unitOfWork , IAttachmentService attachmentService)
        {
            _unitOfWork = unitOfWork;
            _attachmentService = attachmentService;
        }
        // Don't forget to Register IUnitOfWork in Class Program.cs !!!!!


        public bool CreateMembers(CreateMemberViewModel createdMember)
        {
            try
            {
                // Check If Phon or Email are Uniqe
                if (IsEmailExist(createdMember.Email) || IsPhoneExist(createdMember.Phone)) return false;

                var PhotoName = _attachmentService.Upload("members", createdMember.PhotoFile);
                if (PhotoName == null) return false;


                var member = new Member()
                {
                    Name = createdMember.Name,
                    Email = createdMember.Email,
                    Phone = createdMember.Phone,
                    Gender = createdMember.Gender,
                    DateOfBirth = createdMember.DateOfBirth,
                    Address = new Address()
                    {
                        BuildingNumber = createdMember.BuildingNumber,
                        Street = createdMember.Street,
                        City = createdMember.City
                    },
                    HealthRecord = new HealthRecord()
                    {
                        Height = createdMember.HealthViewModel.Height,
                        Weight = createdMember.HealthViewModel.Weight,
                        BloodType = createdMember.HealthViewModel.BloodType,
                        Note = createdMember.HealthViewModel.Note
                    }
                };

                member.Photo = PhotoName;
                _unitOfWork.GetRepository<Member>().Add(member);

                var IsCreated = _unitOfWork.SaveChanges() > 0;
                if (!IsCreated)
                {
                    _attachmentService.Delete(PhotoName, "members");
                    return false;
                }
                else
                {
                    return IsCreated;
                }

            }
            catch (Exception)
            {
                return false;
            }       
        }
        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            #region First Way

            ////var Members = _memberReository.GetAll() ?? [];
            //var Members = _memberReository.GetAll();
            //if (Members == null || Members.Any()) return [];

            //var MemberViewModels = new List<MemberViewModel>();
            //foreach (var Member in Members)
            //{
            //    var memberViewModel = new MemberViewModel()
            //    {
            //        Id = Member.Id,
            //        Name = Member.Name,
            //        Email = Member.Email,
            //        Phone = Member.Phone,
            //        Gender = Member.Gender.ToString(),
            //    };
            //    MemberViewModels.Add(memberViewModel);
            //}
            //return MemberViewModels;

            #endregion

            var Members = _unitOfWork.GetRepository<Member>().GetAll();
            if (Members == null || !Members.Any()) return [];

            var MemberviewModels = Members.Select(X => new MemberViewModel
            {
                Id = X.Id,
                Name = X.Name,
                Email = X.Email,
                Phone = X.Phone,
                Photo = X.Photo,
                Gender = X.Gender.ToString()
            });

            return MemberviewModels;

        }
        public MemberViewModel? GetMemberDetails(int MemberId)
        {
            var Member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
            if (Member == null) return null;

            var ViewModel = new MemberViewModel()
            {
                Name = Member.Name,
                Email = Member.Email,
                Phone = Member.Phone,
                Photo = Member.Photo,
                Gender = Member.Gender.ToString(),
                DateOfBirth = Member.DateOfBirth.ToShortDateString(),
                Adress = $"{Member.Address.BuildingNumber} - {Member.Address.Street} - {Member.Address.City}"
            };

            var ActiveMemberShip = _unitOfWork.GetRepository<MemberShip>().GetAll(X => X.MemberId == MemberId && X.Status == "Active")
                .FirstOrDefault();

            if (ActiveMemberShip is not null)
            {
                ViewModel.MembershipStartDate = ActiveMemberShip.CreatedAt.ToShortDateString();
                ViewModel.MembershipEndDate = ActiveMemberShip.EndDate.ToShortDateString();

                var Plan = _unitOfWork.GetRepository<Plan>().GetById(ActiveMemberShip.PlanId);
                ViewModel.PlanName = Plan?.Name;
            }

            return ViewModel;


        }
        public HealthViewModel? GetMemberHealthRecordDetails(int MemberId)
        {
            var MemberHealthRecord = _unitOfWork.GetRepository<HealthRecord>().GetById(MemberId);
            if (MemberHealthRecord is null) return null;

            return new HealthViewModel()
            {
                BloodType = MemberHealthRecord.BloodType,
                Height = MemberHealthRecord.Height,
                Weight = MemberHealthRecord.Weight,
                Note = MemberHealthRecord.Note,
            };
        }
        public MemberToUpdateViewModel? MemberToUpdate(int MemberId)
        {
            var Member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
            if (Member is null) return null;
            return new MemberToUpdateViewModel()
            {
                Email = Member.Email,
                Phone = Member.Phone,
                Photo = Member.Photo,
                Name = Member.Name,
                BuildingNumber = Member.Address.BuildingNumber,
                Street = Member.Address.Street,
                City = Member.Address.City
            };
        }
        public bool RemoveMember(int MemberId)
        {
            var MemberRepo = _unitOfWork.GetRepository<Member>();
            var MemberSessionRepo = _unitOfWork.GetRepository<MemberSession>();
            var MemberShipRepo = _unitOfWork.GetRepository<MemberShip>();

            var Member = MemberRepo.GetById(MemberId);
            if (Member is null) return false;

            // Check If Member Has Active Sessions or NOT
            //var HasActiveMemberSessions =
            //    MemberSessionRepo.GetAll(X => X.MemberId == MemberId && X.Session.StartDate > DateTime.Now).Any();

            var SessionIDs = _unitOfWork.GetRepository<MemberSession>()
                .GetAll(X => X.MemberId == MemberId).Select(X => X.SessionId);

            var HasActiveSession = _unitOfWork.GetRepository<Session>()
                .GetAll(X => SessionIDs.Contains(X.Id) && X.StartDate > DateTime.Now).Any();


            if (HasActiveSession) return false;

            // Remove
            // Handel to Cascade Action in CODE
            var Membership = MemberShipRepo.GetAll(X => X.MemberId == MemberId);
            try
            {
                if (Membership.Any())
                {
                    foreach (var member in Membership)
                    {
                        MemberShipRepo.Delete(member);
                    }
                }
                MemberRepo.Delete(Member);
                var IsDeleted = _unitOfWork.SaveChanges() > 0;
                if (IsDeleted)
                    _attachmentService.Delete(Member.Photo, "members");
                return IsDeleted;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool UpdateMemberDetails(int id, MemberToUpdateViewModel updateMember)
        {
            try
            {
                var MemberRepo = _unitOfWork.GetRepository<Member>();

                //if (IsEmailExist(updateMember.Email) || IsPhoneExist(updateMember.Phone)) return false;
                var emailExist = _unitOfWork.GetRepository<Member>()
                    .GetAll(X => X.Email == updateMember.Email && X.Id != id);

                var phoneExist = _unitOfWork.GetRepository<Member>()
                    .GetAll(X => X.Phone == updateMember.Phone && X.Id != id);

                if (emailExist.Any() || phoneExist.Any()) return false;

                var Member = MemberRepo.GetById(id);
                if (Member is null) return false;

                Member.Email = updateMember.Email;
                Member.Phone = updateMember.Phone;
                Member.Address.BuildingNumber = updateMember.BuildingNumber;
                Member.Address.Street = updateMember.Street;
                Member.Address.City = updateMember.City;
                Member.UpdatedAt = DateTime.Now;
                
                MemberRepo.Update(Member);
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
            return _unitOfWork.GetRepository<Member>().GetAll(X => X.Email == email).Any();
        }

        private bool IsPhoneExist(string phone)
        {
            return _unitOfWork.GetRepository<Member>().GetAll(X => X.Phone == phone).Any();
        }

        #endregion
    }
}

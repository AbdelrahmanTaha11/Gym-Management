using AutoMapper;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Member;
using GymManagement.BLL.ViewModels.Member.HealthRecord;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositiories.intrerface;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Project_MVC__GYM_;
using Project_MVC__GYM_.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Logging;

namespace GymManagement.BLL.Services.Classes
{
    public class MemberServices : IMemberServices
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<MemberServices> _logger;

        public MemberServices(IUnitOfWork unitOfWork, IMapper mapper, ILogger<MemberServices> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<bool> AddMemberAsync(CreateMemberViewModel model)
        {
            try
            {
                var members = await _unitOfWork.GetRepository<Member>().GetAllAsync();
                bool isNotUniquePhone = members.Any(x => x.Phone == model.Phone);
                bool isNotUniqueEmail = members.Any(x => x.Email == model.Email);

                if (isNotUniquePhone || isNotUniqueEmail)
                {
                    _logger.LogWarning("Member creation rejected, email or phone already used: {Email}", model.Email);
                    return false;
                }

                var member = new Member()
                {

                    DateOfBirth = model.DateOfBirth,
                    Email = model.Email,
                    Gender = model.Gender,
                    Name = model.Name,
                    Phone = model.Phone,
                    Address = new Address()
                    {
                        BuildingNumber = model.BuildingNumber,
                        City = model.City,
                        Street = model.Street
                    },

                    HealthRecord = new HealthRecord()
                    {
                        BloodType = model.HealthRecordViewModel.BloodType,
                        Weight = model.HealthRecordViewModel.Weight,
                        Height = model.HealthRecordViewModel.Height,
                        Note = model.HealthRecordViewModel.Note
                    }

                };

                await _unitOfWork.GetRepository<Member>().AddAsync(member);
                var saved = await _unitOfWork.SaveChangeAsync() > 0;

                if (saved)
                    _logger.LogInformation("Member created: {Name} ({Email})", model.Name, model.Email);
                else
                    _logger.LogWarning("Member was not saved: {Email}", model.Email);

                return saved;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create member {Email}", model.Email);
                return false;
            }


        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync()
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync();

            return members.Select(m => new MemberViewModel
            {
                Photo = m.Photo,
                Phone = m.Phone,
                Name = m.Name,
                Email = m.Email,
                Gender = m.Gender.ToString(),
                Id = m.Id,
            });


        }

        public async Task<MemberViewModel?> GetMemberDetailsByIdAsync(int id)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id);
            if (member == null) return null;

            var model = new MemberViewModel
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Photo = member.Photo,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Address = $"{member.Address.BuildingNumber}, {member.Address.Street}, {member.Address.City}",

            };
            var ActiveMembership = await _unitOfWork.GetRepository<MemberShip>().FirstOrDefaultAsync(x => x.MemnerID == id && x.EndDate > DateTime.Now);
            if (ActiveMembership is not null)
            {
                var ActivePlan = await _unitOfWork.GetRepository<Plan>().FirstOrDefaultAsync(p => p.Id == ActiveMembership.PlanID);
                model.PlanName = ActivePlan?.Name;
                model.MembershipStartDate = ActiveMembership.CreatedAt.ToString();
                model.MembershipEndDate = ActiveMembership.EndDate.ToString();

            }
            return model;


        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int id)
        {
            var record = await _unitOfWork.GetRepository<HealthRecord>().FirstOrDefaultAsync(x => x.MemberId == id);
            if (record is null) return null;

            else
                return new HealthRecordViewModel
                {
                    Weight = record.Weight,
                    Height = record.Height,
                    BloodType = record.BloodType,
                    Note = record.Note
                };
        }

        public async Task<MemberToUpdateViewModel> GetMemberToUpdateAsync(int id)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id);

            if (member is null)
                return null;


            else
                return new MemberToUpdateViewModel
                {

                    Name = member.Name,
                    Phone = member.Phone,
                    Email = member.Email,
                    City = member.Address.City,
                    BuildingNumber = member.Address.BuildingNumber,
                    Street = member.Address.Street,
                    Photo = member.Photo

                };


        }

        public async Task<bool> UpdateMemberAsync(int id, MemberToUpdateViewModel model)
        {
            // Get Member
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id);

            if (member is null)
                return false;

            // Check if any other member has the same Phone or Email
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync();

            bool isDuplicate = members.Any(x =>
                x.Id != id &&
                (x.Phone == model.Phone || x.Email == model.Email));

            if (isDuplicate)
                return false;

            member.Phone = model.Phone;
            member.Email = model.Email;
            member.Address.City = model.City;
            member.Address.Street = model.Street;
            member.Address.BuildingNumber = model.BuildingNumber;
             
             await _unitOfWork.GetRepository<Member>().UpdateAsync(member);

            return await _unitOfWork.SaveChangeAsync() > 0;
        }

        public async Task<bool> DeleteMemberAsync(int memberid)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberid);
            if (member is null) return false;

            // If Member Has Active Booking or NOT
            var today = DateTime.Now;

            var HasActiveBooking = await _unitOfWork.GetRepository<Booking>().AnyAsync(B => B.MemberID == memberid && B.Session.StartDate > today);

            if (HasActiveBooking) return false;

             await _unitOfWork.GetRepository<Member>().DeleteAsync(member);

            return await _unitOfWork.SaveChangeAsync() > 0;

        }
    }
}

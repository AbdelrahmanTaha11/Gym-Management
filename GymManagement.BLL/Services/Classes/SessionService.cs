using AutoMapper;
using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Session;
using GymManagement.DAL.Models;
using GymManagement.DAL.Models.Enums;
using GymManagement.DAL.Repositiories.intrerface;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using static System.Collections.Specialized.BitVector32;

namespace GymManagement.BLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result> CreateSessionAsync(CreateSessionViewModel model)
        {

            if (model.EndDate <= model.StartDate) return Result.Validation("End Date Must Be Greater Than Start Date");
            if (model.StartDate <= DateTime.Now) return Result.Validation("Start Date Must Be Greater Than Now");
            if (model.Capacity < 1 || model.Capacity > 25) return Result.Validation("1 > Capacity < 25 ");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId);
            if (trainer is null) return Result.NotFound("Trainer Not Found");

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId);

            if (category is null) return Result.NotFound("Category Not Found");

            var isValid = Enum.TryParse<Specialty>(category.CategoryName, out var CategorySpecialty);
            if (!isValid || trainer.Specialty != CategorySpecialty) return Result.Validation("Cannot Create Sesstion Because Trainer Specilty Not Match Category Specilty !");


            //Create SessionViewModel --> Create ---> Add To DB in Table Session
            // CreateSessionViewModel ===> Session

            var session = _mapper.Map<CreateSessionViewModel, Session>(model);

            await _unitOfWork.GetRepository<Session>().AddAsync(session);

            var result = await _unitOfWork.SaveChangeAsync();

            return result > 0 ? Result.Ok() : Result.Fail("Failed To Create Session !");


        }

        public async Task<Result> DeleteSessionAsync(int sessionId)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId);

            if (session is null) return Result.NotFound("Session Not Found");


            var bookedSlotsCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(sessionId);

            if (bookedSlotsCount > 0) return Result.Fail("Cannot Delete Session Because There Are Booked Slots !");

            await _unitOfWork.GetRepository<Session>().DeleteAsync(session);

            return await _unitOfWork.SaveChangeAsync() > 0 ? Result.Ok() : Result.Fail("Failed To Delete Session !");
        }





        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync()
        {
            var Sessions = await _unitOfWork.SessionRepository.GetAllSessionWithTrainerAndCategory();


            var MappedSessions = Sessions.Select(s => new SessionViewModel
            {
                Id = s.Id,
                Capacity = s.Capacity,
                CategoryName = s.Category.CategoryName,
                Description = s.Description,
                TrainerName = s.Trainer.Name,
                StartDate = s.StartDate,
                EndDate = s.EndDate,

            });

            foreach (var session in MappedSessions)
            {
                session.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id);

            }


            return MappedSessions;
        }



        public async Task<IEnumerable<CategorySelectViewModel>> GetCategorysForDropList()
        {
            var result = await _unitOfWork.GetRepository<Category>().GetAllAsync();

            return _mapper.Map<IEnumerable<CategorySelectViewModel>>(result);

        }

        public async Task<Result<SessionViewModel>> GetSessionByIdAsync(int sessionId)
        {
            var DetailsVm = await _unitOfWork.SessionRepository.GetSessionByIdWithTrainerAndCategory(sessionId);

            if (DetailsVm is null) return Result<SessionViewModel>.NotFound("Session Not Found");

            else
            {
                var mappedSession = _mapper.Map<Session, SessionViewModel>(DetailsVm);
                mappedSession.AvailableSlots = mappedSession.Capacity - await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(DetailsVm.Id);

                return Result<SessionViewModel>.Ok(mappedSession);
            }



        }

        public async Task<Result<UpdateSessionViewModel>> GetSessionToUpdate(int Sessionid)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(Sessionid);
            if (session is null) return Result<UpdateSessionViewModel>.NotFound("Session Not Found");

            //if (session.StartDate <= DateTime.Now) return Result<UpdateSessionViewModel>.Fail("Cannot Update Session Because Start Date Is Passed !");

            var bookedSlotsCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(Sessionid);
            if (bookedSlotsCount > 0) return Result<UpdateSessionViewModel>.Fail("Cannot Update Session Because There Are Booked Slots !");

            var mappedSession = _mapper.Map<Session, UpdateSessionViewModel>(session);

            return Result<UpdateSessionViewModel>.Ok(mappedSession);


        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropList()
        {
            var result = await _unitOfWork.GetRepository<Trainer>().GetAllAsync();

            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(result);
        }

        public async Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(id);

            if (session is null) return Result.NotFound("Session Not Found");

            //if (session.StartDate <= DateTime.Now) return Result.Fail("Cannot Update Session Because Start Date Is Passed !");

            if (model.EndDate <= model.StartDate) return Result.Validation("End Date Must Be Greater Than Start Date !");

            var bookedSlotsCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(id);
            if (bookedSlotsCount > 0) return Result.Fail("Cannot Update Session Because There Are Booked Slots !");


            if (model.StartDate <= DateTime.Now) return Result.Validation("Start Date Must Be Greater Than Now !");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId);
            if (trainer is null) return Result.NotFound("Trainer Not Found");

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(session.CategoryID);
            
            var isValid = Enum.TryParse<Specialty>(category.CategoryName, out var CategorySpecialty);
            if (!isValid || trainer.Specialty != CategorySpecialty) return Result.Validation("Cannot Update Sesstion Because Trainer Specilty Not Match Category Specilty !");

            _mapper.Map(model, session);

            session.UpdatedAt = DateTime.Now;

            await _unitOfWork.GetRepository<Session>().UpdateAsync(session);

            var result = await _unitOfWork.SaveChangeAsync();

            return result > 0 ? Result.Ok() : Result.Fail("Failed To Update Session !");



        }
    }
}

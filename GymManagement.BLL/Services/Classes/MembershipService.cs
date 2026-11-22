using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Memberships;
using GymManagement.BLL.ViewModels.MemberShipViewModel;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositiories.intrerface;
using Microsoft.Extensions.Logging;
using Project_MVC__GYM_.Models;

namespace GymManagement.BLL.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<MembershipService> _logger;

        public MembershipService(IUnitOfWork unitOfWork, ILogger<MembershipService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetActiveMembershipsAsync()
        {
            var now = DateTime.Now;

            var memberships = (await _unitOfWork.GetRepository<MemberShip>().GetAllAsync())
                .Where(m => m.EndDate > now)
                .ToList();

            var memberNames = (await _unitOfWork.GetRepository<Member>().GetAllAsync())
                .ToDictionary(m => m.Id, m => m.Name);

            var planNames = (await _unitOfWork.GetRepository<Plan>().GetAllAsync())
                .ToDictionary(p => p.Id, p => p.Name);

            return memberships
                .Select(m => new MembershipViewModel
                {
                    Id = m.Id,
                    MemberName = memberNames.GetValueOrDefault(m.MemnerID, "Unknown"),
                    PlanName = planNames.GetValueOrDefault(m.PlanID, "Unknown"),
                    StartDate = m.CreatedAt,
                    EndDate = m.EndDate
                })
                .OrderByDescending(m => m.StartDate)
                .ToList();
        }

        public async Task<IEnumerable<SelectItemViewModel>> GetMembersForDropDownAsync()
        {
            var now = DateTime.Now;

            var busyMemberIds = (await _unitOfWork.GetRepository<MemberShip>().GetAllAsync())
                .Where(m => m.EndDate > now)
                .Select(m => m.MemnerID)
                .ToHashSet();

            return (await _unitOfWork.GetRepository<Member>().GetAllAsync())
                .Where(m => !busyMemberIds.Contains(m.Id))
                .OrderBy(m => m.Name)
                .Select(m => new SelectItemViewModel { Id = m.Id, Name = m.Name })
                .ToList();
        }

        public async Task<IEnumerable<SelectItemViewModel>> GetPlansForDropDownAsync()
        {
            return (await _unitOfWork.GetRepository<Plan>().GetAllAsync())
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .Select(p => new SelectItemViewModel { Id = p.Id, Name = $"{p.Name} ({p.Duration} days)" })
                .ToList();
        }

        public async Task<Result> CreateMembershipAsync(CreateMemberShipViewModel model)
        {
            try
            {
                var membershipRepo = _unitOfWork.GetRepository<MemberShip>();

                var member = await _unitOfWork.GetRepository<Member>().FirstOrDefaultAsync(m => m.Id == model.MemberId, true);
                if (member is null)
                {
                    _logger.LogWarning("Membership rejected, member {MemberId} not found", model.MemberId);
                    return Result.NotFound("Member not found.");
                }

                var plan = await _unitOfWork.GetRepository<Plan>().FirstOrDefaultAsync(p => p.Id == model.PlanId);
                if (plan is null)
                {
                    _logger.LogWarning("Membership rejected, plan {PlanId} not found", model.PlanId);
                    return Result.NotFound("Plan not found.");
                }

                if (!plan.IsActive)
                {
                    _logger.LogWarning("Membership rejected, plan {PlanId} is not active", model.PlanId);
                    return Result.Fail("This plan is not active.");
                }

                var now = DateTime.Now;

                var hasActive = await membershipRepo.AnyAsync(m => m.MemnerID == model.MemberId && m.EndDate > now);
                if (hasActive)
                {
                    _logger.LogWarning("Membership rejected, member {MemberId} already has an active membership", model.MemberId);
                    return Result.Fail("This member already has an active membership.");
                }

                var membership = new MemberShip
                {
                    Member = member,
                    MemnerID = model.MemberId,
                    PlanID = plan.Id,
                    CreatedAt = now,
                    EndDate = now.AddDays(plan.Duration)
                };

                await membershipRepo.AddAsync(membership);
                var saved = await _unitOfWork.SaveChangeAsync();

                if (saved > 0)
                {
                    _logger.LogInformation("Membership created: member {MemberId}, plan {PlanId}, ends {EndDate:yyyy-MM-dd}",
                        model.MemberId, plan.Id, membership.EndDate);
                    return Result.Ok();
                }

                _logger.LogWarning("Membership was not saved: member {MemberId}, plan {PlanId}", model.MemberId, plan.Id);
                return Result.Fail("Failed to create the membership.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create membership: member {MemberId}, plan {PlanId}", model.MemberId, model.PlanId);
                return Result.Fail("Something went wrong while creating the membership.");
            }
        }

        public async Task<Result> CancelMembershipAsync(int id)
        {
            try
            {
                var repo = _unitOfWork.GetRepository<MemberShip>();

                var membership = await repo.FirstOrDefaultAsync(m => m.Id == id, true);
                if (membership is null)
                {
                    _logger.LogWarning("Membership cancel failed, id {Id} not found", id);
                    return Result.NotFound("Membership not found.");
                }

                if (membership.EndDate <= DateTime.Now)
                {
                    _logger.LogWarning("Membership cancel rejected, id {Id} already expired", id);
                    return Result.Fail("This membership has already expired.");
                }

                await repo.DeleteAsync(membership);
                var saved = await _unitOfWork.SaveChangeAsync();

                if (saved > 0)
                {
                    _logger.LogInformation("Membership cancelled: id {Id}, member {MemberId}", id, membership.MemnerID);
                    return Result.Ok();
                }

                _logger.LogWarning("Membership cancel was not saved: id {Id}", id);
                return Result.Fail("Failed to cancel the membership.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to cancel membership id {Id}", id);
                return Result.Fail("Something went wrong while cancelling the membership.");
            }
        }
    }
}
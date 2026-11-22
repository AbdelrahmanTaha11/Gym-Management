using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Plans;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositiories.intrerface;
using Microsoft.Extensions.Logging;
using Project_MVC__GYM_.Models;

namespace GymManagement.BLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PlanService> _logger;

        public PlanService(IUnitOfWork unitOfWork, ILogger<PlanService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync()
        {
            var plans = await _unitOfWork.GetRepository<Plan>().GetAllAsync();

            return plans
                .OrderByDescending(p => p.IsActive)
                .ThenBy(p => p.Duration)
                .Select(p => new PlanViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Duration = p.Duration,
                    IsActive = p.IsActive
                })
                .ToList();
        }

        public async Task<PlanViewModel?> GetPlanDetailsAsync(int id)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().FirstOrDefaultAsync(p => p.Id == id);
            if (plan is null)
            {
                _logger.LogWarning("Plan details requested for missing id {Id}", id);
                return null;
            }

            return new PlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                Duration = plan.Duration,
                IsActive = plan.IsActive
            };
        }

        public async Task<PlanToUpdateViewModel?> GetPlanToUpdateAsync(int id)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().FirstOrDefaultAsync(p => p.Id == id);
            if (plan is null)
            {
                _logger.LogWarning("Plan edit requested for missing id {Id}", id);
                return null;
            }

            return new PlanToUpdateViewModel
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                Duration = plan.Duration
            };
        }

        public async Task<Result> CreatePlanAsync(CreatePlanViewModel model)
        {
            try
            {
                var repo = _unitOfWork.GetRepository<Plan>();
                var name = model.Name.Trim();

                var exists = await repo.AnyAsync(p => p.Name == name);
                if (exists)
                {
                    _logger.LogWarning("Plan creation rejected, name already exists: {Name}", name);
                    return Result.Fail("A plan with this name already exists.");
                }

                var plan = new Plan
                {
                    Name = name,
                    Description = model.Description.Trim(),
                    Price = model.Price,
                    Duration = model.Duration,
                    IsActive = true
                };

                await repo.AddAsync(plan);
                var saved = await _unitOfWork.SaveChangeAsync();

                if (saved > 0)
                {
                    _logger.LogInformation("Plan created: {Name}, {Price} EGP, {Duration} days", name, model.Price, model.Duration);
                    return Result.Ok();
                }

                _logger.LogWarning("Plan was not saved: {Name}", name);
                return Result.Fail("Failed to create the plan.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create plan {Name}", model.Name);
                return Result.Fail("Something went wrong while creating the plan.");
            }
        }

        public async Task<Result> UpdatePlanAsync(int id, PlanToUpdateViewModel model)
        {
            try
            {
                var repo = _unitOfWork.GetRepository<Plan>();

                var plan = await repo.FirstOrDefaultAsync(p => p.Id == id, true);
                if (plan is null)
                {
                    _logger.LogWarning("Plan update failed, id {Id} not found", id);
                    return Result.NotFound("Plan not found.");
                }

                var name = model.Name.Trim();

                var duplicate = await repo.AnyAsync(p => p.Id != id && p.Name == name);
                if (duplicate)
                {
                    _logger.LogWarning("Plan update rejected, name already exists: {Name}", name);
                    return Result.Fail("A plan with this name already exists.");
                }

                plan.Name = name;
                plan.Description = model.Description.Trim();
                plan.Price = model.Price;
                plan.Duration = model.Duration;
                plan.UpdatedAt = DateTime.Now;

                await repo.UpdateAsync(plan);
                var saved = await _unitOfWork.SaveChangeAsync();

                if (saved > 0)
                {
                    _logger.LogInformation("Plan updated: id {Id}, {Name}", id, name);
                    return Result.Ok();
                }

                _logger.LogWarning("Plan update was not saved: id {Id}", id);
                return Result.Fail("Failed to update the plan.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update plan id {Id}", id);
                return Result.Fail("Something went wrong while updating the plan.");
            }
        }

        public async Task<Result> ToggleStatusAsync(int id)
        {
            try
            {
                var repo = _unitOfWork.GetRepository<Plan>();

                var plan = await repo.FirstOrDefaultAsync(p => p.Id == id, true);
                if (plan is null)
                {
                    _logger.LogWarning("Plan status change failed, id {Id} not found", id);
                    return Result.NotFound("Plan not found.");
                }

                if (plan.IsActive)
                {
                    var hasActiveMemberships = await _unitOfWork.GetRepository<MemberShip>()
                        .AnyAsync(m => m.PlanID == id && m.EndDate > DateTime.Now);

                    if (hasActiveMemberships)
                    {
                        _logger.LogWarning("Plan deactivation rejected, id {Id} has active memberships", id);
                        return Result.Fail("This plan has active memberships, so it cannot be deactivated.");
                    }
                }

                plan.IsActive = !plan.IsActive;
                plan.UpdatedAt = DateTime.Now;

                await repo.UpdateAsync(plan);
                var saved = await _unitOfWork.SaveChangeAsync();

                if (saved > 0)
                {
                    _logger.LogInformation("Plan {Name} is now {Status}", plan.Name, plan.IsActive ? "Active" : "Inactive");
                    return Result.Ok();
                }

                _logger.LogWarning("Plan status change was not saved: id {Id}", id);
                return Result.Fail("Failed to change the plan status.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to change status of plan id {Id}", id);
                return Result.Fail("Something went wrong while changing the plan status.");
            }
        }
    }
}
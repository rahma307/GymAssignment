using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Service.Contract;
using GymManagementSystem.ViewModels.MembershipViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IMapper _mapper;

        public MembershipService(
            IMembershipRepository membershipRepository,
            IMemberRepository memberRepository,
            IPlanRepository planRepository,
            IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllWithMemberAndPlanAsync(ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<MembershipViewModel?> GetMembershipDetailsAsync(int id, CancellationToken ct = default)
        {
            var membership = await _membershipRepository.GetByIdWithMemberAndPlanAsync(id, ct);
            if (membership is null)
                return null;

            return _mapper.Map<MembershipViewModel>(membership);
        }

        public async Task<CreateMembershipViewModel> GetCreateViewModelAsync(int? memberId = null, CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);
            var plans = (await _planRepository.GetAllAsync(ct)).Where(p => p.IsActive);

            return new CreateMembershipViewModel
            {
                MemberId = memberId ?? 0,
                StartDate = DateTime.Today,
                Members = members.Select(m => new SelectListItem
                {
                    Value = m.Id.ToString(),
                    Text = $"{m.Name} ({m.Phone})",
                    Selected = memberId.HasValue && m.Id == memberId.Value
                }),
                Plans = plans.Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = $"{p.Name} — {p.Price:N0} EGP ({p.DurationDays} days)"
                })
            };
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(m => m.Id == model.MemberId, ct: ct);
            if (member is null)
                return (false, "Selected member was not found.");

            var plan = await _planRepository.GetByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive)
                return (false, "Selected plan is not available or is inactive.");

            if (model.StartDate.Date < DateTime.UtcNow.Date)
                return (false, "Start date cannot be in the past.");

            var hasActiveOrUpcoming = await _membershipRepository.AnyAsync(
                ms => ms.MemberId == model.MemberId && ms.EndDate > model.StartDate,
                ct);

            if (hasActiveOrUpcoming)
                return (false, "This member already has an active or upcoming membership covering that date.");

            var membership = new Membership
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = model.StartDate.Date,
                EndDate = model.StartDate.Date.AddDays(plan.DurationDays)
            };

            var saved = await _membershipRepository.AddAsync(membership, ct) > 0;
            return saved
                ? (true, null)
                : (false, "Failed to save membership.");
        }

        public async Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default)
        {
            var membership = await _membershipRepository.GetByIdWithMemberAndPlanAsync(id, ct);
            if (membership is null)
                return false;

            return await _membershipRepository.DeleteAsync(membership, ct) > 0;
        }
    }
}

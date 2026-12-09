using GymManagementSystem.ViewModels.MembershipViewModels;

namespace GymManagementSystem.Service.Contract
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
        Task<MembershipViewModel?> GetMembershipDetailsAsync(int id, CancellationToken ct = default);
        Task<CreateMembershipViewModel> GetCreateViewModelAsync(int? memberId = null, CancellationToken ct = default);
        Task<(bool Success, string? ErrorMessage)> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default);
    }
}

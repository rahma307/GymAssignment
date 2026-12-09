namespace GymManagementSystem.ViewModels.MembershipViewModels
{
    public class MembershipViewModel
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = default!;
        public string MemberEmail { get; set; } = default!;
        public int PlanId { get; set; }
        public string PlanName { get; set; } = default!;
        public decimal PlanPrice { get; set; }
        public string StartDate { get; set; } = default!;
        public string EndDate { get; set; } = default!;
        public string Status { get; set; } = default!;
    }
}

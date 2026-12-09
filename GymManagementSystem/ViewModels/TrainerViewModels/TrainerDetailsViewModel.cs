namespace GymManagementSystem.ViewModels.TrainerViewModels
{
    public class TrainerDetailsViewModel : TrainerViewModel
    {
        public string Gender { get; set; } = default!;
        public string DateOfBirth { get; set; } = default!;
        public string Address { get; set; } = default!;
        public int SessionsCount { get; set; }
        public int UpcomingSessionsCount { get; set; }
    }
}

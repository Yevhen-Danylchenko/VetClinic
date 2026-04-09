namespace VetClinic.ViewModels
{
    public class AdminListViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? DoctorName { get; set; }
        public string? PatientName { get; set; }
        public bool IsActive { get; set; }
    }
}

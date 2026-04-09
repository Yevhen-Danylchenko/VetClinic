namespace VetClinic.ViewModels
{
    public class AdminEditViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? DoctorId { get; set; }
        public string? PatientId { get; set; }
    }
}

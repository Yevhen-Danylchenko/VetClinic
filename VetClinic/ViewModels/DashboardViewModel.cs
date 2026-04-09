namespace VetClinic.ViewModels
{
    public class DashboardViewModel
    {
        public TotalsViewModel Totals { get; set; } = new TotalsViewModel();
        public TodayViewModel Today { get; set; } = new TodayViewModel();
        public ThisMonthViewModel ThisMonth { get; set; } = new ThisMonthViewModel();
    }

    public class TotalsViewModel
    {
        public int ActiveDoctors { get; set; }
        public int TotalPatients { get; set; }
        public int TotalPets { get; set; }
        public int TotalAppointments { get; set; }
        public int TotalDiseases { get; set; }
        public int TotalTherapies { get; set; }
    }

    public class TodayViewModel
    {
        public int Total { get; set; }
        public int Scheduled { get; set; }
        public int Completed { get; set; }
        public int Cancelled { get; set; }
    }

    public class ThisMonthViewModel
    {
        public int Appointments { get; set; }
    }
}

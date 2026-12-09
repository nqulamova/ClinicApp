namespace ClinicApp.Data
{
    public class Doctor
    {
        public int DoctorId { get; set; }
        public string FullName { get; set; }
        public decimal Fee { get; set; }
        public int Experience { get; set; }
        public int SpecialtyId { get; set; }
        public string SpecialtyName { get; set; }
    }
}
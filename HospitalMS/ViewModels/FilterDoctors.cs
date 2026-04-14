namespace HospitalMS.ViewModels
{
    public class FilterDoctors
    {
        public string Name { get; set; }

        public string Specialization { get; set; }
        public int Page { get; set; } = 1;
    }
}

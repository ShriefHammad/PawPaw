namespace Core.Dtos.Doctors
{
    public class Doctor_Response_Dto
    {
        public string Id { get; set; } = string.Empty;
        public string Full_Name { get; set; } = string.Empty;
        public string? Profile_Photo { get; set; }
        public string Specialization { get; set; } = string.Empty;
        public string CV { get; set; } = string.Empty;
        public double? Average_Rating { get; set; }
        public IReadOnlyList<Vet_Availability_Response_Dto> Working_Hours { get; set; }
            = new List<Vet_Availability_Response_Dto>();
    }
}

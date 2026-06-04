namespace DAL.Models
{
    public class Pet_Owner : User
    {
        public ICollection<Pet> Pets { get; set; } = new HashSet<Pet>();
        public ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
        public ICollection<Vet_Rating> Vet_Ratings_Given { get; set; } = new HashSet<Vet_Rating>();
    }
}

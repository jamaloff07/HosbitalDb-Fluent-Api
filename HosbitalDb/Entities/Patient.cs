
namespace HosbitalDb.Entities
{
    public class Patient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int PhoneNumber { get; set; }
        public string Email { get; set; }

        public P_Card P_Card { get; set; }
        public ICollection<Appointment> Appointments { get; set; }


    }
}

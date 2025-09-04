namespace HosbitalDb.Entities
{
    public class P_Card
    {
        public int Id { get; set; }
        public int BloodType { get; set; }
        public string CardNumber { get; set; }
        public string CardName { get; set; }
        public string CardType { get; set; }


        public int PatientId { get; set; }
        public Patient Patient { get; set; }   
    }
}

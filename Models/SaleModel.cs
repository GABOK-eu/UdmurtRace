namespace lr3.Models
{
    public class SaleModel
    {
        public int Id { get; set; }
        public int RaceId { get; set; }
        public int SaleId { get; set; }
        public int StatusId { get; set; }
        public int ClientId { get; set; }



        public DateTime DepartureDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public decimal TicketPrice { get; set; }
        public string? ClientName { get; set; }
        public string? ClientSurname { get; set; }
        public string? ClientAddress { get; set; }
        public string? ClientPhone { get; set; }
        public string? Status { get; set; }
        public string? Notes { get; set; }
    }
}

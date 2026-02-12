using System.Xml.Linq;

namespace lr3.Models
{
    public class RaceModel
    {
        public int Id { get; set; }
        public DateTime DdepartureDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public decimal TicketPrice { get; set; }
        public string? Destination { get; set; }
        public string? Description { get; set; }


        public override string ToString()
        {
            return $"{Id} - {Destination} - {DdepartureDate.ToShortDateString()}";
        }
    }
}

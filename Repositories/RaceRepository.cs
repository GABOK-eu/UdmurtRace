using lr3.Models;
using MySql.Data.MySqlClient;

namespace lr3.Repositories
{

    public class RaceRepository
    {
        private readonly MySqlConnection _connection;
        public RaceRepository(MySqlConnection connection)
        {
            _connection = connection;
        }

        public bool Add(RaceModel race)
        {
            string query = "INSERT INTO races (departure_date, appointment_time, destination, ticket_price, description) VALUES (@departure_date, @appointment_time, @destination, @ticket_price, @description)";
            using (MySqlCommand cmd = new MySqlCommand(query, _connection))
            {
                cmd.Parameters.AddWithValue("@departure_date", race.DdepartureDate);
                cmd.Parameters.AddWithValue("@appointment_time", race.AppointmentTime);

                cmd.Parameters.AddWithValue("@destination", race.Destination);

                cmd.Parameters.AddWithValue("@ticket_price", race.TicketPrice);
                cmd.Parameters.AddWithValue("@description", race.Description);

                return cmd.ExecuteNonQuery() > 0;

            }
        }

        public bool Delete(int id)
        {
            string query = "DELETE FROM races WHERE id = @id";
            using (MySqlCommand cmd = new(query, _connection))
            {
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<RaceModel> GetAll()
        {
            string query = "SELECT id, departure_date, appointment_time, destination,  ticket_price, description FROM races";

            List<RaceModel> races = new List<RaceModel>();
            using (MySqlCommand cmd = new(query, _connection))
            {
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        RaceModel race = new RaceModel()
                        {
                            Id = reader.GetInt32("id"),
                            DdepartureDate = reader.GetDateTime("departure_date"),
                            AppointmentTime = reader.GetTimeSpan("appointment_time"),
                            Destination = reader.GetString("destination"),
                            Description = reader.GetString("description"),
                            TicketPrice = reader.GetDecimal("ticket_price")


                        };
                        races.Add(race);
                    }
                }
            }
            return races;
        }
        public RaceModel? Get(int raceId)
        {
            string query = "SELECT id, departure_date, appointment_time, destination,  ticket_price, description FROM races WHERE id = @raceId";
            using (MySqlCommand cmd = new(query, _connection))
            {
                cmd.Parameters.AddWithValue("@raceId", raceId);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        RaceModel race = new RaceModel
                        {
                            Id = reader.GetInt32("id"),
                            DdepartureDate = reader.GetDateTime("departure_date"),
                            AppointmentTime = reader.GetTimeSpan("appointment_time"),
                            Destination = reader.GetString("destination"),
                            Description = reader.GetString("description"),
                            TicketPrice = reader.GetDecimal("ticket_price")
                        };
                        return race;
                    }
                }
            }
            return null;
        }

        public bool Update(RaceModel race)
        {
            string qurey = "UPDATE races SET departure_date = @departureDate , appointment_time = @apointmentTime, destination = @destination,  ticket_price = @ticketPrice, description = @description WHERE id = @raceId";
            using (MySqlCommand cmd = new(qurey, _connection))
            {
                cmd.Parameters.AddWithValue("@raceId", race.Id);

                cmd.Parameters.AddWithValue("@departureDate", race.DdepartureDate);
                cmd.Parameters.AddWithValue("@apointmentTime", race.AppointmentTime);
                cmd.Parameters.AddWithValue("@destination", race.Destination);
                cmd.Parameters.AddWithValue("@ticketPrice", race.TicketPrice);
                cmd.Parameters.AddWithValue("@description", race.Description);

                return cmd.ExecuteNonQuery() > 0;
            }
        }


    }
}

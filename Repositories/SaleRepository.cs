using lr3.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lr3.Repositories
{
    public class SaleRepository
    {
        private readonly MySqlConnection _connection;
        public SaleRepository(MySqlConnection connection)
        {
            _connection = connection;
        }

        public List<SaleModelDatagrid> GetAll()
        {
            List<SaleModelDatagrid> sales = new List<SaleModelDatagrid>();
            string sql = "SELECT ts.id,r.id AS race_id, r.departure_date, r.appointment_time, r.ticket_price, c.name, c.surname, c.address, c.phone, s.name AS status, ts.notes FROM ticket_sales ts JOIN races r ON ts.race_id = r.id JOIN clients c ON ts.client_id = c.id JOIN statuses s ON ts.status_id = s.id;";

            using (MySqlCommand cmd = new MySqlCommand(sql, _connection))
            {
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        SaleModelDatagrid sale = new SaleModelDatagrid()
                        {
                            Id = reader.GetInt32("id"),
                            RaceId = reader.GetInt32("race_id"),
                            DepartureDate = reader.GetDateTime("departure_date"),
                            AppointmentTime = reader.GetTimeSpan("appointment_time"),
                            TicketPrice = reader.GetDecimal("ticket_price"),
                            ClientName = reader.GetString("name"),
                            ClientSurname = reader.GetString("surname"),
                            ClientAddress = reader.GetString("address"),
                            ClientPhone = reader.GetString("phone"),
                            Status = reader.GetString("status"),
                            Notes = reader.GetString("notes")
                        };
                        sales.Add(sale);
                    }
                }
            }
            return sales;
        }
        public bool Delete(int saleId)
        {
            string sql = "DELETE FROM ticket_sales WHERE id = @saleId";
            using (MySqlCommand cmd = new MySqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("@saleId", saleId);

                int rowsDeleted = cmd.ExecuteNonQuery();
                return rowsDeleted > 0;
            }
        }

        public bool Add(SaleModel sale)
        {
            string sql = "INSERT INTO ticket_sales (client_id, status_id, race_id, notes) VALUES (@client_id, @status_id, @race_id, @notes)";
            using (MySqlCommand cmd = new MySqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("@client_id", sale.ClientId);
                cmd.Parameters.AddWithValue("@status_id", sale.StatusId);
                cmd.Parameters.AddWithValue("@race_id", sale.RaceId);

                cmd.Parameters.AddWithValue("@notes", sale.Notes);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        
        public SaleModel? Get(int saleId)
        {
            string sql = "SELECT ts.client_id, ts.status_id, r.id AS race_id, r.departure_date, r.appointment_time, r.ticket_price, c.name, c.surname, c.address, c.phone, s.name AS status, ts.notes FROM ticket_sales ts JOIN races r ON ts.race_id = r.id JOIN clients c ON ts.client_id = c.id JOIN statuses s ON ts.status_id = s.id WHERE ts.id = @saleId;";
            using (MySqlCommand cmd = new MySqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("@saleId", saleId);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        SaleModel sale = new SaleModel
                        {
                            Id = saleId,
                            RaceId = reader.GetInt32("race_id"),
                            StatusId = reader.GetInt32("status_id"),
                            ClientId = reader.GetInt32("client_id"),
                            Notes = reader.GetString("notes"),
                            DepartureDate = reader.GetDateTime("departure_date"),
                            AppointmentTime = reader.GetTimeSpan("appointment_time"),
                            TicketPrice = reader.GetDecimal("ticket_price"),
                            ClientName = reader.GetString("name"),
                            ClientSurname = reader.GetString("surname"),
                            ClientAddress = reader.GetString("address"),
                            ClientPhone = reader.GetString("phone"),
                            Status = reader.GetString("status"),
                        };
                        return sale;
                    }
                }
                return null;

            }
        }
        public bool Update(SaleModel sale)
        {
            string qurey = "UPDATE ticket_sales SET client_id = @clientId, status_id = @statusId, race_id = @raceId, notes = @notes WHERE id = @saleId";
            using (MySqlCommand cmd = new(qurey, _connection))
            {
                cmd.Parameters.AddWithValue("@saleId", sale.Id);

                cmd.Parameters.AddWithValue("@clientId", sale.ClientId);
                cmd.Parameters.AddWithValue("@statusId", sale.StatusId);
                cmd.Parameters.AddWithValue("@raceId", sale.RaceId);
                cmd.Parameters.AddWithValue("@notes", sale.Notes);
                
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<StatusModel> GetAllStatuses()
        {
            List<StatusModel> statuses = new List<StatusModel>();
            string sql = "SELECT id, name FROM statuses;";

            using (MySqlCommand cmd = new MySqlCommand(sql, _connection))
            {
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        StatusModel status = new StatusModel()
                        {
                            Id = reader.GetInt32("id"),
                            Name = reader.GetString("name")
                        };
                        statuses.Add(status);
                    }
                }
            }
            return statuses;
        }

    }
}

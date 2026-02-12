using lr3.Forms;
using lr3.Models;
using lr3.Repositories;

namespace lr3.Forms
{
    public partial class AddRaceForm : Form
    {
        private readonly RaceRepository _raceRepository;
        public AddRaceForm(RaceRepository raceRepository)
        {
            InitializeComponent();
            _raceRepository = raceRepository;
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            DateTime date = this.departureDate.Value.Date;
            TimeSpan time = this.appontmentTime.Value.TimeOfDay;
            string destination = this.destinationInput.Text;
            decimal price = this.ticketPriceInput.Value;
            string description = this.descriptionInput.Text;

            try
            {
                RaceModel race = new()
                {
                    DdepartureDate = date,
                    AppointmentTime = time,
                    Description = description,
                    Destination = destination,
                    TicketPrice = price,
                };
                _raceRepository.Add(race);
                MessageBox.Show("Запись успешно добавлена");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добвлении записи: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void destinationInput_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

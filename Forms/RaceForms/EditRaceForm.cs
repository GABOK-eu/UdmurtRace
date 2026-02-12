using lr3.Models;
using lr3.Repositories;

namespace lr3.Forms.Race
{
    public partial class EditRaceForm : Form
    {
        private readonly RaceRepository _raceRepository;
        RaceModel? race;
        public EditRaceForm(RaceRepository raceRepository, int raceId)
        {
            InitializeComponent();
            _raceRepository = raceRepository;
            try
            {
                race = _raceRepository.Get(raceId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (race != null)
            {
                this.departureDate.Value = race.DdepartureDate;
                this.descriptionInput.Text = race.Description;
                this.destinationInput.Text = race.Destination;
                this.ticketPriceInput.Value = race.TicketPrice;
                TimeSpan time = this.appontmentTime.Value.TimeOfDay;
                time = race.AppointmentTime;

            }
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            DateTime departureDate = this.departureDate.Value;
            string description = this.descriptionInput.Text;
            string destination = this.destinationInput.Text;
            decimal ticketPrice = this.ticketPriceInput.Value;
            TimeSpan time = this.appontmentTime.Value.TimeOfDay;
            if (departureDate <= DateTime.MinValue && string.IsNullOrWhiteSpace(description) && string.IsNullOrWhiteSpace(destination) && ticketPrice <= 0)
            {
                MessageBox.Show("Не все поля ввода заполнены", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (race != null) {
                    race.TicketPrice = ticketPrice;
                    race.DdepartureDate = departureDate;
                    race.Description = description;
                    race.Destination = destination;
                    race.AppointmentTime = time;

                    _raceRepository.Update(race);
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при редактировании записи: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
}

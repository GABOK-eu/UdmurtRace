using lr3.Models;
using lr3.Repositories;

namespace lr3.Forms.SalesForms
{
    public partial class AddSaleForm : Form
    {
        private readonly SaleRepository _saleRepository;
        private readonly RaceRepository _raceRepository;
        private readonly ClientRepository _clientRepository;
        public AddSaleForm(

            SaleRepository saleRepository,
            RaceRepository raceRepository,
            ClientRepository clientRepository

            )
        {

            InitializeComponent();
            _saleRepository = saleRepository;
            _raceRepository = raceRepository;
            _clientRepository = clientRepository;

            LoadComboBoxes();

        }

        private void LoadComboBoxes()
        {
            try
            {

                List<StatusModel> statuses = _saleRepository.GetAllStatuses();
                List<ClientModel> clients = _clientRepository.GetAll();
                List<RaceModel> races = _raceRepository.GetAll();

                statusesCombo.DataSource = statuses;
                clientsCombo.DataSource = clients;
                racesCombo.DataSource = races;

                clientsCombo.ValueMember = "Id";
                clientsCombo.DisplayMember = "";

                racesCombo.ValueMember = "Id";
                racesCombo.DisplayMember = "";




                statusesCombo.ValueMember = "Id";
                statusesCombo.DisplayMember = "Name";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void addBtn_Click(object sender, EventArgs e)
        {

            ClientModel selectedClient = (ClientModel)clientsCombo.SelectedItem!;

            int clientId = selectedClient.Id;
            int statusId = ((StatusModel)statusesCombo.SelectedItem!).Id;
            int raceId = 0;

            if (racesCombo.SelectedItem != null)
            {
                raceId = Convert.ToInt32(racesCombo.SelectedItem.ToString().Substring(0, 1));
            }

            string notes = notesInput.Text;

            try
            {
                SaleModel sale = new()
                {
                    ClientId = clientId,
                    StatusId = statusId,
                    Notes = notes,
                    RaceId = raceId
                };

                _saleRepository.Add(sale);
                MessageBox.Show("Запись успешно добавлена");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении записи: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void racesCombo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

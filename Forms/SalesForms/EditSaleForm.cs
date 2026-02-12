using lr3.Models;
using lr3.Repositories;

namespace lr3.Forms.SalesForms
{
    public partial class EditSaleForm : Form
    {

        private readonly SaleRepository _saleRepository;
        private readonly RaceRepository _raceRepository;
        private readonly ClientRepository _clientRepository;

        SaleModel? sale;
        public EditSaleForm(SaleRepository saleRepository, RaceRepository raceRepository, ClientRepository clientRepository, int saleId)
        {
            InitializeComponent();
            _saleRepository = saleRepository;
            _raceRepository = raceRepository;
            _clientRepository = clientRepository;

            LoadComboBoxes();
            try
            {
                sale = _saleRepository.Get(saleId);
                if (sale != null)
                {
                    statusesCombo.SelectedValue = sale.StatusId;
                    clientsCombo.SelectedValue = sale.ClientId;
                    racesCombo.SelectedValue = sale.RaceId;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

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
                raceId = ((RaceModel)racesCombo.SelectedItem!).Id;
            }

            string notes = notesInput.Text;

            try
            {
                SaleModel updatedSale = new()
                {
                    Id = sale!.Id,
                    ClientId = clientId,
                    StatusId = statusId,
                    Notes = notes,
                    RaceId = raceId
                };

                _saleRepository.Update(updatedSale);
                MessageBox.Show("Запись успешно обновлена");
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

using lr3.Forms.ClientForms;
using lr3.Forms.SalesForms;
using lr3.Repositories;
using MySql.Data.MySqlClient;

namespace lr3
{
    public partial class MainForm : Form
    {
        private readonly MySqlConnection _connection;
        public MainForm(MySqlConnection connection)
        {
            InitializeComponent();
            _connection = connection;
        }
        private void btnRaces_Click(object sender, EventArgs e)
        {
            RaceRepository raceRepository = new(_connection);
            RaceForm raceForm = new RaceForm(raceRepository);
            raceForm.ShowDialog();
        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            ClientRepository clientRepository = new(_connection);
            ClientForm clientForm = new(clientRepository);
            clientForm.ShowDialog();
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            SaleRepository saleRepository = new(_connection);
            ClientRepository clientRepository = new(_connection);
            RaceRepository raceRepository = new(_connection);
            SaleForm saleForm = new(saleRepository, raceRepository, clientRepository);
            saleForm.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}

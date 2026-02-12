using lr3.Models;
using lr3.Repositories;

namespace lr3.Forms.ClientForms
{
    public partial class ClientForm : Form
    {
        private readonly ClientRepository _clientRepository;
        public ClientForm(ClientRepository clientRepository)
        {
            InitializeComponent();
            _clientRepository = clientRepository;
            LoadClients();
        }

        private void refreshBtn_Click(object sender, EventArgs e)
        {
            LoadClients();
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            AddClientForm addClientForm = new(_clientRepository);
            addClientForm.ShowDialog();
            if (addClientForm.DialogResult == DialogResult.OK)
            {
                LoadClients();
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 1)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                var raceId = selectedRow.Cells["Id"].Value;

                if (raceId != null && int.TryParse(raceId.ToString(), out int id))
                {
                    try
                    {
                        _clientRepository.Delete(id);
                        LoadClients();
                        MessageBox.Show("Успешно удалено");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
        }

        private void editBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 1)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                object clientId = selectedRow.Cells["Id"].Value;

                if (clientId != null && int.TryParse(clientId.ToString(), out int id))
                {
                    EditClientForm form = new EditClientForm(_clientRepository, id);
                    form.ShowDialog();
                    if (form.DialogResult == DialogResult.OK)
                    {
                        LoadClients();
                    }
                }
            }
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dataGridView1.Rows[e.RowIndex].Selected = true;
            }
        }
        private void LoadClients()
        {
            List<ClientModel> clients = _clientRepository.GetAll();
            dataGridView1.DataSource = null;

            dataGridView1.DataSource = clients;
        }
    }
}

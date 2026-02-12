using lr3.Models;
using lr3.Repositories;
using System.Data.Common;

namespace lr3.Forms.SalesForms
{
    public partial class SaleForm : Form
    {
        private readonly SaleRepository _saleRepository;
        private readonly RaceRepository _raceRepository;
        private readonly ClientRepository _clientRepository;


        public SaleForm(SaleRepository saleRepository, RaceRepository raceRepository, ClientRepository clientRepository)
        {
            InitializeComponent();
            _saleRepository = saleRepository;
            _raceRepository = raceRepository;
            _clientRepository = clientRepository;

            LoadSales();
        }

        private void refreshBtn_Click(object sender, EventArgs e)
        {
            LoadSales();
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            AddSaleForm addSaleForm = new(_saleRepository, _raceRepository, _clientRepository);
            addSaleForm.ShowDialog();
            if (addSaleForm.DialogResult == DialogResult.OK)
            {
                LoadSales();
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 1)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                object saleId = selectedRow.Cells["Id"].Value;

                if (saleId != null && int.TryParse(saleId.ToString(), out int id))
                {
                    try
                    {
                        _saleRepository.Delete(id);
                        LoadSales();
                        MessageBox.Show("Запись удалена");

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления записи: " + ex.Message);
                    }
                }
            }
        }

        private void editBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 1)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                object saleId = selectedRow.Cells["Id"].Value;

                if (saleId != null && int.TryParse(saleId.ToString(), out int id))
                {
                    EditSaleForm editSaleForm = new(_saleRepository, _raceRepository, _clientRepository, id);

                    editSaleForm.ShowDialog();
                    if (editSaleForm.DialogResult == DialogResult.OK)
                    {
                        LoadSales();
                    }
                }
            }
        }
        private void LoadSales()
        {
            List<SaleModelDatagrid> sales = _saleRepository.GetAll();
            sales = sales.OrderBy(s => s.Id).ToList();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = sales;
        }


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dataGridView1.Rows[e.RowIndex].Selected = true;
            }
        }

       
    }
}

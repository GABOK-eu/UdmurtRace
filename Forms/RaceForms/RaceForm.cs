using lr3.Forms;
using lr3.Forms.Race;
using lr3.Models;
using lr3.Repositories;

namespace lr3
{

    public partial class RaceForm : Form
    {
        private readonly RaceRepository _raceRepository;
        public RaceForm(RaceRepository raceRepository)
        {
            InitializeComponent();
            _raceRepository = raceRepository;
            LoadRaces();
        }


        private void LoadRaces()
        {
            List<RaceModel> races = _raceRepository.GetAll();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = races;
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            AddRaceForm addRaceForm = new(_raceRepository);
            addRaceForm.ShowDialog();
            if (addRaceForm.DialogResult == DialogResult.OK)
            {
                LoadRaces();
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
                        _raceRepository.Delete(id);
                        LoadRaces();
                        MessageBox.Show("Успешно удалено");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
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
        private void refreshBtn_Click(Object sender, EventArgs e)
        {
            LoadRaces();
        }

        private void editBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 1)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                object raceId = selectedRow.Cells["Id"].Value;

                if (raceId != null && int.TryParse(raceId.ToString(), out int id))
                {
                    EditRaceForm form = new EditRaceForm(_raceRepository, id);
                    form.ShowDialog();
                    if (form.DialogResult == DialogResult.OK)
                    {
                        MessageBox.Show("Запись успешно изменена");
                        LoadRaces();
                    }
                }
            }
        }
    }
}

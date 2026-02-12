using lr3.Models;
using lr3.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lr3.Forms.ClientForms
{
    public partial class AddClientForm : Form
    {
        private readonly ClientRepository _clientRepository;
        public AddClientForm(ClientRepository clientRepository)
        {
            InitializeComponent();
            _clientRepository = clientRepository;
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            try
            {
                ClientModel clientModel = new ClientModel()
                {
                    Name = nameInput.Text,
                    Address = addressInput.Text,
                    Phone = phoneInput.Text,
                    Surname = surnameInput.Text,
                    Patronymic = patronymicInput.Text,
                    Email = emailInput.Text,

                };
                _clientRepository.Add(clientModel);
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}

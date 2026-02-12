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
    public partial class EditClientForm : Form
    {
        private readonly ClientRepository _clientRepository;
        ClientModel? client;
        public EditClientForm(ClientRepository clientRepository, int clientId)
        {
            InitializeComponent();
            _clientRepository = clientRepository;

            try
            {
                client = _clientRepository.Get(clientId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (client != null)
            {
                nameInput.Text = client.Name;
                surnameInput.Text = client.Surname;
                patronymicInput.Text = client.Patronymic;
                phoneInput.Text = client.Phone;
                addressInput.Text = client.Address;
                emailInput.Text = client.Email;
            }


        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            string name = nameInput.Text;
            string surname = surnameInput.Text;
            string patronymic = patronymicInput.Text;
            string phone = phoneInput.Text;
            string address = addressInput.Text;
            string email = emailInput.Text;

            try
            {
                if (client != null)
                {
                    client.Name = name;
                    client.Surname = surname;
                    client.Patronymic = patronymic;
                    client.Phone = phone;
                    client.Address = address;
                    client.Email = email;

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

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;
using Aleksandrov_Lab_7.Lab7;


namespace Aleksandrov_Lab_7
{
    public partial class Form1 : Form
    {
        Model1 model = new Model1();


        public Form1()
        {

            InitializeComponent();
        }
        private void StartLoadData()
        {
            model.Users.Load();
           // role_NameComboBox.DataSource = model.Roles.ToList();
            usersBindingSource.DataSource = model.Users.Local.ToBindingList();
        }
        private void SaveData()
        {
            try
            {
                Validate();
                usersBindingSource.EndEdit();
                usersBindingSource.ResetBindings(true);
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                StartLoadData();
            }
        }

        private void first_NameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void loginTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void passwordTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        private void usersBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        private void passwordLabel_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StartLoadData();
        }

        private void role_NameComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void usersBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            SaveData();
        }

        private void bindingNavigatorDeleteItem_Click_1(object sender, EventArgs e)
        {
            SaveData();
        }

        private void rolesDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void usersDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void usersBindingNavigator_RefreshItems(object sender, EventArgs e)
        {

        }
    }
}
    

    


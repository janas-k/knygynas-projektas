using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KnygynasProjektas
{
    public partial class UCAdminUsers : UserControl
    {
        public UCAdminUsers()
        {
            InitializeComponent();
            insertUserTypeComboBox.SelectedIndex = 0;


            ReadUserTable users = new ReadUserTable();
            List<UserInfo> usersFromTable = users.Read();

            dataGridView1.DataSource = usersFromTable;
        }

        private void insertNewUserButton_Click(object sender, EventArgs e)
        {
            string name = insertUsernameText.Text;
            string password = insertPasswordText.Text;
            string userType = insertUserTypeComboBox.Text;

            InsertUser newUser = new InsertUser(name, password, userType);
            newUser.Execute();
            MessageBox.Show("Naujas vartotojas sukurtas");
        }


        //private void addUsersRadioButton_CheckedChanged_1(object sender, EventArgs e)
        //{
        //    SwitchAdminWindow.Invoke("Users");
        //}

        //private void groupRadioButton_CheckedChanged_1(object sender, EventArgs e)
        //{
        //    SwitchAdminWindow.Invoke("Groups");
        //}

        //private void storeControlRadioButton_CheckedChanged_1(object sender, EventArgs e)
        //{
        //    SwitchAdminWindow.Invoke("Merch");
        //}

        //private void logOffButton_Click_1(object sender, EventArgs e)
        //{
        //    SwitchAdminWindow.Invoke("Login");
        //}
    }
}

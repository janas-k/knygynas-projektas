using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KnygynasProjektas
{
    public partial class NewUserForm : Form
    {
        public NewUserForm()
        {
            InitializeComponent();
            insertUserTypeComboBox.SelectedIndex = 0;

            this.DialogResult = DialogResult.Cancel;
        }

        private void insertNewUserButton_Click(object sender, EventArgs e)
        {
            UserInfo newUser = new UserInfo();

            newUser.UserName = insertUsernameText.Text;
            newUser.UserType = insertUserTypeComboBox.Text;

            newUser.Salt = Guid.NewGuid().ToString();
            string password = insertPasswordText.Text;

            newUser.PasswordHash = Password.ComputeHash(password, newUser.Salt);


            InsertUser insertUser = new InsertUser(newUser);
            insertUser.Execute();
            MessageBox.Show("Naujas vartotojas sukurtas");

            this.DialogResult = DialogResult.OK;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}

using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KnygynasProjektas
{
    public partial class EditUserForm : Form
    {
        private UserInfo _userToEdit;

        public EditUserForm(UserInfo user)
        {
            _userToEdit = user;

            InitializeComponent();

            editUsernameText.Text = _userToEdit.UserName;
            editinsertUserTypeComboBox.Text = _userToEdit.UserType;



            this.DialogResult = DialogResult.Cancel;
        }


        private void editUserButton_Click(object sender, EventArgs e)
        {
            _userToEdit.UserName = editUsernameText.Text;
            _userToEdit.UserType = editinsertUserTypeComboBox.Text;

            UpdateUser updatedUser = new UpdateUser(_userToEdit);
            updatedUser.Execute();
            MessageBox.Show("Vartotojo duomenys pakeisti");

            this.DialogResult = DialogResult.OK;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}

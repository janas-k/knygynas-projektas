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

            RefreshUserTable();
        }


        public void RefreshUserTable()
        {
            ReadUserTable users = new ReadUserTable();
            List<UserInfo> usersFromTable = users.Read();

            usersDataGridView.DataSource = usersFromTable;
            usersDataGridView.Columns[1].Visible = false;   // no password in table

        }

        private void newUserButton_Click(object sender, EventArgs e)
        {
            NewUserForm form = new NewUserForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshUserTable();
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (usersDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nepasirinktas joks vartotojas");
                return;
            }

            string? selectedUserName = usersDataGridView.SelectedRows[0].Cells[2].Value.ToString();

            if (MessageBox.Show($"Pašalinti vartotoją \"{selectedUserName}\" ?", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                string? selectedUserIDString = usersDataGridView.SelectedRows[0].Cells[0].Value.ToString();
                int selectedUserID = Convert.ToInt32(selectedUserIDString);
                
                DeleteUser userToDelete = new DeleteUser(selectedUserID);
                userToDelete.Execute();

                RefreshUserTable();
            }

        }

        private void editUserButton_Click(object sender, EventArgs e)
        {
            UserInfo user = new UserInfo();

            if (usersDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nepasirinktas joks vartotojas");
                return;
            }

            string selectedUserIDString = usersDataGridView.SelectedRows[0].Cells[0].Value.ToString();
            string selectedUserName = usersDataGridView.SelectedRows[0].Cells[2].Value.ToString();
            string selectedUserType = usersDataGridView.SelectedRows[0].Cells[3].Value.ToString();

            user.ID = Convert.ToInt32(selectedUserIDString);
            user.UserName = selectedUserName;
            user.UserType = selectedUserType;

            EditUserForm form = new EditUserForm(user);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshUserTable();
            }
        }

        private void usersDataGridView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            usersDataGridView.ClearSelection();
        }
    }
}

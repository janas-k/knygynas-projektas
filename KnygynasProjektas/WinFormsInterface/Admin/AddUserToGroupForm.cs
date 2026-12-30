using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KnygynasProjektas
{
    public partial class AddUserToGroupForm : Form
    {
        private string _groupName;
        public AddUserToGroupForm(string group)
        {
            _groupName = group;
            InitializeComponent();
            RefreshUsersTable(_groupName);

            this.DialogResult = DialogResult.Cancel;
        }


        private void RefreshUsersTable(string groupName)
        {
            SelectUsersNotInGroup users = new SelectUsersNotInGroup(groupName);
            List<UserInfo> usersFromTable = users.Read();

            //MessageBox.Show(usersFromTable.ToString());

            usersDataGridView.DataSource = usersFromTable;
            if (usersFromTable == null) return;

            usersDataGridView.Columns[0].Visible = false;  // ID
            usersDataGridView.Columns[1].Visible = false;  // password
            usersDataGridView.Columns[3].Visible = false;  // user type

            usersDataGridView.Columns[2].HeaderText = "Vardas";
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void addUserButton_Click(object sender, EventArgs e)
        {
            if (usersDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nepasirinktas joks vartotojas");
                return;
            }

            string? selectedUser = usersDataGridView.SelectedRows[0].Cells[0].Value.ToString();
            int selectedUserID = Convert.ToInt32(selectedUser);

            AddUserToGroup insertUser = new AddUserToGroup(selectedUserID, _groupName);
            insertUser.Execute();

            this.DialogResult = DialogResult.OK;
        }

        private void usersDataGridView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            usersDataGridView.ClearSelection();
        }
    }
}






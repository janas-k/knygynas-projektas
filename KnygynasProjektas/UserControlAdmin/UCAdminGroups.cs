using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KnygynasProjektas
{
    public partial class UCAdminGroups : UserControl
    {
        public UCAdminGroups()
        {
            InitializeComponent();

            RefreshGroupTable();
        }

        public void RefreshGroupTable()
        {
            ReadGroupsFromTable groups = new ReadGroupsFromTable();
            List<GroupInfo> groupsFromDB = groups.Read();

            groupsDataGridView.DataSource = groupsFromDB;
        }


        private void groupsDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string? groupName = groupsDataGridView.SelectedRows[0].Cells[1].Value.ToString();

            if (groupName == null) return;

            RefreshGroupUsersTable(groupName);
        }

        private void createGroupButton_Click(object sender, EventArgs e)
        {
            CreateGroupForm form = new CreateGroupForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshGroupTable();
            }
        }

        private void deleteGroupButton_Click(object sender, EventArgs e)
        {
            if (groupsDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nepasirinkta jokia grupė");
                return;
            }
            string? groupName = groupsDataGridView.SelectedRows[0].Cells[1].Value.ToString();

            DeleteGroup newGroup = new DeleteGroup(groupName);
            newGroup.Execute();
            RefreshGroupTable();

            MessageBox.Show("Grupė pašalinta");
        }

        public void RefreshGroupUsersTable(string groupName)
        {
            ReadGroupUserTable users = new ReadGroupUserTable(groupName);
            List<UserInfo> usersFromTable = users.Read();

            //MessageBox.Show(usersFromTable.ToString());

            groupUsersDataGridView.DataSource = usersFromTable;
            if (usersFromTable == null) return;

            groupUsersDataGridView.Columns[0].Visible = false;  // ID
            groupUsersDataGridView.Columns[1].Visible = false;  // password
            groupUsersDataGridView.Columns[3].Visible = false;  // user type

            groupUsersDataGridView.Columns[2].HeaderText = "Vardas";
        }


        private void groupsDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string? groupName = groupsDataGridView.SelectedRows[0].Cells[1].Value.ToString();

            if (groupName == null) return;

            RefreshGroupUsersTable(groupName);
        }

        private void removeUserButton_Click(object sender, EventArgs e)
        {
            if (groupsDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nepasirinkta jokia grupė");
                return;
            }

            if (groupUsersDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nepasirinktas joks vartotojas");
                return;
            }

            string? groupName = groupsDataGridView.SelectedRows[0].Cells[1].Value.ToString();

            string? selectedUser = groupUsersDataGridView.SelectedRows[0].Cells[0].Value.ToString();
            int selectedUserID = Convert.ToInt32(selectedUser);

            RemoveUserFromGroup newGroup = new RemoveUserFromGroup(selectedUserID, groupName);
            newGroup.Execute();

            RefreshGroupUsersTable(groupName);
            RefreshGroupTable();
        }

        private void groupsDataGridView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            groupsDataGridView.ClearSelection();
        }

        private void groupUsersDataGridView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            groupUsersDataGridView.ClearSelection();
        }

        private void addUserToGroupButton_Click(object sender, EventArgs e)
        {
            if (groupsDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nepasirinkta jokia grupė");
                return;
            }

            string? groupName = groupsDataGridView.SelectedRows[0].Cells[1].Value.ToString();

            AddUserToGroupForm form = new AddUserToGroupForm(groupName);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshGroupUsersTable(groupName);
                RefreshGroupTable();
            }
        }
    }
}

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
        }

        private void UCAdminGroups_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int idToRemove = Convert.ToInt32(textBox1.Text);
            DeleteUser userToRemove = new DeleteUser(idToRemove);
            userToRemove.Execute();

            MessageBox.Show("Deleted");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string groupName = textBoxGroupName.Text;
            CreateGroup newGroup = new CreateGroup(groupName);
            newGroup.Execute();

            MessageBox.Show("Group made");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string groupName = textBoxGroupName.Text;
            DeleteGroup newGroup = new DeleteGroup(groupName);
            newGroup.Execute();

            MessageBox.Show("Group removed");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string groupName = textBoxGroupName.Text;
            AddUserToGroup newGroup = new AddUserToGroup(1, groupName);
            newGroup.Execute();

            MessageBox.Show("Added");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string groupName = textBoxGroupName.Text;
            RemoveUserFromGroup newGroup = new RemoveUserFromGroup(1, groupName);
            newGroup.Execute();

            MessageBox.Show("Removed");
        }
    }
}

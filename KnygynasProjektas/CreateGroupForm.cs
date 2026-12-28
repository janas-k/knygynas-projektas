using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KnygynasProjektas
{
    public partial class CreateGroupForm : Form
    {
        public CreateGroupForm()
        {
            InitializeComponent();

            this.DialogResult = DialogResult.Cancel;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void createGroupButton_Click(object sender, EventArgs e)
        {
            string groupName = groupNameText.Text;
            int discount = Convert.ToInt32(discountNumericUpDown.Value);
            CreateGroup newGroup = new CreateGroup(groupName, discount);
            newGroup.Execute();
            MessageBox.Show("Grupė sukurta");

            this.DialogResult = DialogResult.OK;
        }
    }
}

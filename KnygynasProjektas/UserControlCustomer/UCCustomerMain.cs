using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KnygynasProjektas
{
    public partial class UCCustomerMain : UserControl, ISwitchMainWindow
    {
        public event Action<string>? SwitchMainWindow;
        public UCCustomerMain()
        {
            InitializeComponent();

            storeControlRadioButton.Checked = true;
        }

        private void storeControlRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            ucCustomerProducts1.Show();
            ucCustomerCart1.Hide();
        }

        private void cartRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            ucCustomerProducts1.Hide();
            ucCustomerCart1.Show();
        }

        private void logOffButton_Click(object sender, EventArgs e)
        {
            SwitchMainWindow("Login");
        }
    }
}

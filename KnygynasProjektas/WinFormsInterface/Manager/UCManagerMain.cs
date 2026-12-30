using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KnygynasProjektas
{
    public partial class UCManagerMain : UserControl, ISwitchMainWindow
    {
        public event Action<string>? SwitchMainWindow;
        public UCManagerMain()
        {
            InitializeComponent();

            groupRadioButton.Checked = true;
        }

        private void groupRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            ucManagerGroups1.Show();
            ucManagerProducts1.Hide();
        }

        private void productsRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            ucManagerGroups1.Hide();
            ucManagerProducts1.Show();
        }

        private void logOffButton_Click(object sender, EventArgs e)
        {
            SwitchMainWindow("Login");
        }
    }
}

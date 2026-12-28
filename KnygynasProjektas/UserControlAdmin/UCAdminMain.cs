using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KnygynasProjektas
{
    public partial class UCAdminMain : UserControl, ISwitchMainWindow
    {
        public event Action<string>? SwitchMainWindow;
        private List<UserControl> _adminWindows = new List<UserControl>();
        public UCAdminMain()
        {
            InitializeComponent();

            _adminWindows.Add(ucAdminUsers1);
            _adminWindows.Add(ucAdminGroups1);
            _adminWindows.Add(ucAdminProducts1);
            _adminWindows.Add(ucAdminSettings1);

            adminUsersRadioButton.Checked = true;
        }

        private void HideAllWindows()
        {
            foreach (UserControl window in _adminWindows)
            {
                window.Hide();
            }
        }

        private void addUsersRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            HideAllWindows();
            ucAdminUsers1.Show();
            ucAdminUsers1.RefreshUserTable();
        }

        private void groupRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            HideAllWindows();
            ucAdminGroups1.Show();
            ucAdminGroups1.RefreshGroupTable();
            ucAdminGroups1.RefreshGroupUsersTable(null);
        }

        private void storeControlRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            HideAllWindows();
            ucAdminProducts1.Show();
        }

        private void logOffButton_Click(object sender, EventArgs e)
        {
            SwitchMainWindow("Login");
        }

        private void adminSettingsRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            HideAllWindows();
            ucAdminSettings1.Show();
        }
    }
}

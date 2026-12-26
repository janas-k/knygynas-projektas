using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KnygynasProjektas
{
    public partial class UCLogin : UserControl, ISwitchMainWindow
    {
        public event Action<string>? SwitchMainWindow;

        public UCLogin()
        {
            InitializeComponent();
        }

        private void ClearFormFields()
        {
            usernameText.Clear();
            passwordText.Clear();
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            string username = usernameText.Text;
            string password = passwordText.Text;
            string outputMessage = LoginProcess.Check(username, password, DBFile.ConnectionString);

            switch (outputMessage)
            {
                case "Administratorius":
                    ClearFormFields();
                    SwitchMainWindow("AdminMain");
                    break;
                case "Vadybininkas":
                    ClearFormFields();
                    SwitchMainWindow("ManagerMain");
                    break;
                case "Klientas":
                    ClearFormFields();
                    SwitchMainWindow("CustomerMain");
                    break;
                default:
                    MessageBox.Show(outputMessage);
                    break;
            }

        }
    }
}

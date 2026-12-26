namespace KnygynasProjektas
{
    public partial class MainForm : Form
    {
        private List<ISwitchMainWindow> _formWindows = new List<ISwitchMainWindow>();
        public MainForm()
        {

            InitializeComponent();

            _formWindows.Add(ucLogin1);
            _formWindows.Add(ucAdminMain1);
            _formWindows.Add(ucManagerMain1);
            _formWindows.Add(ucCustomerMain1);


            foreach (ISwitchMainWindow window in _formWindows)
            {
                window.SwitchMainWindow += SwitchWindowView;
            }


            HideAllWindows();
            ucLogin1.Show();
        }

        private void HideAllWindows()
        {
            foreach (UserControl window in _formWindows)
            {
                window.Hide();
            }
        }

        public void SwitchToLogin()
        {
            HideAllWindows();
            ucLogin1.Show();
        }
        public void SwitchWindowView(string nextWindow)
        {
            HideAllWindows();

            switch (nextWindow)
            {
                case "AdminMain":
                    ucAdminMain1.Show();
                    break;
                case "ManagerMain":
                    ucManagerMain1.Show();
                    break;
                case "CustomerMain":
                    ucCustomerMain1.Show();
                    break;
                case "Login":
                    ucLogin1.Show();
                    break;
            }
        }

    }
}

public interface ISwitchMainWindow
{
    public event Action<string>? SwitchMainWindow;
    //private void ClearFormFields() { }  --  IMPLEMENT?
}
using System.Data;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using System.Xml.Linq;
using static ReadUserTable;

namespace KnygynasProjektas
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.

            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}


public static class LoginProcess
{
    public static string Check(string username, string password, string connection)
    {
        CheckLoginInfo checkLogin = new CheckLoginInfo(username, password);

        List<UsernamePassword> userList = checkLogin.Read();

        if (userList.Count == 0)
            return "Tokio vartotojo nėra";
        else
        {
            if (userList[0].Password == password)
                return userList[0].UserType;   // Administratorius / Vadybininkas / Klientas
            else
                return "Neteisingas slaptažodis";
        }
    }
}

public static class DBFile
{
    public static string ConnectionString { get; private set; } = @"Data Source = C:\Sync\VIKO_VStudio\OOP_PR\vartotojai.db;FailIfMissing = True";

    public static void Change()
    {
        ConnectionString = "new";
    }
}


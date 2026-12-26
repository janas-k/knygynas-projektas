using System.Data.SQLite;

public class InsertUser : ModifyDatabase
{
    private string _name, _password, _userType;

    public InsertUser(string name, string password, string type)
    {
        _SQLQuery = "INSERT INTO vartotojai (username,password,type) VALUES (@username,@password,@type)";
        _name = name;
        _password = password;
        _userType = type;
    }

    protected override void RunCommand(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@username", _name);
        command.Parameters.AddWithValue("@password", _password);
        command.Parameters.AddWithValue("@type", _userType);

        command.ExecuteNonQuery();
    }
}

using System.Data.SQLite;

public class CheckLoginInfo : ReadFromDatabase<UsernamePassword>
{
    private string _username;
    public CheckLoginInfo(string username, string password)
    {
        _username = username;
        _SQLQuery = $"SELECT * FROM vartotojai WHERE username = @UsernameParam";
    }

    protected override List<UsernamePassword> ReadData(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@UsernameParam", _username);
        using (SQLiteDataReader MyReader = command.ExecuteReader())
        {
            while (MyReader.Read())
            {
                UsernamePassword user = new UsernamePassword();

                user.Username = MyReader.GetString(1);
                user.Password = MyReader.GetString(2);
                user.UserType = MyReader.GetString(3);

                _dataFromDB.Add(user);
            }

            return _dataFromDB;
        }
    }
}

public class UsernamePassword
{
    public string Username { get; set; }
    public string Password { get; set; }
    public string UserType { get; set; }
}
using System.Data.SQLite;

public class AddUserToGroup : ModifyDatabase
{
    private int _userID;
    public AddUserToGroup(int id, string group)
    {
        _userID = id;
        _SQLQuery = $"INSERT INTO {group} (vartotojo_id) VALUES (@userID)";
    }

    protected override void RunCommand(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@userID", _userID);
        command.ExecuteNonQuery();
    }
}

using System.Data.SQLite;

public class RemoveUserFromGroup : ModifyDatabase
{
    private int _userID;
    private string _groupName;
    public RemoveUserFromGroup(int id, string group)
    {
        _userID = id;
        _groupName = group;
        _SQLQuery = "UPDATE vartotojai SET grupe = NULL WHERE id = @userID;";
    }

    protected override void RunCommand(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@userID", _userID);
        command.Parameters.AddWithValue("@groupName", _groupName);
        command.ExecuteNonQuery();
    }
}
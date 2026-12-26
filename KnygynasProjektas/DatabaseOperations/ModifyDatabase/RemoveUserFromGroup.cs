using System.Data.SQLite;

public class RemoveUserFromGroup : ModifyDatabase
{
    private int _userID;
    public RemoveUserFromGroup(int id, string group)
    {
        _userID = id;
        _SQLQuery = $"DELETE FROM {group} WHERE id = @userID";
    }

    protected override void RunCommand(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@userID", _userID);
        command.ExecuteNonQuery();
    }
}
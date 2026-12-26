using System.Data.SQLite;

public class DeleteUser : ModifyDatabase
{
    private int _idToRemove;
    public DeleteUser(int id)
    {
        _SQLQuery = "DELETE FROM vartotojai Where id = @id";
        _idToRemove = id;
    }

    protected override void RunCommand(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@id", _idToRemove);
        command.ExecuteNonQuery();
    }
}

using System.Data.SQLite;

public class DeleteProduct : ModifyDatabase
{
    private int _idToRemove;
    public DeleteProduct(int id)
    {
        _SQLQuery = "DELETE FROM knygos WHERE id = @id";
        _idToRemove = id;
    }

    protected override void RunCommand(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@id", _idToRemove);
        command.ExecuteNonQuery();
    }
}

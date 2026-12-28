using System.Data.SQLite;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

public class DeleteUser : ModifyDatabase
{
    private int _idToRemove;
    public DeleteUser(int id)
    {
        _SQLQuery = "DELETE FROM vartotojai WHERE id = @id";
        _idToRemove = id;
    }

    protected override void RunCommand(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@id", _idToRemove);
        command.ExecuteNonQuery();
    }
}

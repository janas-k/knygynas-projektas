using System.Data.SQLite;

public class CreateGroup : ModifyDatabase
{
    private string _newGroupName;
    private int _discount;
    public CreateGroup(string name, int discount)
    {
        _newGroupName = name;
        _discount = discount;
        _SQLQuery = "INSERT INTO grupes (pavadinimas, nuolaida) VALUES (@groupName, @discount)";
    }

    protected override void RunCommand(SQLiteCommand command)
    {
        command.Parameters.AddWithValue("@groupName", _newGroupName);
        command.Parameters.AddWithValue("@discount", _discount);
        command.ExecuteNonQuery();
    }
}

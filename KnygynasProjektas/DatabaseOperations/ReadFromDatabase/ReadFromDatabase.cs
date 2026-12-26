using System.Data.SQLite;

public abstract class ReadFromDatabase<T>
{
    protected string _SQLQuery { get; set; }
    protected List<T> _dataFromDB = new List<T>();

    public List<T> Read()
    {
        using (SQLiteConnection SQLiteConnection = new SQLiteConnection(DBFile.ConnectionString))
        {
            SQLiteConnection.Open();

            using (SQLiteCommand command = new SQLiteCommand(_SQLQuery, SQLiteConnection))
            { 
                return ReadData(command); ;
            }
        }
    }
    protected abstract List<T> ReadData(SQLiteCommand command);
}

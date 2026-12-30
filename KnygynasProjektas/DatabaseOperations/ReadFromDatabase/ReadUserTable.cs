using System.Data;
using System.Data.SQLite;
using static System.ComponentModel.Design.ObjectSelectorEditor;

public class ReadUserTable : ReadFromDatabase<UserInfo>
{
    public ReadUserTable()
    {
        _SQLQuery = "SELECT * FROM vartotojai";
    }

    protected override List<UserInfo> ReadData(SQLiteCommand command)
    {
        try
        {
            using (SQLiteDataReader MyReader = command.ExecuteReader())
            {
                while (MyReader.Read())
                {
                    UserInfo user = new UserInfo();

                    user.ID = Convert.ToInt32(MyReader["id"]);
                    user.UserName = MyReader["prisijung_vard"].ToString();
                    user.UserType = MyReader["vartotojo_tipas"].ToString();
                    user.Group = MyReader["grupe"] == DBNull.Value ? "" : MyReader["grupe"].ToString();
                    user.PasswordHash = MyReader["slaptazodis"].ToString();
                    user.Salt = MyReader["druska"].ToString();
                    user.FirstName = MyReader["vardas"].ToString();
                    user.LastName = MyReader["pavarde"].ToString();

                    _dataFromDB.Add(user);
                }

                return _dataFromDB;
            }
        }
        catch (Exception ex)
        {
            return null;
        }
    }
}

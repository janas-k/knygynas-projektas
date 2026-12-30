using System.Security.Cryptography;
using System.Text;

public static class Password
{
    public static string Check(string username, string password)
    {
        LoginInfoFromDB loginInfo = new LoginInfoFromDB(username, password);

        List<UserInfo> userList = loginInfo.Read();

        string currentHash = Password.ComputeHash(password, userList[0].Salt);

        if (userList.Count == 0)
            return "Tokio vartotojo nėra";
        else
        {
            if (userList[0].PasswordHash == currentHash)
                return userList[0].UserType;   // Administratorius / Vadybininkas / Klientas
            else
                return "Neteisingas slaptažodis";
        }
    }

    public static string ComputeHash(string passwordPlainText, string saltString)
    {
        byte[] saltBytes = Encoding.UTF8.GetBytes(saltString);

        byte[] plainTextBytes = Encoding.UTF8.GetBytes(passwordPlainText);

        byte[] plainTextWithSaltBytes =
                new byte[plainTextBytes.Length + saltBytes.Length];

        for (int i = 0; i < plainTextBytes.Length; i++)
            plainTextWithSaltBytes[i] = plainTextBytes[i];

        for (int i = 0; i < saltBytes.Length; i++)
            plainTextWithSaltBytes[plainTextBytes.Length + i] = saltBytes[i];

        HashAlgorithm hash;

        hash = new SHA256Managed();

        byte[] hashBytes = hash.ComputeHash(plainTextWithSaltBytes);

        byte[] hashWithSaltBytes = new byte[hashBytes.Length +
                                            saltBytes.Length];

        // Copy hash bytes into resulting array.
        for (int i = 0; i < hashBytes.Length; i++)
            hashWithSaltBytes[i] = hashBytes[i];

        for (int i = 0; i < saltBytes.Length; i++)
            hashWithSaltBytes[hashBytes.Length + i] = saltBytes[i];

        string hashValue = Convert.ToBase64String(hashWithSaltBytes);

        return hashValue;
    }
}
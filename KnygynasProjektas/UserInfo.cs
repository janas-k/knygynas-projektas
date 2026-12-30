public class UserInfo
{
    public int ID { get; set; }
    public string PasswordHash { get; set; }
    public string UserName { get; set; }
    public string UserType { get; set; }
    public string Group { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Salt { get; set; }
    //public bool RequirePasswordReset { get; set; } = false;
}

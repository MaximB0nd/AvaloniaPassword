namespace Password;

public class Password
{
    public string password;

    public Password(string password)
    {
        this.password = password;
    }

    public virtual bool CheckPassword(string input)
    {
        return input == password;
    }
}
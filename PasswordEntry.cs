public class PasswordEntry{
private string website;
private string username;
private string password;


public PasswordEntry(string website, string username, string password)
    {
        this.website=website;
        this.username=username;
        this.password=password;
    }

    public string GetWebsite()
    {
        return website;
    }

    public string GetUsername()
    {
        return username;
    }

    public string GetPassword()
    {
        return password;
    }

}
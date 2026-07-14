public class PasswordManager
{
    private List<PasswordEntry> entries = new List<PasswordEntry>();

    public void AddPassword(string website, string username,string password)
    {
        PasswordEntry entry = new PasswordEntry(website, username, password);

        entries.Add(entry);
    }


    public void ShowPasswords()
    {
        foreach (PasswordEntry entry in entries)
        {
            Console.WriteLine(entry.GetWebsite());
            Console.WriteLine(entry.GetUsername());
            Console.WriteLine(entry.GetPassword());
        }
    }


}
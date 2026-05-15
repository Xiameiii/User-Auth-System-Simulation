namespace UserAuthSystem.Models;

public class User {
    public string Username { get; set; }
    public string HashedPassword { get; set; }

    public User(string username, string password) {
        Username = username;
        HashedPassword = SecurityHelper.FakeHashPassword(password);
    }
}
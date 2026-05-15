using UserAuthSystem.Models;
using UserAuthSystem.Helpers;

namespace UserAuthSystem.Services;

public class AuthService {
    private List<User> userDatabase = new List<User>();

    public bool Register(string username, string password) {
        if (userDatabase.Exists(u => u.Username == username)) return false;
        userDatabase.Add(new User(username, password));
        return true;
    }

    public bool Login(string username, string password) {
        string hashedInput = SecurityHelper.FakeHashPassword(password);
        return userDatabase.Exists(u => u.Username == username && u.HashedPassword == hashedInput);
    }
}
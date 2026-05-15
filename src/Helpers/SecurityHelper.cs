namespace UserAuthSystem.Helpers;

public static class SecurityHelper {
    public static string FakeHashPassword(string password) {
        char[] charArray = password.ToCharArray();
        Array.Reverse(charArray);
        return "SALT_" + new string(charArray) + "_2026";
    }
}
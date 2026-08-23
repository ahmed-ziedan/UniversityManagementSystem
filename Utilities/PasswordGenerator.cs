namespace UniversityManagementSystem.Utilities
{
    public static class PasswordGenerator
    {
        private const string Chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz123456789";

        public static string Generate(int length = 10)
        {
            var random = new Random();
            var password = new string(Enumerable.Range(0, length)
                .Select(_ => Chars[random.Next(Chars.Length)])
                .ToArray());

            if (!password.Any(char.IsDigit))
                password = password.Substring(0, length - 1) + "7";

            return password;
        }
    }
}
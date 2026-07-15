using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SportsLeagueManagementSystem_CPL.Services
{
    public class FanAccountRecord
    {
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
    }

    public class FanAccountStore
    {
        private readonly string _filePath;
        private readonly object _sync = new object();

        public FanAccountStore(string filePath)
        {
            _filePath = filePath;
            var dir = Path.GetDirectoryName(_filePath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir!);
            if (!File.Exists(_filePath)) File.WriteAllText(_filePath, "[]");
        }

        private List<FanAccountRecord> LoadAll()
        {
            lock (_sync)
            {
                var json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<FanAccountRecord>>(json) ?? new List<FanAccountRecord>();
            }
        }

        private void SaveAll(List<FanAccountRecord> list)
        {
            lock (_sync)
            {
                var json = JsonSerializer.Serialize(list);
                File.WriteAllText(_filePath, json);
            }
        }

        public bool Exists(string username)
        {
            var list = LoadAll();
            return list.Any(x => string.Equals(x.Username, username, StringComparison.OrdinalIgnoreCase));
        }

        public bool Add(string username, string password)
        {
            if (Exists(username)) return false;
            var salt = CreateSalt();
            var hash = HashPassword(password, salt);
            var list = LoadAll();
            list.Add(new FanAccountRecord { Username = username, PasswordHash = Convert.ToBase64String(hash), Salt = Convert.ToBase64String(salt) });
            SaveAll(list);
            return true;
        }

        public bool Validate(string username, string password)
        {
            var list = LoadAll();
            var rec = list.FirstOrDefault(x => string.Equals(x.Username, username, StringComparison.OrdinalIgnoreCase));
            if (rec == null) return false;
            var salt = Convert.FromBase64String(rec.Salt);
            var hash = HashPassword(password, salt);
            return Convert.ToBase64String(hash) == rec.PasswordHash;
        }

        private static byte[] CreateSalt()
        {
            var salt = new byte[16];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(salt);
            return salt;
        }

        private static byte[] HashPassword(string password, byte[] salt)
        {
            // Use Pbkdf2 static API to avoid obsolete constructor
            return Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, 10000, HashAlgorithmName.SHA256, 32);
        }
    }
}

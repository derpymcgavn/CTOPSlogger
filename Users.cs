using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace CTOPSlogger
{
    public class UserRecord
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Salt { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Perms { get; set; } // comma separated permissions (e.g., TICKET_BASIC,TICKET_CREMA,OPS_EDIT,PRINT)
    }

    public static class UserStore
    {
        private static readonly string StoreDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "exports");
        private static readonly string StorePath = Path.Combine(StoreDir, "users.tsv");
        private static readonly object Sync = new object();
        private static List<UserRecord> _cache;
        private const string Header = "#CTOPS_USERS v1"; // keep same header for backward compatibility

        private static void EnsureLoaded()
        {
            if (_cache != null) return;
            lock (Sync)
            {
                if (_cache != null) return;
                _cache = new List<UserRecord>();
                try
                {
                    if (!File.Exists(StorePath))
                    {
                        Directory.CreateDirectory(StoreDir);
                        Save();
                        return;
                    }
                    var lines = File.ReadAllLines(StorePath, Encoding.UTF8);
                    if (lines.Length == 0 || !lines[0].StartsWith(Header)) return;
                    for (int i = 1; i < lines.Length; i++)
                    {
                        var line = lines[i];
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        var parts = line.Split('\t');
                        // legacy lines had 7 fields pre-perms
                        if (parts.Length < 7) continue;
                        try
                        {
                            _cache.Add(new UserRecord
                            {
                                Id = int.Parse(parts[0]),
                                Username = parts[1],
                                Salt = parts[2],
                                PasswordHash = parts[3],
                                Role = parts[4],
                                Active = parts[5] == "1",
                                CreatedAt = new DateTime(long.Parse(parts[6]), DateTimeKind.Utc),
                                Perms = parts.Length > 7 ? parts[7] : string.Empty
                            });
                        }
                        catch { }
                    }
                }
                catch { _cache = new List<UserRecord>(); }
            }
        }

        private static void Save()
        {
            Directory.CreateDirectory(StoreDir);
            var sb = new StringBuilder();
            sb.AppendLine(Header);
            foreach (var u in _cache.OrderBy(u => u.Id))
            {
                sb.Append(u.Id).Append('\t')
                  .Append(u.Username).Append('\t')
                  .Append(u.Salt).Append('\t')
                  .Append(u.PasswordHash).Append('\t')
                  .Append(u.Role).Append('\t')
                  .Append(u.Active ? "1" : "0").Append('\t')
                  .Append(u.CreatedAt.Ticks).Append('\t')
                  .Append(u.Perms ?? string.Empty).Append('\n');
            }
            File.WriteAllText(StorePath, sb.ToString(), Encoding.UTF8);
        }

        public static bool AnyUser()
        {
            EnsureLoaded();
            return _cache.Any(u => u.Active);
        }

        public static UserRecord CreateUser(string username, string password, string role)
        {
            EnsureLoaded();
            if (_cache.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Username already exists");
            var salt = CreateSalt();
            var hash = HashPassword(salt, password);
            var rec = new UserRecord
            {
                Id = (_cache.Count == 0 ? 1 : _cache.Max(u => u.Id) + 1),
                Username = username.Trim(),
                Salt = salt,
                PasswordHash = hash,
                Role = role == "admin" ? "admin" : "user",
                Active = true,
                CreatedAt = DateTime.UtcNow,
                Perms = string.Empty
            };
            _cache.Add(rec);
            Save();
            return rec;
        }

        public static UserRecord Get(string username)
        {
            EnsureLoaded();
            return _cache.FirstOrDefault(u => u.Active && u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public static UserRecord GetById(int id)
        {
            EnsureLoaded();
            return _cache.FirstOrDefault(u => u.Id == id);
        }

        public static IEnumerable<UserRecord> List() { EnsureLoaded(); return _cache.OrderBy(u => u.Username); }

        public static void SetRole(int id, string role)
        {
            EnsureLoaded();
            var u = _cache.FirstOrDefault(x => x.Id == id); if (u == null) return;
            u.Role = role == "admin" ? "admin" : "user"; Save();
        }

        public static void SetActive(int id, bool active)
        {
            EnsureLoaded();
            var u = _cache.FirstOrDefault(x => x.Id == id); if (u == null) return;
            u.Active = active; Save();
        }

        public static void SetPassword(int id, string newPassword)
        {
            EnsureLoaded();
            var u = _cache.FirstOrDefault(x => x.Id == id); if (u == null) return;
            u.Salt = CreateSalt();
            u.PasswordHash = HashPassword(u.Salt, newPassword);
            Save();
        }

        public static void SetPermissions(int id, string permsCsv)
        {
            EnsureLoaded();
            var u = _cache.FirstOrDefault(x => x.Id == id); if (u == null) return;
            u.Perms = permsCsv ?? string.Empty;
            Save();
        }

        public static bool Verify(string username, string password, out UserRecord rec)
        {
            rec = Get(username);
            if (rec == null) return false;
            var h = HashPassword(rec.Salt, password);
            return StringComparer.Ordinal.Equals(h, rec.PasswordHash);
        }

        public static void Reset()
        {
            lock (Sync)
            {
                try
                {
                    if (File.Exists(StorePath)) File.Delete(StorePath);
                }
                catch { }
                _cache = null; // force reload / recreate on next use
            }
        }

        private static string CreateSalt()
        {
            var bytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            return BitConverter.ToString(bytes).Replace("-", "");
        }

        private static string HashPassword(string salt, string password)
        {
            using (var sha = SHA256.Create())
            {
                var data = Encoding.UTF8.GetBytes(salt + password);
                var hash = sha.ComputeHash(data);
                return BitConverter.ToString(hash).Replace("-", "");
            }
        }
    }
}

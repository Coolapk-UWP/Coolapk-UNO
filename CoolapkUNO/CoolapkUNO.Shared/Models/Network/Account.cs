using System;
using System.Text.Json.Serialization;

namespace CoolapkUNO.Models.Network
{
    [method: JsonConstructor]
    public struct Account(string uid, string username, string token) : IEquatable<Account>
    {
        public string UID { get; set; } = uid;
        public string UserName { get; set; } = username;
        public string Token { get; set; } = token;

        public readonly bool IsEmpty => string.IsNullOrEmpty(UID) || string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Token);

        public readonly void Deconstruct(out string uid, out string username, out string token)
        {
            uid = UID;
            username = UserName;
            token = Token;
        }

        public override readonly bool Equals(object obj) => obj is Account other && Equals(other);

        public override readonly int GetHashCode() => (UID, UserName, Token).GetHashCode();

        public readonly bool Equals(Account other) => UID == other.UID && UserName == other.UserName && Token == other.Token;

        public static bool operator ==(Account left, Account right) => left.Equals(right);

        public static bool operator !=(Account left, Account right) => !(left == right);
    }
}

using Newtonsoft.Json;

namespace AllaiaConsuming.Helpers
{
    public class Token
    {
        public string Sub { get; set; }
        public string Jti { get; set; }

        [JsonProperty("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")]
        public string NameIdentifier { get; set; }

        [JsonProperty("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/postalcode")]
        public string PostalCode { get; set; }

        public string Id { get; set; }
        public string phoneNumber { get; set; }
        public string username { get; set; }
        public string fullName { get; set; }
        public long Exp { get; set; }
        public string Iss { get; set; }
        public string Aud { get; set; }
        public List<string> Roles { get; set; }
    }
}

using Microsoft.AspNetCore.Identity;

namespace Domain.Entities
{
	public class AppUser : IdentityUser
	{
		public string FullName { get; set; }
		public string ProfileImage { get; set; }
		public string PostCode { get; set; }
		public string City { get; set; }
		public string PostalCode { get; set; }
	}
}

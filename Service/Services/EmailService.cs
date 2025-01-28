using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit.Text;
using MimeKit;
using Service.Helpers.MailOptions;
using MailKit.Net.Smtp;
using Service.Services.Interfaces;

namespace Service.Services
{
	public class EmailService : IEmailService
	{
		private readonly AppSettings _appSettings;

		public EmailService(IOptions<AppSettings> appSettings)
		{
			_appSettings = appSettings.Value;
		}

		public void Send(string to, string subject, string html, string from = null)
		{
			var email = new MimeMessage();
			email.From.Add(MailboxAddress.Parse(from ?? _appSettings.From));
			email.To.Add(MailboxAddress.Parse(to));
			email.Subject = subject;
			email.Body = new TextPart(TextFormat.Html) { Text = html };

			using var smtp = new SmtpClient();
			smtp.Connect(_appSettings.Host, _appSettings.Port, SecureSocketOptions.StartTls);
			smtp.Authenticate(_appSettings.Username, _appSettings.Password);
			smtp.Send(email);
			smtp.Disconnect(true);
		}
	}
}

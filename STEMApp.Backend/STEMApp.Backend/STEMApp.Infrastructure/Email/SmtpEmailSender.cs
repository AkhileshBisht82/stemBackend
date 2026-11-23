using System.Text.Encodings.Web;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using STEMApp.Application.Interfaces;

namespace STEMApp.Infrastructure.Email
{
    public sealed class SmtpEmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;

        public SmtpEmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendVerificationCodeAsync(string email, string fullName, string code, DateTime expiresAt)
        {
            var host = RequiredSetting("Email:Smtp:Host");
            var fromAddress = RequiredSetting("Email:Smtp:FromAddress");
            var fromName = _configuration["Email:Smtp:FromName"] ?? "STEM App";
            var port = int.Parse(_configuration["Email:Smtp:Port"] ?? "587", System.Globalization.CultureInfo.InvariantCulture);
            if (port is < 1 or > 65535)
                throw new InvalidOperationException("Email:Smtp:Port must be between 1 and 65535.");
            var userName = _configuration["Email:Smtp:UserName"];
            var password = _configuration["Email:Smtp:Password"];
            if (string.IsNullOrWhiteSpace(userName) != string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("Configure both Email:Smtp:UserName and Email:Smtp:Password, or neither.");

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(fromName, fromAddress));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = "Verify your STEM App email";
            message.Body = new BodyBuilder
            {
                TextBody = $"Hello {fullName}, your STEM App verification code is {code}. It expires at {expiresAt:u}.",
                HtmlBody = $"<p>Hello {HtmlEncoder.Default.Encode(fullName)},</p><p>Your STEM App verification code is <strong>{code}</strong>.</p><p>It expires at {expiresAt:u}.</p>"
            }.ToMessageBody();

            var useSsl = bool.Parse(_configuration["Email:Smtp:UseSsl"] ?? "false");
            using var client = new SmtpClient();
            await client.ConnectAsync(host, port, useSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls);
            if (!string.IsNullOrWhiteSpace(userName) && !string.IsNullOrWhiteSpace(password))
                await client.AuthenticateAsync(userName, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        public async Task SendParentLinkRequestAsync(string studentEmail, string studentFullName, string parentFullName)
        {
            var host = RequiredSetting("Email:Smtp:Host");
            var fromAddress = RequiredSetting("Email:Smtp:FromAddress");
            var fromName = _configuration["Email:Smtp:FromName"] ?? "STEM App";
            var port = int.Parse(_configuration["Email:Smtp:Port"] ?? "587", System.Globalization.CultureInfo.InvariantCulture);
            if (port is < 1 or > 65535)
                throw new InvalidOperationException("Email:Smtp:Port must be between 1 and 65535.");
            var userName = _configuration["Email:Smtp:UserName"];
            var password = _configuration["Email:Smtp:Password"];
            if (string.IsNullOrWhiteSpace(userName) != string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("Configure both Email:Smtp:UserName and Email:Smtp:Password, or neither.");

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(fromName, fromAddress));
            message.To.Add(MailboxAddress.Parse(studentEmail));
            message.Subject = "A parent wants to link to your STEM App account";
            message.Body = new BodyBuilder
            {
                TextBody = $"Hello {studentFullName}, {parentFullName} has requested to link as your parent/guardian on STEM App. Log in to accept or reject this request.",
                HtmlBody = $"<p>Hello {HtmlEncoder.Default.Encode(studentFullName)},</p><p><strong>{HtmlEncoder.Default.Encode(parentFullName)}</strong> has requested to link as your parent/guardian on STEM App.</p><p>Log in to accept or reject this request.</p>"
            }.ToMessageBody();

            var useSsl = bool.Parse(_configuration["Email:Smtp:UseSsl"] ?? "false");
            using var client = new SmtpClient();
            await client.ConnectAsync(host, port, useSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls);
            if (!string.IsNullOrWhiteSpace(userName) && !string.IsNullOrWhiteSpace(password))
                await client.AuthenticateAsync(userName, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        private string RequiredSetting(string key)
        {
            return _configuration[key] is { Length: > 0 } value
                ? value
                : throw new InvalidOperationException($"Email setting '{key}' is required outside Development.");
        }
    }
}

using Microsoft.Extensions.Logging;
using STEMApp.Application.Interfaces;

namespace STEMApp.Infrastructure.Email
{
    public sealed class DevelopmentEmailSender : IEmailSender
    {
        private readonly ILogger<DevelopmentEmailSender> _logger;

        public DevelopmentEmailSender(ILogger<DevelopmentEmailSender> logger)
        {
            _logger = logger;
        }

        public Task SendVerificationCodeAsync(string email, string fullName, string code, DateTime expiresAt)
        {
            _logger.LogInformation(
                "Development verification code for {Email}: {Code} (expires {ExpiresAt:u})",
                email,
                code,
                expiresAt);
            return Task.CompletedTask;
        }

        public Task SendParentLinkRequestAsync(string studentEmail, string studentFullName, string parentFullName)
        {
            _logger.LogInformation(
                "Development parent link request for {StudentEmail} ({StudentFullName}) from parent {ParentFullName}",
                studentEmail,
                studentFullName,
                parentFullName);
            return Task.CompletedTask;
        }
    }
}

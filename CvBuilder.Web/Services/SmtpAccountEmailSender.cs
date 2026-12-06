using System.Net;
using System.Net.Mail;

namespace CvBuilder.Web.Services;

public sealed class SmtpAccountEmailSender : IAccountEmailSender
{
    private readonly IConfiguration _configuration;

    public SmtpAccountEmailSender(IConfiguration configuration) => _configuration = configuration;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(_configuration["Email:Smtp:Host"]) &&
        !string.IsNullOrWhiteSpace(_configuration["Email:Smtp:FromAddress"]);

    public async Task SendPasswordResetAsync(string email, string resetUrl, CancellationToken cancellationToken = default)
    {
        if (!IsConfigured) throw new InvalidOperationException("SMTP email delivery is not configured.");

        var host = _configuration["Email:Smtp:Host"]!;
        var port = int.TryParse(_configuration["Email:Smtp:Port"], out var configuredPort) ? configuredPort : 587;
        var fromAddress = _configuration["Email:Smtp:FromAddress"]!;
        var fromName = _configuration["Email:Smtp:FromName"] ?? "CVcraft";
        var username = _configuration["Email:Smtp:Username"];
        var password = _configuration["Email:Smtp:Password"];
        var enableSsl = !bool.TryParse(_configuration["Email:Smtp:EnableSsl"], out var ssl) || ssl;

        using var message = new MailMessage
        {
            From = new MailAddress(fromAddress, fromName),
            Subject = "Reset your CVcraft password",
            IsBodyHtml = true,
            Body = $"<p>We received a request to reset your CVcraft password.</p><p><a href=\"{WebUtility.HtmlEncode(resetUrl)}\">Choose a new password</a></p><p>If you did not request this, you can ignore this email.</p>"
        };
        message.To.Add(new MailAddress(email));

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = enableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network
        };
        if (!string.IsNullOrWhiteSpace(username))
            client.Credentials = new NetworkCredential(username, password ?? string.Empty);

        cancellationToken.ThrowIfCancellationRequested();
        await client.SendMailAsync(message, cancellationToken);
    }
}

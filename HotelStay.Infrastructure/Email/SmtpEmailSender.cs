using Application.Interfaces.Services;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace Infrastructure.Services;

public class SmtpEmailSender(IConfiguration config) : IEmailSender
{
    private readonly IConfiguration _config = config;

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(_config["Smtp:From"]!));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = body };

        using var client = new SmtpClient();

        await client.ConnectAsync(_config["Smtp:Host"]!, int.Parse(_config["Smtp:Port"] ?? "587"), SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(_config["Smtp:Username"]!, _config["Smtp:Password"]!);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}

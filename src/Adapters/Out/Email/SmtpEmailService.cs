using Domain.Model;
using Domain.Ports.In;
using Domain.Ports.Out;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace Adapters.Out.Email;

public sealed class SmtpEmailService(IConfiguration config) : IEmailService
{
    public async Task SendAuditionScheduled(Student student, DateTime scheduledAt)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("TeatrosUD", FromAddress()));
        message.To.Add(MailboxAddress.Parse(student.Email));
        message.Subject = "TeatrosUD: Audition Scheduled";
        message.Body = new TextPart("html")
        {
            Text = $"""
                <h3>Hello, {student.FullName}</h3>
                <p>Your audition has been scheduled for {scheduledAt:dddd, MMMM d yyyy} at {scheduledAt:HH:mm}.</p>
                <p>Please arrive 5 minutes early.</p>
                <p>— Teatro UD Management Team</p>
                """
        };
        await SendAsync(message);
    }

    public async Task SendCertificate(CertificateData data, byte[] pdfBytes)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("TeatrosUD", FromAddress()));
        message.To.Add(MailboxAddress.Parse(data.StudentEmail));
        message.Subject = $"TeatrosUD: Certificate — {data.PlayTitle}";

        var builder = new BodyBuilder
        {
            HtmlBody = $"""
                <h3>Hello, {data.StudentName}</h3>
                <p>Please find your participation certificate for <b>{data.PlayTitle}</b> attached.</p>
                <p>— {data.DirectorName}</p>
                """
        };
        builder.Attachments.Add($"certificate-{data.PlayTitle.Replace(" ", "-")}.pdf", pdfBytes, new ContentType("application", "pdf"));
        message.Body = builder.ToMessageBody();
        await SendAsync(message);
    }

    private async Task SendAsync(MimeMessage message)
    {
        var host     = config["Email:SmtpHost"] ?? "localhost";
        var port     = int.TryParse(config["Email:SmtpPort"], out var p) ? p : 1025;
        var username = config["Email:Username"];
        var password = config["Email:Password"];

        using var client = new SmtpClient();
        await client.ConnectAsync(host, port, MailKit.Security.SecureSocketOptions.Auto);
        if (!string.IsNullOrWhiteSpace(username))
            await client.AuthenticateAsync(username, password);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }

    private string FromAddress() =>
        string.IsNullOrWhiteSpace(config["Email:Username"])
            ? "noreply@teatrosud.com"
            : config["Email:Username"]!;
}

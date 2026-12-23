using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using Microsoft.Extensions.Configuration;
using SalonSaaS.Application.Common.Interfaces;
using System.Text;

namespace SalonSaaS.Infrastructure.Services;

public class GmailEmailSender : IEmailSender
{
    private readonly GmailService _gmailService;
    private readonly string _senderEmail;

    public GmailEmailSender(IConfiguration configuration)
    {
        var clientId = GetRequiredSetting(configuration, "Gmail:ClientId");
        var clientSecret = GetRequiredSetting(configuration, "Gmail:ClientSecret");
        var refreshToken = GetRequiredSetting(configuration, "Gmail:RefreshToken");

        _senderEmail = GetRequiredSetting(configuration, "Gmail:SenderEmail");

        var flow = new GoogleAuthorizationCodeFlow(
            new GoogleAuthorizationCodeFlow.Initializer
            {
                ClientSecrets = new ClientSecrets
                {
                    ClientId = clientId,
                    ClientSecret = clientSecret
                },
                Scopes = new[] { GmailService.Scope.GmailSend }
            });

        var token = new TokenResponse
        {
            RefreshToken = refreshToken
        };

        var credential = new UserCredential(
            flow,
            "SalonSaaS",
            token);

        _gmailService = new GmailService(
            new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "SalonSaaS"
            });
    }

    public async Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(recipient))
            throw new ArgumentException("Le destinataire est obligatoire.", nameof(recipient));

        if (string.IsNullOrWhiteSpace(subject))
            throw new ArgumentException("Le sujet est obligatoire.", nameof(subject));

        if (body is null)
            throw new ArgumentNullException(nameof(body));

        var encodedSubject = Convert.ToBase64String(
            Encoding.UTF8.GetBytes(subject));

        var encodedBody = Convert.ToBase64String(
            Encoding.UTF8.GetBytes(body));

        var emailContent =
            $"From: {_senderEmail}\r\n" +
            $"To: {recipient.Trim()}\r\n" +
            $"Subject: =?UTF-8?B?{encodedSubject}?=\r\n" +
            "MIME-Version: 1.0\r\n" +
            "Content-Type: text/plain; charset=utf-8\r\n" +
            "Content-Transfer-Encoding: base64\r\n" +
            "\r\n" +
            $"{encodedBody}";

        var message = new Message
        {
            Raw = Convert.ToBase64String(
                    Encoding.UTF8.GetBytes(emailContent))
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=')
        };

        await _gmailService.Users.Messages.Send(message, "me")
            .ExecuteAsync(cancellationToken);
    }

    private static string GetRequiredSetting(IConfiguration configuration, string key)
    {
        var value = configuration[key];

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"La configuration '{key}' est obligatoire.");
        }

        return value.Trim();
    }
}
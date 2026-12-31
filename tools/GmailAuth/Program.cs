
using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using System.Text;

var credentialsPath = Path.GetFullPath(
    Path.Combine("..", "gmail-auth", "credentials.json"));

if (!File.Exists(credentialsPath))
{
    Console.WriteLine("Fichier credentials.json introuvable.");
    return;
}

var secrets = GoogleClientSecrets
    .FromFile(credentialsPath)
    .Secrets;

var credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
    secrets,
    new[] { GmailService.Scope.GmailSend },
    "user",
    CancellationToken.None,
    new FileDataStore(
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData),
            "SalonSaaS-GmailAuth"),
        true));

var service = new GmailService(new BaseClientService.Initializer
{
    HttpClientInitializer = credential,
    ApplicationName = "SalonSaaS"
});

Console.WriteLine("Authentification réussie !");
Console.WriteLine();

Console.Write("Adresse e-mail destinataire : ");
var recipient = Console.ReadLine()?.Trim();

if (string.IsNullOrWhiteSpace(recipient))
{
    Console.WriteLine("Adresse e-mail invalide.");
    return;
}

var message = new Message
{
    Raw = Convert.ToBase64String(
        Encoding.UTF8.GetBytes(
            $"To: {recipient}\r\n" +
            "Subject: Test Gmail API - SalonSaaS\r\n" +
            "Content-Type: text/plain; charset=utf-8\r\n" +
            "\r\n" +
            "Bonjour,\r\n\r\n" +
            "Ceci est un e-mail de test envoyé depuis SalonSaaS via Gmail API.\r\n\r\n" +
            "L'intégration Gmail API fonctionne correctement !"
        )
    )
    .Replace('+', '-')
    .Replace('/', '_')
    .Replace("=", "")
};

var result = await service.Users.Messages.Send(
    message,
    "me"
).ExecuteAsync();

Console.WriteLine();
Console.WriteLine("E-mail envoyé avec succès !");
Console.WriteLine($"ID du message : {result.Id}");

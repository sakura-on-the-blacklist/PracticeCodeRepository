using System.Net;
using System.Net.Mail;

namespace PracticeCode.Services
{
    public class EmailService
    {
        private readonly string _smtpServer = "smtp.gmail.com";
        private readonly int _smtpPort = 587;
        private readonly string _senderEmail = "21104480@uec.edu.ph";
        private readonly string _senderPassword = "xyqc hvwg nlit owyn";

        public void SendVerificationEmail(string toEmail, string token)
        {
            var verificationLink = $"https://localhost:1433/api/user/verify?token={token}";
            using var client = new SmtpClient(_smtpServer, _smtpPort)
            {
                Credentials = new NetworkCredential(_senderEmail, _senderPassword),
                EnableSsl = true

            };

            var message = new MailMessage(_senderEmail, toEmail)
            {
                Subject = "Verify your email",
                Body = $"Click this link to verify your account: {verificationLink}"
            };

            client.Send(message);
        }
    }
}
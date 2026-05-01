using System.Net;
using System.Net.Mail;

public class EmailService {
    public static async Task SendOtpAsync(string email, string otp) {
        // Использую Mailtrap для тестирования
        var client = new SmtpClient("sandbox.smtp.mailtrap.io", 2525) {
            Credentials = new NetworkCredential("ee82ceff125644", "1ce8a7774f0dea"),
            EnableSsl = true
        };

        var mailMessage = new MailMessage {
            From = new MailAddress("hello@example.com"),
            Subject = "Ваш код подтверждения",
            Body = $"Ваш OTP код: {otp}",
            IsBodyHtml = false
        };
        
        mailMessage.To.Add(email);

        await client.SendMailAsync(mailMessage);
    }
}
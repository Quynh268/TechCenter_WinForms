using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace TechCenter_main.Services
{
    public class EmailService
    {
        private string _fromEmail = "tamaquynh@gmail.com";
        private string _password = "zxga ikbs ieom yahl";     // Mật khẩu ứng dụng (16 ký tự)

        public async Task<bool> SendPasswordAsync(string toEmail, string fullName, string newPassword)
        {
            try
            {
                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential(_fromEmail, _password),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_fromEmail, "TechCenter Admin"),
                    Subject = "[TechCenter] Thông tin tài khoản mới",
                    Body = $@"
                        <h3>Xin chào {fullName},</h3>
                        <p>Tài khoản của bạn đã được tạo (hoặc reset) thành công.</p>
                        <p>Thông tin đăng nhập:</p>
                        <ul>
                            <li><b>Email/Username:</b> {toEmail}</li>
                            <li><b>Mật khẩu:</b> <span style='color:red; font-size:16px; font-weight:bold'>{newPassword}</span></li>
                        </ul>
                        <p>Vui lòng đăng nhập và đổi mật khẩu ngay lập tức.</p>
                        <br/>
                        <p>Trân trọng,<br/>TechCenter Team</p>",
                    IsBodyHtml = true,
                };

                mailMessage.To.Add(toEmail);

                await smtpClient.SendMailAsync(mailMessage);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi gửi mail: {ex.Message}", "Lỗi Mail", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
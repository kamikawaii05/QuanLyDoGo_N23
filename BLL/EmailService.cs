using System;
using System.IO;   
using System.Net;
using System.Net.Mail;
using System.Net.Mime;

namespace BLL
{
    public class EmailService
    {
        private string _senderEmail = "lamngocnhuyy@gmail.com";
        private string _senderPassword = "bykg ziad iznl jbjg";

        public void SendNewAccountEmail(string toEmail, string fullName, string username, string rawPassword)
        {
            string subject = "THÔNG BÁO CẤP TÀI KHOẢN HỆ THỐNG QUẢN LÝ NỘI THẤT";

            string body = $@"
            <html>
            <head>
                <style>
                    body {{ font-family: Arial, sans-serif; color: #333; }}
                    .container {{ width: 100%; max-width: 600px; margin: 0 auto; }}
                    .footer {{ border-top: 1px solid #ddd; padding-top: 20px; margin-top: 30px; font-size: 13px; color: #555; }}
                    .footer img {{ width: 150px; margin-bottom: 10px; }}
                    .footer .university {{ color: #0056b3; font-weight: bold; text-transform: uppercase; }}
                    .footer a {{ color: #0056b3; text-decoration: none; }}
                    .highlight {{ color: #d9534f; font-weight: bold; }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='content'>
                        <h3>Kính gửi Anh/Chị,</h3>
                        <p>Công ty gửi đến Anh/Chị thông tin tài khoản hệ thống quản lý</p>
                        <p>Dưới đây là thông tin đăng nhập:</p>
                        <ul>
                            <li><b>Email đăng nhập:</b> {toEmail}</li>
                            <li><b>Mật khẩu:</b> <span class='highlight'>{rawPassword}</span></li>
                        </ul>
                        <p><i>Vui lòng đăng nhập và đổi mật khẩu để bảo mật tài khoản.</i></p>
                        <br/>
                        <p>Trân trọng,</p>
                        <p><b>Admin Team</b></p>
                    </div>

                    <div class='footer'>                        
                        <img src='cid:LogoID' alt='TDTFM Logo'/>
                        <p class='university'>TDT FURNITURE MANAGEMENT</p>
                        <p>Ton Duc Thang University</p>
                        <p>C004 - 19 Nguyen Huu Tho Street, Tan Hung Ward, Ho Chi Minh City</p>
                        <p>Email: <a href='mailto:furnituremanagermentn@gmail.com'>furnituremanagermentn@gmail.com</a></p>
                    </div>
                </div>
            </body>
            </html>";

            SendEmail(toEmail, subject, body);
        }

        private void SendEmail(string toEmail, string subject, string htmlBody)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(_senderEmail, "Furniture Admin");
                mail.To.Add(toEmail);
                mail.Subject = subject;
                mail.IsBodyHtml = true; 

                AlternateView htmlView = AlternateView.CreateAlternateViewFromString(htmlBody, null, MediaTypeNames.Text.Html);

                string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo.png");

                if (!File.Exists(imagePath))
                {
                    throw new Exception($"No image found at: {imagePath}");
                }

                LinkedResource logo = new LinkedResource(imagePath, "image/png");
                logo.ContentId = "LogoID";
                logo.TransferEncoding = System.Net.Mime.TransferEncoding.Base64; 
                htmlView.LinkedResources.Add(logo);

                mail.AlternateViews.Add(htmlView);

                SmtpClient smtp = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    EnableSsl = true,
                    Credentials = new NetworkCredential(_senderEmail, _senderPassword)
                };

                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message);
            }
        }
    }
}
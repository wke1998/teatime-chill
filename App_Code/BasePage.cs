using System;
using System.Configuration;
using System.Net.Mail;
using System.Web.UI;

namespace Order.App_Code
{
    public class BasePage : System.Web.UI.Page
    {
        protected readonly string oracleConnOQ1 = ConfigurationManager.AppSettings["DB_Development"].ToString();
        protected readonly string oracleConnOP1 = ConfigurationManager.AppSettings["DB_Production"].ToString();
        protected readonly Oracle_Repo repo = new Oracle_Repo();

        public void PopMsg(string message, string icon)
        {
            string popBox = $@"
                Swal.fire({{
                    html:'{message}',
                    icon:'{icon}'
                }});
            ";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "", popBox, true);
        }

        public void SendErrorEmail(string subject, Exception error)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("your_email@your_domain.com");
                mail.To.Add("your_email@your_domain.com");
                mail.Subject = subject;
                mail.Body = $@"錯誤訊息:{error.Message}{Environment.NewLine} 
                            +錯誤位置:{error.StackTrace}{Environment.NewLine}
                            +錯誤來源:{error.Source}{Environment.NewLine}";
                mail.Priority = MailPriority.High;
                mail.IsBodyHtml = false;

                // 設定SMTP伺服器
                SmtpClient smtpServer = new SmtpClient();
                smtpServer.Host = "your_smtp_server";
                smtpServer.Send(mail);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void SendErrorEmail(string subject, string error)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("your_email@your_domain.com");
                mail.To.Add("your_email@your_domain.com");
                mail.Subject = subject;
                mail.Body = $@"錯誤訊息:{error}{Environment.NewLine}";
                mail.Priority = MailPriority.High;
                mail.IsBodyHtml = false;

                // 設定SMTP伺服器
                SmtpClient smtpServer = new SmtpClient();
                smtpServer.Host = "your_smtp_server";
                smtpServer.Send(mail);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }



    }
}
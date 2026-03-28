// Extracted from Monolith
public class EmailSender
{
	public void Send(string fromAddress, string toAddress, string subject, string body)
	{
		MailMessage mailMessage = new MailMessage();
		mailMessage.From = new MailAddress(fromAddress);
		mailMessage.To.Add(toAddress);
		mailMessage.Subject = subject;
		mailMessage.Body = body;
		SmtpClient smtpClient = new SmtpClient("smtp.gmail.com");
		smtpClient.Port = 587;
		smtpClient.Credentials = new NetworkCredential(fromAddress, "L34dw0rk5") as ICredentialsByHost;
		smtpClient.EnableSsl = true;
		ServicePointManager.ServerCertificateValidationCallback = (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) => true;
		smtpClient.Send(mailMessage);
	}

	public void SendExternal(string fromAddress, string toAddress, string subject, string body)
	{
		Application.OpenURL("mailto:" + toAddress + "?subject=" + subject + "&body=" + body);
	}
}

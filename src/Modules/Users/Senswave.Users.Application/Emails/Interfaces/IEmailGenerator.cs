namespace Senswave.Users.Application.Emails.Interfaces;
public interface IEmailGenerator
{
    string GenerateEmail(string subjectName, string content);
}

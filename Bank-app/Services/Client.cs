using System;
using System.Linq;

namespace Bank_app.Services;

public class Client
{
    public string Name { get; private set; }
    public string Surname { get; private set; }
    public string PersonalNumber { get; private set; }
    public TransferServices Account { get; private set; }

    public Client(string name, string surname, string personalNumber, TransferServices account)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(surname))
        {
            throw new ArgumentException("Surname cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(personalNumber) ||
            personalNumber.Length != 11 ||
            !personalNumber.All(char.IsAsciiDigit))
        {
            throw new ArgumentException("Personal number must contain exactly 11 digits.");
        }

        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        this.Name = name;
        this.Surname = surname;
        this.PersonalNumber = personalNumber;
        this.Account = account;
    }
    
    
}
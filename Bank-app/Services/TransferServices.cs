namespace Bank_app.Services;

public class TransferServices
{
    public string Currency { get; private set; } 
    public decimal Balance { get; private set; }
    public string Iban { get; private set; }

    public TransferServices(string iban, decimal balance, string currency)
    {
     
        if (string.IsNullOrWhiteSpace(iban) || iban.Length != 22)
        {
            throw new ArgumentException("IBAN must be exactly 22 characters long.");
        }
        if (balance < 0)
        {
            throw new ArgumentException("Balance cannot be negative.");
        }
        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
        {
            throw new ArgumentException("Currency must be exactly 3 characters long.");
        }
        
        this.Currency = currency;
        this.Iban = iban;
        this.Balance = balance;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.");
        }
        this.Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.");
        }

        if (amount > this.Balance)
        {
            throw new InvalidOperationException("Insufficient balance.");
        }
        this.Balance -= amount;
    }
    
    public void Transfer(TransferServices recipient, decimal amount)
    {
        if (recipient == null)
        {
            throw new ArgumentNullException(nameof(recipient));
        }

        if (this.Iban == recipient.Iban)
        {
            throw new InvalidOperationException("Cannot transfer money to the same account.");
        }

        if (this.Currency != recipient.Currency)
        {
            throw new InvalidOperationException("Currencies must match.");
        }

        this.Withdraw(amount);
        recipient.Deposit(amount);
    }
}
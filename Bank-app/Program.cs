using Bank_app.Services;

// Create accounts
TransferServices account1 = new TransferServices("GE12345678901234567890", 1000, "GEL");
TransferServices account2 = new TransferServices("GE09876543210987654321", 500, "GEL");

// Create clients
Client shota = new Client("Shota", "Beridze", "12345678901", account1);
Client giorgi = new Client("Giorgi", "Maisuradze", "12345678902", account2);

// Initial balances
Console.WriteLine($"Shota: {shota.Account.Balance} GEL");
Console.WriteLine($"Giorgi: {giorgi.Account.Balance} GEL");

// Deposit
shota.Account.Deposit(200);

Console.WriteLine($"Shota: {shota.Account.Balance} GEL");

// Withdraw
giorgi.Account.Withdraw(100);

Console.WriteLine($"Giorgi: {giorgi.Account.Balance} GEL");

// Transfer
shota.Account.Transfer(giorgi.Account, 300);

Console.WriteLine("----- After Transfer -----");
Console.WriteLine($"Shota: {shota.Account.Balance} GEL");
Console.WriteLine($"Giorgi: {giorgi.Account.Balance} GEL");

// Final balances
Console.WriteLine($"Shota: {shota.Account.Balance} GEL");
Console.WriteLine($"Giorgi: {giorgi.Account.Balance} GEL");
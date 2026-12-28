// «Если было легко»: перевод между счетами
Account ivan = new Account();
ivan.Owner = "Иван";
ivan.Deposit(1000);

Account maria = new Account();
maria.Owner = "Мария";

ivan.Transfer(maria, 250);
ivan.Show();
maria.Show();

ivan.Transfer(maria, 10000);
ivan.Show();
maria.Show();

class Account
{
    public string Owner = "";
    public int Balance;

    public void Deposit(int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма должна быть положительной");
            return;
        }
        Balance = Balance + amount;
    }

    public void Withdraw(int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма должна быть положительной");
            return;
        }
        if (amount > Balance)
        {
            Console.WriteLine("Недостаточно средств");
            return;
        }
        Balance = Balance - amount;
    }

    public void Transfer(Account other, int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма должна быть положительной");
            return;
        }
        if (amount > Balance)
        {
            Console.WriteLine("Недостаточно средств");
            return;
        }
        Balance = Balance - amount;
        other.Balance = other.Balance + amount;
    }

    public void Show()
    {
        Console.WriteLine($"Счёт {Owner}: баланс {Balance} руб");
    }
}
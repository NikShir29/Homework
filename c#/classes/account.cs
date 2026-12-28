// Задание 3. Банковский счёт
Account acc = new Account();
acc.Owner = "Иван";
acc.Deposit(1000);
acc.Withdraw(300);
acc.Show();
acc.Withdraw(5000);
acc.Deposit(-100);
acc.Show();

// Методы Deposit и Withdraw инкапсулируют проверки корректности операции:
// любое изменение баланса через эти методы проходит проверку (положительная сумма, достаточность средств),
// а при отказе выполняется ранний return до изменения Balance.
// Если убрать проверку из Withdraw и вызвать снятие 5000 при балансе 700,
// баланс уйдёт в минус и станет равен -4300 руб.
// (Примечание: чтобы полностью запретить обход методов присваиванием снаружи, поле Balance закрывают модификатором private.)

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

    public void Show()
    {
        Console.WriteLine($"Счёт {Owner}: баланс {Balance} руб");
    }
}
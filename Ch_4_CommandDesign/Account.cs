using System.Text;
using static System.Console;

namespace Ch_4_CommandDesign;

public class Account
{
    private int _balance;
    private readonly int _overdDraftLimit;

    public void Deposit(int amount)
    {
        _balance += amount;
        WriteLine($"Deposit amount ${amount}  ");
        WriteLine($"Balance is ${_balance}");
    }

    public bool Withdraw(int amount)
    {
        if (_balance - _overdDraftLimit < amount) return false;
        _balance -= amount;
        WriteLine($"Withdraw amount ${amount}");
        WriteLine($"Balance is ${_balance}");
        return true;
    }

    public int GetBalance => _balance;
}
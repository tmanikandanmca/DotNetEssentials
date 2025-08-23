namespace Ch_4_CommandDesign;

//Command Interface 
public interface ICommand
{
    void Execute();
    void Undo();
}

//Concrete Command
public class BankAccountCommand : ICommand
{
    private readonly Account _account;
    private readonly ActionType _actionType;
    private readonly int _amount;
    private bool _isExecuted;
    
    public enum ActionType
    {
        Deposit,
        Withdraw
    }

    public BankAccountCommand(Account account, 
        ActionType actionType, 
        int amount)
    {
        _account = account;
        _actionType = actionType;
        _amount = amount;
    }
    public void Execute()
    {
        switch (_actionType)
        {
            case ActionType.Deposit:
                _account.Deposit(_amount);
                _isExecuted=true;
                break;
            
            case ActionType.Withdraw:
                _isExecuted=_account.Withdraw(_amount);
                break;
            
            default:
                break;
        }
    }

    public void Undo()
    {
        if (!_isExecuted) return;
        switch (_actionType)
        {
            case ActionType.Deposit:
                _isExecuted= _account.Withdraw(_amount);
                break;
            case ActionType.Withdraw:
                _account.Deposit(_amount);
                _isExecuted=true;
                break;
            default:
                break;
        }   
    }
}

 

    
 
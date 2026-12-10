// atm belongs to one bank, any bank debit card can be used to withdraw, both checking and savings,
// withdrawal limits - 1000 per transaction, 2000 per day per card
// deposit limits - 5000 per transaction, with at most 50 notes per deposit
// atm holds - 100, 50, 20, max of 2000 per type

//i will say only if bank confirms the success that's when i will either dispense the cash or deposit, 
// after 3 wrong pins, account should be disabled
//when atm runs low, users can only deposit not withdrawal still within limits

public class Solution
{
    // to show banks and their account types on the screen
    List<Bank> GetBank(string bankName)
    {
        return Banks.FirstOrDefault(b => string.Equals(b.Name == bankName));
    }
    //
    bool UpsertSession(int userId, string bankName, string accountType, string cardNumber, int numberOfAttempts)
    {
        if(userSessions[userId] != null)
        {
            var userSession = userSessions[userId];
            if(userSession.NumberOfAttempts > 3)
            {
                return false;
            }
        }
        else
        {
        var userSession = new UserSession()
        {
            UserId = userId,
            Bank = new Bank()
            {
                Name = bankName,
                AccountType = accountType
            },
            CardNumber = cardNumber,
            NumberOfAttempts = numberOfAttempts + 1
        };
        userSessions[userId] = userSession;
        }
        return true;

    }
    int ShowBalance(int userId,  string bankName, string debitNumber)
    {
        long amount = Convert.ToDouble(CheckBalancePaymentProvider(userId,bankName,debitNumber));
        return amount;
    }
    Transaction withdraw(Guid transactionid, int userId, string bankName, TransactionType transactionType, long amount, List<Note> notes)
    {
        // first check if notes exist, then create a transaction of type hold, once success from payment provider, then update the status to success and dispense
        // mainly if same transactionid exists, then don't duplicate it based on status retry
        var availableNotes ;
        foreach(var note in notes)
        {
            if(notes[note].Count < note.Count)
            {
                return;
            }
        }
        var transaction = PaymentProvider(userId,transactionid,amount,transactionType);

    }

    Transaction Deposit(Guid transactionId, int userId, long amount, string bankName, TransactionType transactionType, List<Note> notes)
    {
         var availableNotes ;
        foreach(var note in notes)
        {
            if(notes[note].Count > notes[note].Count + note.Count)
            {
                return;
            }
        }
        var transaction = PaymentProvider(userId,transactionid,amount,transactionType);
    }

    bool CheckPin(int userId, string bankName, string cardNumber, int pin)
    {
        
    }

    string CheckBalancePaymentProvider(int userId, string bankName, string debitNumber)
    {
        var httpClient = new HttpClient();
        Task<HttpResponseMessage> response;
        try
        {
            response = httpClient.GetAsync();
            if(!response.IsCompletedSuccessfully)
            {
                var error = response.Status;
                if(error.ToString() == "Temporary")
                {
                    var timer = new Timer();
                    for(int i = 0; i< 3; i++)
                    {
                        timer.ConfigureAwait(10);
                        response = httpClient.GetAsync();
                    }
                }
            }
        }
        catch (System.Exception)
        {
            
            throw;
        }
        return response.Result.ToString();
    }
    bool PaymentProvider(int userId, Guid transactionId, long amount, TransactionType transactionType)
    {
        var httpClient = new HttpClient();
        var transaction;
        if(transaction[transactionId] == null)
        {
            transaction = new Transaction();
            transactions[transactionId] = transaction;
        }
        else
        {
        transaction[transactionId] = "Hold";
        }
        Task<HttpResponseMessage> response;
        try
        {
            response = httpClient.PostAsync("", new HttpContent(){userId, transactionId, amount});
            if(!response.IsCompletedSuccessfully)
            {
                var error = response.Status;
                transactions[transactionId].Status = error;
                if(error.ToString() == "Temporary")
                {
                    var timer = new Timer();
                    for(int i = 0; i< 3; i++)
                    {
                        timer.ConfigureAwait(10);
                        response = httpClient.GetAsync();
                    }
                }
                elseif(error.ToString() == "Persistent")
                {
                    response.Status = error.ToString();
                }
                el(response.IsCompletedSuccessfully)
                {
                    transactions[transactionId].Status = "Completed";
                }

            }
            else
            {
                transactions[transactionId].Status = "Completed";
            }
        }
        catch (System.Exception)
        {
          
        }
        return transaction;
    }
    public List<Bank> Banks = new List<Bank>();
    public Dictionary<int, UserSession> userSessions = new Dictionary<int, UserSession>();
    public Dictionary<int , int > notes = new System.Collections.Generic.Dictionary<int , int>();
    public Dictionary<Guid , Transaction> transactions = new System.Collections.Generic.Dictionary<Guid , Transaction>();
public class ATM
{
    public int Key {get;set;}
    public List<Bank> Banks {get;set;}
    public List<Transaction> Transactions {get;set;}
    public List<UserSession> UserSessions {get;set;}
    public List<Note> Notes {get;set;}
}

public class Note
{
    public int Key {get;set;}
    public NoteType NoteType {get;set;}
    public int Count {get;set;}
}
public enum NoteType
{
    Hundreds,
    Fifties,
    Twenties
}

public class UserSession
{
    public int UserId {get;set;}
    public Bank Bank {get;set;}
    public string CardNumber {get;set;}
    public int NumberOfAttempts {get;set;}
}
public class Bank
{
    public int Key {get;set;}
    public string Name {get;set;}
    public string AccountType {get;set;}
}

public class Transaction
{
    public int Key {get;set;}
    public Guid UniqueId {get;set;}
    public int UserId {get;set;}
    public long Amount {get;set;}
    public string Status {get;set;}
    public TransactionType TransactionType {get;set;}
    public Bank Bank {get;set;}
}

public enum TransactionType
{
    Withdrawal,
    Deposit,
    CheckBalance
}
}
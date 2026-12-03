using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace M02.Checkout.DesignPatterns;

// State: an object behaves differently depending on the state it's in; each state is its own class.
public static class State
{
    // ❌ BEFORE
    // Problem: every method checks the current state.
    //   - Adding OutOfService meant editing EVERY method (marked NEW); miss one = a bug.
    //   - What is allowed in one state is spread across the whole class.
    public class AtmBefore
    {
        private string _state = "CardInserted";
        private int _cash = 500;

        public void EnterPin(string pin)
        {
            if (_state == "OutOfService") throw new InvalidOperationException("Out of service.");   // NEW
            if (_state != "CardInserted") throw new InvalidOperationException("PIN not expected now.");
            if (pin == "1234") _state = "Authenticated";
        }

        public string Withdraw(int amount)
        {
            if (_state == "OutOfService") throw new InvalidOperationException("Out of service.");   // NEW
            if (_state != "Authenticated") throw new InvalidOperationException("Enter PIN first.");
            if (amount <= 0 || amount > _cash) throw new InvalidOperationException("Amount not available.");
            _cash -= amount;
            if (_cash == 0) _state = "OutOfService";                                               // NEW
            return $"Dispensed {amount}";
        }
    }

    // ✅ AFTER

    // The state interface: every action the ATM supports.
    // How this solves it: each state must decide what every action means for it (the compiler checks).
    public interface IAtmState
    {
        IAtmState EnterPin(string pin);                        // returns the NEXT state
        (IAtmState Next, string Result) Withdraw(int amount);
    }

    // How this solves it: everything allowed before the PIN is in one class.
    public class CardInserted(int cash) : IAtmState
    {
        // Demo PIN check; a real ATM asks the bank.
        public IAtmState EnterPin(string pin) => pin == "1234" ? new Authenticated(cash) : this;

        public (IAtmState, string) Withdraw(int amount) =>
            throw new InvalidOperationException("Enter PIN first.");
    }

    // How this solves it: withdrawing only works here, with no status check needed.
    // It also picks the next state: the last note dispensed → OutOfService.
    public class Authenticated(int cash) : IAtmState
    {
        public IAtmState EnterPin(string pin) =>
            throw new InvalidOperationException("Already authenticated.");

        public (IAtmState, string) Withdraw(int amount)
        {
            if (amount <= 0 || amount > cash) throw new InvalidOperationException("Amount not available.");

            var left = cash - amount;
            IAtmState next = left == 0 ? new OutOfService() : new Authenticated(left);
            return (next, $"Dispensed {amount}");
        }
    }

    // The added state: rejects everything.
    // How this solves it: one new class + the one transition above. CardInserted's and AtmAfter's logic didn't change.
    public class OutOfService : IAtmState
    {
        public IAtmState EnterPin(string pin) => throw new InvalidOperationException("Out of service.");

        public (IAtmState, string) Withdraw(int amount) =>
            throw new InvalidOperationException("Out of service.");
    }

    // The context: delegates to the current state and stores the next one.
    // How this solves it: no ifs; a new state = a new class + the transitions into it.
    // Not thread-safe: one ATM serves one customer at a time.
    public class AtmAfter
    {
        private IAtmState _state = new CardInserted(cash: 500);

        public void EnterPin(string pin) => _state = _state.EnterPin(pin);

        public string Withdraw(int amount)
        {
            (_state, var result) = _state.Withdraw(amount);
            return result;
        }
    }

    // ===== What goes in Program.cs =====
    // Nothing to register: the context is stateful (one per session), never a shared DI singleton.
    public static class Program
    {
        public static void Run(string[] args)
        {
            var app = WebApplication.CreateBuilder(args).Build();

            // POST /atm/withdraw?pin=1234&amount=100  → a new session per call (demo only)
            app.MapPost("/atm/withdraw", (string pin, int amount) =>
            {
                var atm = new AtmAfter();
                try
                {
                    atm.EnterPin(pin);
                    return Results.Ok(atm.Withdraw(amount));
                }
                catch (InvalidOperationException ex) { return Results.Conflict(ex.Message); }
            });

            app.Run();
        }
    }
}

// For comparison:
//   Strategy = the caller/config picks the behavior; strategies don't know each other.
//   State    = the object changes its own behavior; a state can decide the next one.
//   Few states, little behavior: an enum with guarded transitions is enough.
//   Across servers: guard in the DB, UPDATE ... SET Status = 'Paid' WHERE Id = @id AND Status = 'Pending'.

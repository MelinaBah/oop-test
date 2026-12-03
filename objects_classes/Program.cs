public class Customer {
    public string name;
    public int id;
    public double balance;

    public Customer(string init_name, int init_id) {
        name = init_name;
        id = init_id;
    }
    public Customer(string init_name, int init_id, double init_balance) {
        name = init_name;
        id = init_id;
        balance = init_balance;
    }
    public void Deposit(double amount) {
        balance += amount;
    }
    public void Withdraw(double amount) {
        if (balance >= amount) {
            balance -= amount;
        }
    }
    public double GetBalance() {
        return balance;
    }

    public static void Main(string[] args) {
    Customer aCustomer;
    aCustomer = new Customer("Daniel Efternavn", 30, 1000);
    Console.WriteLine(aCustomer.GetBalance());
    aCustomer.Deposit(100);

    Console.WriteLine(aCustomer.GetBalance());
    aCustomer.Withdraw(700);

    Console.WriteLine(aCustomer.GetBalance());    
    }
}

public class CustomerDatabase {
    public Customer[] customers;

    public CustomerDatabase() {
        Customer[] customers = new Customers[10];
    }
    public 
        
    

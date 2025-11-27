using System;
using System.Collections.Generic;

namespace Workshop5
{
    // ============================================
    // TASK 1: Encapsulation - BankAccount
    // ============================================
    class BankAccount
    {
        private string accountNumber;
        private double balance;

        public string AccountNumber
        {
            get { return accountNumber; }
        }

        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value > 0)
                    balance = value;
                else
                    Console.WriteLine("Balance must be greater than 0.");
            }
        }

        public BankAccount(string accountNumber, double initialBalance)
        {
            this.accountNumber = accountNumber;
            Balance = initialBalance;
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Deposited: {amount}");
            }
            else
            {
                Console.WriteLine("Invalid deposit amount.");
            }
        }

        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"Withdrawn: {amount}");
            }
            else
            {
                Console.WriteLine("Invalid withdraw amount.");
            }
        }
    }

    // ============================================
    // TASK 2: Inheritance - Vehicle, Car, Motorcycle
    // ============================================
    class Vehicle
    {
        public string Brand { get; set; }
        public int Speed { get; set; }

        public void Start()
        {
            Console.WriteLine("Vehicle started.");
        }

        public void Stop()
        {
            Console.WriteLine("Vehicle stopped.");
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Brand: {Brand}, Speed: {Speed}");
        }
    }

    class Car : Vehicle
    {
        public int Seats { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Car Brand: {Brand}, Speed: {Speed}, Seats: {Seats}");
        }
    }

    class Motorcycle : Vehicle
    {
        public string Type { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Motorcycle Brand: {Brand}, Speed: {Speed}, Type: {Type}");
        }
    }

    // ============================================
    // TASK 3: Method Overloading - Printer
    // ============================================
    class Printer
    {
        public void Print(string message)
        {
            Console.WriteLine(message);
        }

        public void Print(int number)
        {
            Console.WriteLine(number);
        }

        public void Print(string message, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(message);
            }
        }
    }

    // ============================================
    // TASK 4: Abstraction - Vehicle, Car, Bike
    // ============================================
    abstract class AbsVehicle
    {
        public abstract void StartEngine();
        public abstract void StopEngine();

        public void Display()
        {
            Console.WriteLine("This is a vehicle.");
        }
    }

    class AbsCar : AbsVehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Car engine started.");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Car engine stopped.");
        }
    }

    class AbsBike : AbsVehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Bike engine started.");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Bike engine stopped.");
        }
    }

    // ============================================
    // TASK 5: OOP - ElectronicDevice System
    // ============================================
    abstract class ElectronicDevice
    {
        private string brand;
        private double price;

        public string Brand { get { return brand; } set { brand = value; } }
        public double Price { get { return price; } set { price = value; } }

        public ElectronicDevice(string brand, double price)
        {
            Brand = brand;
            Price = price;
        }

        public abstract void ShowInfo();
    }

    class LaptopED : ElectronicDevice
    {
        public LaptopED(string brand, double price) : base(brand, price) { }

        public void TurnOnBattery()
        {
            Console.WriteLine("Laptop battery turned on.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Laptop Brand: {Brand}, Price: {Price}");
        }
    }

    class SmartphoneED : ElectronicDevice
    {
        public SmartphoneED(string brand, double price) : base(brand, price) { }

        public void EnableCamera()
        {
            Console.WriteLine("Smartphone camera enabled.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Smartphone Brand: {Brand}, Price: {Price}");
        }
    }

    class ElectronicsStore
    {
        private List<ElectronicDevice> devices = new List<ElectronicDevice>();

        public void AddDevice(ElectronicDevice device)
        {
            devices.Add(device);
        }

        public void RemoveDevice(ElectronicDevice device)
        {
            devices.Remove(device);
        }

        public void ShowAllDeviceDetails()
        {
            foreach (var device in devices)
            {
                device.ShowInfo();

                if (device is LaptopED lap)
                    lap.TurnOnBattery();
                else if (device is SmartphoneED phone)
                    phone.EnableCamera();

                Console.WriteLine("---------------------------------");
            }
        }
    }

    // ============================================
    // MAIN PROGRAM (ALL TASKS RUN HERE)
    // ============================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== TASK 1: BankAccount ===");
            BankAccount acc = new BankAccount("12345", 500);
            Console.WriteLine("Account Number: " + acc.AccountNumber);
            acc.Deposit(300);
            acc.Withdraw(200);
            Console.WriteLine("Final Balance: " + acc.Balance);

            Console.WriteLine("\n=== TASK 2: Vehicle Inheritance ===");
            Car car = new Car { Brand = "Toyota", Speed = 120, Seats = 5 };
            Motorcycle bike = new Motorcycle { Brand = "Honda", Speed = 80, Type = "Sports" };
            car.Start();
            car.DisplayInfo();
            bike.Start();
            bike.DisplayInfo();

            Console.WriteLine("\n=== TASK 3: Method Overloading ===");
            Printer p = new Printer();
            p.Print("Hello");
            p.Print(123);
            p.Print("Repeat", 3);

            Console.WriteLine("\n=== TASK 4: Abstraction ===");
            AbsCar ac = new AbsCar();
            AbsBike ab = new AbsBike();
            ac.Display();
            ac.StartEngine();
            ac.StopEngine();
            ab.Display();
            ab.StartEngine();
            ab.StopEngine();

            Console.WriteLine("\n=== TASK 5: Electronic Device Store ===");
            ElectronicsStore store = new ElectronicsStore();
            store.AddDevice(new LaptopED("Dell", 1500));
            store.AddDevice(new SmartphoneED("iPhone", 1200));
            store.ShowAllDeviceDetails();
        }
    }
}

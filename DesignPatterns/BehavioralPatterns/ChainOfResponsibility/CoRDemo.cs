using System;
/*Bir ödeme isteği, kullanıcı doğrulama, bakiye kontrolü, dolandırıcılık kontrolü ve ödeme işleme adımlarından geçerek başarıyla tamamlanacak. Eğer herhangi bir adım başarısız olursa zincir duracak.*/
namespace DesignPatterns.BehavioralPatterns.ChainOfResponsibility
{
    // Soyut Handler sınıfı
    public abstract class PaymentHandler
    {
        protected PaymentHandler nextHandler;

        public PaymentHandler SetNextHandler(PaymentHandler nextHandler)
        {
            this.nextHandler = nextHandler;
            return this.nextHandler; // Zincir oluşturmayı kolaylaştırmak için
        }

        public abstract void Handle(PaymentRequest request);
    }

    // Somut Handler sınıfları
    public class UserValidationHandler : PaymentHandler
    {
        public override void Handle(PaymentRequest request)
        {
            if (request.User.IsUserValid)
            {
                Console.WriteLine("Kullanıcı doğrulandı.");
                if (nextHandler != null)
                {
                    nextHandler.Handle(request);
                }
            }
            else
            {
                Console.WriteLine("Kullanıcı doğrulama başarısız.");
            }
        }
    }

    public class BalanceCheckHandler : PaymentHandler
    {
        public override void Handle(PaymentRequest request)
        {
            if (request.User.Balance >= request.Amount)
            {
                Console.WriteLine("Bakiye yeterli.");
                if (nextHandler != null)
                {
                    nextHandler.Handle(request);
                }
            }
            else
            {
                Console.WriteLine("Yetersiz bakiye.");
            }
        }
    }

    public class FraudCheckHandler : PaymentHandler
    {
        public override void Handle(PaymentRequest request)
        {
            if (!request.User.IsFraudulent)
            {
                Console.WriteLine("Dolandırıcılık kontrolü geçti.");
                if (nextHandler != null)
                {
                    nextHandler.Handle(request);
                }
            }
            else
            {
                Console.WriteLine("Dolandırıcılık tespit edildi.");
            }
        }
    }

    public class ProcessPaymentHandler : PaymentHandler
    {
        public override void Handle(PaymentRequest request)
        {
            request.User.DeductBalance(request.Amount);
            Console.WriteLine($"Ödeme {request.Amount} TL başarıyla işlendi. Kalan bakiye: {request.User.Balance} TL");
        }
    }

    // İstek ve kullanıcı sınıfları
    public class PaymentRequest
    {
        public User User { get; private set; }
        public double Amount { get; private set; }

        public PaymentRequest(User user, double amount)
        {
            User = user;
            Amount = amount;
        }
    }

    public class User
    {
        public string Name { get; set; }
        public double Balance { get; set; }
        public bool IsUserValid { get; set; }
        public bool IsFraudulent { get; set; }

        public User(string name, double balance, bool isUserValid, bool isFraudulent)
        {
            Name = name;
            Balance = balance;
            IsUserValid = isUserValid;
            IsFraudulent = isFraudulent;
        }

        public void DeductBalance(double amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
            }
            else
            {
                throw new InvalidOperationException("Yetersiz bakiye!");
            }
        }
    }

    // Zincir oluşturma ve kullanma
    public class CorDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Chain of Responsibility Demo ===");
            
            // Zincir oluşturma
            PaymentHandler userValidation = new UserValidationHandler();
            PaymentHandler balanceCheck = new BalanceCheckHandler();
            PaymentHandler fraudCheck = new FraudCheckHandler();
            PaymentHandler processPayment = new ProcessPaymentHandler();

            // Zinciri birbirine bağla
            userValidation.SetNextHandler(balanceCheck)
                         .SetNextHandler(fraudCheck)
                         .SetNextHandler(processPayment);

            // Başarılı senaryo
            Console.WriteLine("\n1. Başarılı Ödeme Senaryosu:");
            User validUser = new User("Ahmet", 1000, true, false);
            PaymentRequest request1 = new PaymentRequest(validUser, 500);
            userValidation.Handle(request1);

            // Başarısız senaryo - Yetersiz bakiye
            Console.WriteLine("\n2. Yetersiz Bakiye Senaryosu:");
            User poorUser = new User("Mehmet", 300, true, false);
            PaymentRequest request2 = new PaymentRequest(poorUser, 500);
            userValidation.Handle(request2);

            // Başarısız senaryo - Fraud tespiti
            Console.WriteLine("\n3. Fraud Tespiti Senaryosu:");
            User fraudulentUser = new User("Hacker", 2000, true, true);
            PaymentRequest request3 = new PaymentRequest(fraudulentUser, 1500);
            userValidation.Handle(request3);

            // Başarısız senaryo - Geçersiz kullanıcı
            Console.WriteLine("\n4. Geçersiz Kullanıcı Senaryosu:");
            User invalidUser = new User("Ali", 800, false, false);
            PaymentRequest request4 = new PaymentRequest(invalidUser, 400);
            userValidation.Handle(request4);
        }
    }
}
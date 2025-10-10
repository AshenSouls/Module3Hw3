
// SRP — Принцип единственной ответственности

// Класс хранит данные о заказе
public class Order
{
    public string? Product { get; set; }
    public int Qty { get; set; }
    public double Price { get; set; }
}

// Считает итоговую сумму заказа
public class PriceCalc
{
    public double GetTotal(Order order)
    {
        return order.Qty * order.Price * 0.9; // скидка 10%
    }
}

// Обрабатывает оплату
public class Payment
{
    public void Process(string details)
    {
        Console.WriteLine("Оплата через: " + details);
    }
}

// Отправляет уведомление на email
public class MailService
{
    public void Send(string email)
    {
        Console.WriteLine("Письмо отправлено: " + email);
    }
}

// OCP — Принцип открытости/закрытости


// Базовый класс для сотрудников
public abstract class Worker
{
    public string? Name { get; set; }
    public double BaseSalary { get; set; }
    public abstract double GetSalary();
}

// Разные типы сотрудников (можно добавлять новые без изменения старых классов)
public class Staff : Worker
{
    public override double GetSalary() => BaseSalary * 1.2;
}

public class Contractor : Worker
{
    public override double GetSalary() => BaseSalary * 1.1;
}

public class Intern : Worker
{
    public override double GetSalary() => BaseSalary * 0.8;
}

// ISP — Принцип разделения интерфейсов


// Интерфейсы разделены по возможностям
public interface IPrint { void Print(string text); }
public interface IScan { void Scan(string text); }
public interface IFax { void Fax(string text); }

// Универсальный принтер (всё умеет)
public class FullPrinter : IPrint, IScan, IFax
{
    public void Print(string t) => Console.WriteLine("Печать: " + t);
    public void Scan(string t) => Console.WriteLine("Сканирование: " + t);
    public void Fax(string t) => Console.WriteLine("Факс: " + t);
}

// Простой принтер (только печатает)
public class SimplePrinter : IPrint
{
    public void Print(string t) => Console.WriteLine("Печать: " + t);
}


// DIP — Принцип инверсии зависимостей

// Абстракция для отправки уведомлений
public interface ISender
{
    void Send(string msg);
}

// Отправка по email
public class EmailSender : ISender
{
    public void Send(string msg)
    {
        Console.WriteLine("Email: " + msg);
    }
}

// Отправка по SMS
public class SmsSender : ISender
{
    public void Send(string msg)
    {
        Console.WriteLine("SMS: " + msg);
    }
}

// Сервис уведомлений зависит от интерфейса, а не от конкретной реализации
public class Notifier
{
    private readonly ISender sender;

    public Notifier(ISender sender)
    {
        this.sender = sender;
    }

    public void Notify(string msg)
    {
        sender.Send(msg);
    }
}


// Main — демонстрация всех принципов


class Program
{
    static void Main()
    {
        // === SRP ===
        var order = new Order { Product = "Ноут", Qty = 2, Price = 1000 };
        var calc = new PriceCalc();
        double total = calc.GetTotal(order);
        Console.WriteLine("Итого: " + total);

        var pay = new Payment();
        pay.Process("Банковская карта");

        var mail = new MailService();
        mail.Send("user@mail.com");

        // === OCP ===
        Worker w1 = new Staff { Name = "Миша", BaseSalary = 1000 };
        Worker w2 = new Intern { Name = "Дима", BaseSalary = 1000 };
        Console.WriteLine($"{w1.Name} зарплата: {w1.GetSalary()}");
        Console.WriteLine($"{w2.Name} зарплата: {w2.GetSalary()}");

        // === ISP ===
        var printer = new SimplePrinter();
        printer.Print("Документ");

        // === DIP ===
        var notifier = new Notifier(new EmailSender());
        notifier.Notify("Заказ подтверждён");
    }
}

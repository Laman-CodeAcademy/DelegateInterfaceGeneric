using System.Diagnostics;

namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task1
            //CardPayment cardPayment = new CardPayment();
            //CashPayment cashPayment = new CashPayment();

            // List<IPayment> payments = new List<IPayment>();
            // payments.Add(cardPayment);
            // payments.Add(cashPayment);

            // foreach (IPayment payment in payments)
            // {
            //     payment.Pay(20);
            //     payment.GetPaymentInfo();
            // }

            //Task2
            //IRepository<Student> repo = new InMemoryRepository<Student>();

            //Student student = new Student(1,"laman");
            //Student student2 = new Student(2,"fatima");
            //repo.Add(student);
            //repo.Add(student2);

            //List<Student> result = repo.GetAll();
            //foreach (var r in result)
            //{
            //    Console.WriteLine($"{r.Id} - {r.Name}");
            //}

            //Task3
            List<Product> products = new List<Product>()
            {
                new Product("iphone", 900),
                new Product("watch", 190),
                new Product("cap", 9)   
            };
            //filtrler
            ProductFilter price = p => p.Price > 100;  
            ProductFilter item = p => p.Name== "iphone";

            //
            Console.WriteLine("price greater than 100");
            List<Product> filteredProductsForPrice = FilterProducts(products, price);
            Print(filteredProductsForPrice);
            Console.WriteLine("iphones");
            List<Product> filteredProductsForItem = FilterProducts(products, item);
            Print(filteredProductsForItem);
        }
        //TASK3
        public delegate bool ProductFilter(Product product);
        static List<Product> FilterProducts(List<Product> products, ProductFilter filter)
        {
            List<Product> filteredList = new List<Product>();

            foreach (var p in products)
            {
                if (filter(p))
                    filteredList.Add(p);
            }

            return filteredList;
        }
        static void Print(List<Product> list)
        {
            foreach (var item in list)
                Console.WriteLine($"{item.Name} - {item.Price} AZN");
        }


    }
}

//Task1
interface IPayment
{

    void Pay(double amount);
     void  GetPaymentInfo();
}


class CardPayment:IPayment
{
    public void Pay(double amount)
    {
        Console.WriteLine($"kart odenis {amount}");
    }

    public void GetPaymentInfo()
    {
        Console.WriteLine( "odenis novu: Kart");
    }
}

class CashPayment : IPayment
{
    public void Pay(double amount)
    {
        Console.WriteLine($"negd odenis {amount}");
    }

    public void GetPaymentInfo()
    {
        Console.WriteLine("odenis novu: nagd");
    }
}


//Task2
interface IRepository<T>
{

    void Add(T amount);
    void Remove(T amount);
    List<T> GetAll();
}

class InMemoryRepository<T>: IRepository<T>
{
    private List<T> items = new List<T>();
    public void Add(T amount)
    {
        items.Add(amount);
        
    }
    public void Remove(T amount)
    {
        items.Remove(amount);
    }
    public List<T> GetAll()
    {
       Console.WriteLine(items);
        return items;
    }
}

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Student(int id, string name)
    {
        Id = id;
        Name = name;    
    }
}

//Task3

class Product
{
    public string Name { get; set; }
    public int Price { get; set; }

    public Product(string name, int price)
    {
        Name = name;
        Price = price;
    }
}
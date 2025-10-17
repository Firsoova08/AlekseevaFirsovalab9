using MyClass;
using Newtonsoft.Json;
namespace AlekseevaFirsovalab9
{
    internal class Program
    {
        static void Main(string[] args)
        {
          Person2 anton = new("Anton");
            Fruit apple = new() { Name = "Яблоко", Quantity = 5 };
            string json = JsonConvert.SerializeObject(apple);
            Console.WriteLine("B JSON: " + json);
            var deserialized = JsonConvert.DeserializeObject<Fruit>(json);
            Console.WriteLine($"Объект: {deserialized?.Name}{ deserialized?.Quantity} шт.");
        }
    }
}

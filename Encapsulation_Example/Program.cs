using Encapsulation_Example;

public class Program
{
    static void Main()
    {
        Product product = new Product("Laptop","HP",50000);
        Console.WriteLine(product.Name); 
        Console.WriteLine(product.Description);
        product.Update("HP Laptop", "HP50", 600000);

    }
}

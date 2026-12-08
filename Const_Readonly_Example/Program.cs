using Const_Readonly_Example;

public class Program
{
    static void Main()
    {
        Order order = new Order(101);

        Console.WriteLine(order.OrderId);

        decimal gst = order.CalculateGST(1000);

        Console.WriteLine(gst);

        
        // order.OrderId = 102;

      
         //Order.GST_RATE = 20;
    }
}

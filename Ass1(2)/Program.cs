Console.WriteLine("Welcome to our system!");
Console.WriteLine("Please enter your membership type:");
Console.WriteLine("Gold (1), Silver (2), Regular (3)");
string membershipType = Console.ReadLine().ToLower();
double invoiceValue;
double totalDiscount;
double finalPrice;
double Discount;

switch (membershipType)
{
    case "gold":
    case "1":
        Console.WriteLine("Please enter the invoice value:");
        invoiceValue = Convert.ToDouble(Console.ReadLine());
        Discount = (invoiceValue > 100) ? 0.25 : 0.20;
        break;
    case "silver":
    case "2":
        Console.WriteLine("Please enter the invoice value:");
        invoiceValue = Convert.ToDouble(Console.ReadLine());
        Discount = (invoiceValue > 100) ? 0.13 : 0.10;
        break;
    case "regular":
    case "3":
        Console.WriteLine("Please enter the invoice value:");
        invoiceValue = Convert.ToDouble(Console.ReadLine());
        Discount = (invoiceValue > 100) ? 0.05 : 0.07;
        break;
    default:
        Console.WriteLine("Unknown customer type.");
        return;
}
totalDiscount = invoiceValue * Discount;
finalPrice = invoiceValue - totalDiscount;

Console.WriteLine($"Total discount : {totalDiscount}\nFinal price:{finalPrice}");










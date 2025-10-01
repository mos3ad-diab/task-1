using System.Runtime.ConstrainedExecution;

Console.Write("Number of small carpets: ");
int smallcarpet = Convert.ToInt32(Console.ReadLine());
Console.Write("Number of large carpets: ");
int largecarpet = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Price per small room: $25");
Console.WriteLine("Price per large room: $35");
int cost = smallcarpet*25 + largecarpet*35;
Console.WriteLine($"Cost : ${cost}");
double tax = cost * 0.06;
Console.WriteLine($"tax : ${tax}");
Console.WriteLine("=========================");
double total = cost + tax;
Console.WriteLine($"total estimate : {total}");
Console.WriteLine("This estimate is valid for 30 days");
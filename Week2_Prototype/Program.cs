var first = new Order("Efren Taguibulosan", 150.00m);
var second = new Order("Lebron James", 85.50m);

Console.WriteLine($"Complete first order: {first.Complete()}");
Console.WriteLine($"Cancel completed order: {first.Cancel()}");
Console.WriteLine($"First IsCancelled: {first.IsCancelled}");
Console.WriteLine($"Cancel second order: {second.Cancel()}");
Console.WriteLine($"Second IsCancelled: {second.IsCancelled}");
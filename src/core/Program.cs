using core;

Console.WriteLine("Hello, World!");

Random r = new();
Parallel.For(0, 10, (i) =>
{
    List<int> random_num = new List<int>(500);
    for (int j = 0; j < 50; j++)
    {
        random_num.Add(r.Next(1_000_000));    
    }
    
    Console.WriteLine(random_num.GetPrimes().Display());
});

List<int> x = [1, 2, 3, 5, 7, 9, 20, 21, 23];
Console.WriteLine(x.Filter(n => n % 2 == 0).Display());
var f = (IEnumerable<int> a) => a.GetPrimes();
Console.WriteLine((x.GetOdd() | f).Display());

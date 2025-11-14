namespace core;

public static class TestExtensions
{
    extension(IEnumerable<int> source)
    {
        public IEnumerable<int> GetOdd() => source.Where(x => x % 2 != 0);
        
        public IEnumerable<int> Filter(Func<int, bool> predicate)
        {
            foreach (int num in source)
            {
                if (predicate(num))
                {
                    yield return num;
                }
            }
        }
        public IEnumerable<int> GetPrimes() => source.Where(x =>
        {
            if (x < 0)
            {
                return false;
            }

            if (x < 3)
            {
                return true;
            }

            if (x % 2 == 0)
            {
                return false;
            }

            for (int i = 3; i < x; i += 2)
            {
                if (x % i == 0)
                {
                    return false;
                }
            }

            return true;
        });

        public string Display() => $"[{source.Select(x => x.ToString()).Aggregate((a, b) => $"{a}, {b}")}]";
        
    }

    extension<T>(IEnumerable<T>)
    {
        public static IEnumerable<T> operator |(IEnumerable<T> x, Func<IEnumerable<T>, IEnumerable<T>> f) =>
            f(x);
    }
}
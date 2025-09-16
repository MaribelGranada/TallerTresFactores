namespace Models
{
    public abstract class NumberDecomposer
    {
        public int Number { get; set; }
        protected List<int> Factors { get; set; }

        protected NumberDecomposer(int number)
        {
            Number = number;
            Factors = new List<int>();
        }

        public abstract void Decompose();

        public void PrintDecomposition()
        {
            Console.Write($"{Number} = ");
            Console.WriteLine(string.Join(" x ", Factors));
        }

        protected void AddFactor(int factor)
        {
            Factors.Add(factor);
        }
    }
}


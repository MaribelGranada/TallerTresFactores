namespace Models
{
    public class PrimeFactorDecomposer : NumberDecomposer
    {
        public PrimeFactorDecomposer(int number) : base(number) { }

        public override void Decompose()
        {
            int n = Number;

            for (int divisor = 2; divisor <= n; divisor++)
            {
                while (n % divisor == 0)
                {
                    AddFactor(divisor);
                    n /= divisor;
                }
            }
        }
    }
}

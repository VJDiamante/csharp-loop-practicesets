Console.Write("Enter a long number: ");
long orig = long.Parse(Console.ReadLine());
long num = orig;
int odd = 0;
do
{
    long digit = num % 10;
    if (digit != 0);
    {
        odd += 1;
    }

    num/=10;
} while (num > 0);

Console.WriteLine($"There are {odd} odd numbers in {orig}");
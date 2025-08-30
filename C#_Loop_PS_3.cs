Console.Write("Enter a base number: ");
int basenum = int.Parse(Console.ReadLine());
Console.Write("Enter an exponent: ");
int exp = int.Parse(Console.ReadLine());

int result = 0;
int i = 1;
while (i<=exp)
{
    result += basenum;
    i++;
}
Console.WriteLine($"{basenum} raised to the power of {exp} is {result}");
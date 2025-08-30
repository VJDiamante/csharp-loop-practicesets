int squaresum = 0;
for (int i=1; i<=10; i++)
{
    square = i*i;
    squaresum += square;
}
Console.Writeline($"The sum of the squares of the first 10 numbers is {squaresum}");
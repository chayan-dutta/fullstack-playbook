using System.Numerics;
using Fundamentals;

Console.WriteLine("Hello, World!");

bool isPrime = PrimeNumber.IsPrime(7);
Console.WriteLine($"Is 7 a prime number? {isPrime}");

int toBeReversed = 56789;
int reversed = ReverseNumber.ReverseANumber(toBeReversed);
Console.WriteLine($"The reversed number of {toBeReversed} is {reversed}");

bool isPalindromeNum = CheckPalindrome.CheckPalindromeNumber(toBeReversed);
Console.WriteLine(isPalindromeNum);

int tobeCalculatedFact = 5;
BigInteger factorial = Factorial.FactorialOfNumber(tobeCalculatedFact);
Console.WriteLine("Factorial of {0} is {1}", tobeCalculatedFact, factorial);

Console.WriteLine("Enter the number of Fibonacci terms:");

if (int.TryParse(Console.ReadLine(), out int n))
    Fibonacci.PrintFibonacciUptoN(n);
else
    Console.WriteLine("Invalid input! Please enter a valid number.");


//Amstrong number
Console.WriteLine();
Console.WriteLine("Enter a number to check Armstrong number");
if (int.TryParse(Console.ReadLine(), out int num))
{
    bool result = ArmstrongNumber.IsArmstrongNumber(num);

    Console.WriteLine(result
        ? $"{num} is an Armstrong Number."
        : $"{num} is NOT an Armstrong Number.");
}
else
{
    Console.WriteLine("Invalid input! Please enter a valid number.");
}


// Palindrome number check
Console.WriteLine();
Console.WriteLine("Enter a number to check if it is a palindrome:");
if (int.TryParse(Console.ReadLine(), out int palindromeNum))
{
    bool isPalindrome = PalindromeNumber.IsPalindromeNumber(palindromeNum);
    Console.WriteLine(isPalindrome
        ? $"{palindromeNum} is a Palindrome Number."
        : $"{palindromeNum} is NOT a Palindrome Number.");
}
else
{
    Console.WriteLine("Invalid input! Please enter a valid number.");
}

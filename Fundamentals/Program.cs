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
using Fundamentals;

Console.WriteLine("Hello, World!");

bool isPrime = PrimeNumber.IsPrime(7);
Console.WriteLine($"Is 7 a prime number? {isPrime}");

int toBeReversed = 56789;
int reversed = ReverseNumber.ReverseANumber(toBeReversed);
Console.WriteLine($"The reversed number of {toBeReversed} is {reversed}");

bool isPalindromeNum = CheckPalindrome.CheckPalindromeNumber(toBeReversed);
Console.WriteLine(isPalindromeNum);
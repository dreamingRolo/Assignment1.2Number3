/* Write a menu driven application to perform calculation functions like 
 * addition, subtraction, multiplication, and division. */

do
{ 
    Console.WriteLine("Please enter the first number:");
    double input1 = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine("Please enter the second number:");
    double input2 = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine   ("Please enter an operation: \n" +
    "   A - addition \n" +
    "   S - subtraction \n" +
    "   M - multiplication \n" +
    "   D - division");

    switch (Console.ReadLine())
    {
        case "A":
        case "a":
            double sum = input1 + input2;
            Console.WriteLine($"The sum is: {sum}");
            break;
        case "S":
        case "s":
            double difference = input1 - input2;
            Console.WriteLine($"The difference is: {difference}");
            break;
        case "M":
        case "m":
            double product = input1 * input2;
            Console.WriteLine($"The product is: {product}");
            break;
        case "D":
        case "d":
            double quotient = input1 / input2;
            Console.WriteLine($"The quotient is: {quotient}");
            break;
    }

    Console.WriteLine("Would you like to continue? (y = yes, n = no)");
}
while (Console.ReadLine() == "y");

Console.WriteLine("Thank you. Good bye.");



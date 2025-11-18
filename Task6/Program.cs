namespace Task6;
public class Program
{
    public static void Main(string[] args)
    {
        //Ask the user to input marks
        Console.Write("Enter marks: ");
        string marksInput = Console.ReadLine();
        
        //Ask user to input total
        Console.Write("Enter total: ");
        string totalInput = Console.ReadLine();

        // TryParse converts text → number safely
        bool isMarksValid = int.TryParse(marksInput, out int marks);
        bool isTotalValid = int.TryParse(totalInput, out int total);
        
        //Using loop to ensure valid input
        if (!isMarksValid || !isTotalValid)
        {
            Console.WriteLine("Invalid input. Please enter valid integers.");
            return;
        }

        if (total == 0)
        {
            Console.WriteLine("Total cannot be zero.");
            return;
        }

        // BUG BEFORE:
        // double percentage = marks / total * 100;
        
        //Calculate the percentage
        /*
        *The output is not coming as expected because of integer division.
        *In C#, when you divide two integers, the result is also an integer, which means any decimal part is truncated.
        *To fix this, we need to ensure that at least one of the operands in the division is a double or float.
        */
        //FIX: convert to double before dividing
        double percentage = (double)marks / total * 100;
        
        //Print the percentage 
        Console.WriteLine($"Percentage = {percentage:F2}%");
    }
}

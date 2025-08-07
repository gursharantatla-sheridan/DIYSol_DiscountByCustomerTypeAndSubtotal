namespace DIYSol_DiscountByCustomerTypeAndSubtotal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create an app that calculates the total amount based on the type of customer and subtotal amount.
            // If the Customer type is R:
            // -- If the Subtotal is greater than or equal to 250, the Discount percent is 25 %.
            // -- If the Subtotal is greater than or equal to 100 and less than 250, the Discount percent is 10 %.
            // -- If the Subtotal is less than 100, the Discount percent is 0 %.
            
            // If the Customer type is C:
            // -- If the Subtotal is greater than or equal to 250, the Discount percent is 30 %.
            // -- If the Subtotal is less than 250, the Discount percent is 20 %.
            
            // The Discount Percent should display the percent(%) sign.
            // The Discounted Amount and Total should display the dollar($) sign.


            // Read the Customer Type
            Console.Write("Enter customer type (R or C): ");
            char customerType = Console.ReadLine().ToUpper()[0];

            // Read the Subtotal
            Console.Write("Enter subtotal: ");
            double subtotal = Convert.ToDouble(Console.ReadLine());

            double discountPercent = 0.0;

            switch (customerType)    // Switch statement to match the user's input
            {
                case 'R':
                    if (subtotal >= 250)    // Set the Discount Percent based on the subtotal
                        discountPercent = 0.25;
                    else if (subtotal >= 100 && subtotal < 250)
                        discountPercent = 0.10;
                    break;

                case 'C':
                    if (subtotal >= 250)    // Set the Discount Percent based on the subtotal
                        discountPercent = 0.30;
                    else
                        discountPercent = 0.20;
                    break;

                default:
                    Console.WriteLine("Invalid customer type. Please try again.");
                    break;
            }

            double discountAmount = subtotal * discountPercent;     // Calculate the discount
            double total = subtotal - discountAmount;               // Calculate the total

            // Display and format the result
            Console.WriteLine("Discount Percent: " + discountPercent.ToString("P1"));
            Console.WriteLine("Discounted Amount: " + discountAmount.ToString("C"));
            Console.WriteLine("Total: " + total.ToString("C"));
        }
    }
}

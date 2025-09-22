using browser.stack;

namespace browser
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StackBrowser stack = new StackBrowser();

            stack.OpenUrl("http");
            stack.OpenUrl("Udp");
            stack.OpenUrl("tcp");

            Console.WriteLine(stack.GetCurrent());

            stack.Back();

            Console.WriteLine(stack.GetCurrent());

            stack.Back();

            Console.WriteLine(stack.GetCurrent());

            stack.Back();

            stack.Forward();

            Console.WriteLine(stack.GetCurrent());
            
            stack.Forward();

            Console.WriteLine(stack.GetCurrent());

            stack.Forward();

            Console.WriteLine(stack.GetCurrent());

        }
    }
}

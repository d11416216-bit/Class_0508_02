namespace Class_0508_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Caller call = new Caller();

            call.CallName(new Student());

            call.CallName(new Person());
        }
    }
}

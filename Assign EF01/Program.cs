namespace Assign_EF01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using BookStoreContext db = new BookStoreContext();

            db.Database.EnsureCreated();

            Console.WriteLine("Database Created Successfully");
        }
    }
}

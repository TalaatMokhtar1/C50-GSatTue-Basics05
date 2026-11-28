namespace Assignment4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            // 1 - Add a private string password = "secret"; field to a Book class. Try to print it from Main
            // (outside the class). What happens, and why?

            //Book book = new Book();
            //Console.WriteLine(book.password);

            // اللي بيحصل: هيطلع Compile-time Error ومش هيرضى يعمل build:
            // السبب: لأن password معمول private، وأي عنصر نوعه private بيتشاف ويُستخدم
            // جوا نفس الـ class (Book) بس، ومينفعش نوصل له من بره الـ class زي Main (اللي جوا Program).
            #endregion



        }
    }
}

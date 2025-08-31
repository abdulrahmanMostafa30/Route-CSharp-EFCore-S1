using Route_CSharp_EFCore_S1.Contexts;

namespace Route_CSharp_EFCore_S1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ItiContext context = new ItiContext() ;
            
            var students = context.Students.ToList();

            foreach (var student in students)
            {
                Console.WriteLine($"{student.ID} - {student.FName} {student.LName} - Age: {student.Age}");
            }
            

        }
    }
}

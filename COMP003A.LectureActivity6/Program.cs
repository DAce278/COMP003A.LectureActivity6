using System.ComponentModel.DataAnnotations;

namespace COMP003A.LectureActivity6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student("Alex", 23);
            Student student2 = new Student("Jordan", 22);

            student1.DisplayInfo();
            student2.DisplayInfo();
        }
    }
 /* 1. Each Student object has their own data because they are separate objects and have their own set of data even though they share variable names.
 * 
 *  2. Main doesn't need to know how DisplayInfo works because when Main calls Student, Student already has access to DisplayInfo and knows how it works.
 * 
 *  3. This activity demonstrates encapsulation conceptually by having the ability to use DisplayInfo being set behind the student class, meaning there wouldn't
 *  be a direct connection between main and that information if it weren't hard coded.
 */
}




namespace MainProject.BasicPrograms.Level1
{
    class AveragePCM
    {
        public static void Main(string[] args)
        {
            int maths = 94;
            int physics = 95;
            int chemistry = 96;

            double average = (maths + physics + chemistry) / 3.0; //coz for the given num answer comes in points
            Console.WriteLine("Sam’s average mark in PCM is " + average);
        }
    }

}

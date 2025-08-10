namespace Lesson_13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Building building = new Building ("СПб, ул. Гастелло, д.12", 55, 21, 35);
            Console.WriteLine(building.Print());
            Console.WriteLine("Введите адрес здания");
            string address = Convert.ToString(Console.ReadLine());
            Console.WriteLine("Введите длину здания");
            double lenght = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите ширину здания");
            double width = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите высоту здания");
            double height = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите этажность здания");
            int floors = Convert.ToInt32(Console.ReadLine());
            MultiBuilding multiBuilding = new MultiBuilding(address, lenght, width, height, floors);
            Console.WriteLine(multiBuilding.Print());
            Console.ReadKey();
        }
    }
}

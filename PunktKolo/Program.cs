namespace PunktKolo
{
    class Program
    {
        public class Point
        {
            public float X { get; set; }
            public float Y { get; set; }
            public string? Name;

            public void Display()
            {
                Console.WriteLine($"X = {this.X} Y = {this.Y}");
            }

            public Point(string? name = "brak", float x = 0, float y = 0)
            {
                Name = name;
                X = x;
                Y = y;
            }
        }
        
        public class Circle : Point
        {
            public float Radius;

            public Circle(string? name = "brak", float x = 0, float y = 0, float radius = 0)
            {
                Radius = radius;
            }

            public void CalculateCircleArea()
            {
                Console.WriteLine($"Nazwa koła: {Name}");
                Console.WriteLine($"Promień: {Radius}");
                var result = (Math.PI * Radius * Radius);
                Console.WriteLine($"Pole koła: {Math.Round(Convert.ToDecimal(result),2)}");
            }
        }

        class Sphere : Circle
        {
            public Sphere(string? name, float radius)
            {
                Name = name;
                Radius = radius;
            }

            public void CalculateSphereVolume()
            {
                var result = (4/3 * Math.PI * Radius * Radius * Radius);
                var roundedResult = Math.Round(Convert.ToDecimal(result),2);
                Console.Write($"Objętość kuli: {roundedResult}");
            }
        }
        
        public static void Main(string[] args)
        {
            var circle1 = new Circle("myCircle",4,4,8);
            circle1.CalculateCircleArea();

            Console.WriteLine("\n");
            
            var sphere1 = new Sphere("mySphere", 9);
            sphere1.CalculateSphereVolume();
        }
    }
}
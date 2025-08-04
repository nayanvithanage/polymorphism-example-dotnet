public class Program
{
    public static void Main(string[] args)
    {
        // Create a list of Animal objects
        List<Animal> animals = new List<Animal>();
        animals.Add(new Dog());
        animals.Add(new Cat());

        foreach (Animal animal in animals)
        {
            animal.MakeSound(); // Polymorphic call to MakeSound
        } 
    }
}

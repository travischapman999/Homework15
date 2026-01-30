using AnimalKingdom;
public class Program
{
	public static void Main()
	{
		Dog dog = new Dog();
		Cat cat = new Cat();
		Bird bird = new Bird();
		dog.Sleep();
		dog.Eat();
		dog.Bark();
		cat.Sleep();
		cat.Eat();
		cat.Meow();
		bird.Sleep();
		bird.Eat();
		bird.Fly();
	}
}
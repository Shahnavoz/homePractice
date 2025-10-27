namespace Domain;

public class Trainer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }

    public Trainer(string name, int age)
    {
        Name = name; Age = age;
    }
}

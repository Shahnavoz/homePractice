public class Member
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public int Age { get; set; }
    public string SelectedSport { get; set; }


    public Member(string fullName, int age, string sportKind)
    {
        FullName = fullName;
        Age = age;
        SelectedSport = sportKind;
    }

}
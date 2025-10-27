public interface IMember
{
    public void AddMember(Member member);
    public void ShowAllMembers();
    public void UpdateMember(int age, int id);
    public void DeleteMember(int id);
}
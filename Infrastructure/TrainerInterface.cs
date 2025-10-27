using Domain;

public interface ITrainer
{
    public void AddTrainer(Trainer trainer);
    public void ShowAllTrainers();
    public void UpdateTrainerByAge(int newAge,int id);
    public void DeleteTrainerById(int id);
}
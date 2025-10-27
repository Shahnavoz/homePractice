using Domain;
using Infrastructure;

TrainerService trainerService = new TrainerService();
// Trainer trainer = new Trainer("Madina", 26);
// trainerService.AddTrainer(trainer);
// trainerService.ShowAllTrainers();
// trainerService.DeleteTrainerById(5);

MemberService memberService = new MemberService();
// Member member = new Member("Amir Samiev", 22, "Box");
// memberService.AddMember(member);
// memberService.UpdateMember(24, 2);
memberService.ShowAllMembers();



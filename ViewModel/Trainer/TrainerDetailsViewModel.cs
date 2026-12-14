using MVC_02.Entites.Enums;

namespace MVC_02.ViewModel.Trainer
{
    public class TrainerDetailsViewModel : TrainerViewModel
    {
        public string DateOfBirth { get; set; }
        public string Address { get; set; }
       public Spciality Spciality { get; set; }
    }
}

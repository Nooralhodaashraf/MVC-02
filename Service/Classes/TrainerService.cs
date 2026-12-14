using AutoMapper;
using MVC_02.Entites;
using MVC_02.Repositories.Classes;
using MVC_02.Repositories.Interfaces;
using MVC_02.Service.Interfaces;
using MVC_02.ViewModel.Member;
using MVC_02.ViewModel.Trainer;

namespace MVC_02.Service.Classes
{
    public class TrainerService : ITrainerService
    {

        private readonly ITrainerRepository  trainerRepo;
        private readonly IMapper mapper;

        public TrainerService(ITrainerRepository trainerRepo, IMapper mapper)
        {
            this.trainerRepo = trainerRepo;
            this.mapper = mapper;
        }





        public async Task<bool> AddAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            if (await trainerRepo.CheckPhoneEmailAsync(T => T.Phone == createTrainer.Phone))
                return false;


            if (await trainerRepo.CheckPhoneEmailAsync(T => T.Email == createTrainer.Email))
                return false;

            var trainer = mapper.Map<Trainer>(createTrainer);
            var result = await trainerRepo.AddAsync(trainer, ct) > 0;



            return true;
        }






        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefault(T => T.Id == id, ct);
            if (trainer is null) return false;

            //var flag = await membershipRepository.AnyAsync(M => M.MemberId == id && M.EndDate > DateTime.Now, ct);
            //if (flag) return false;

            return await trainerRepo.DeleteAsync(trainer, ct) > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainerAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepo.GetAllAsync(ct);
          

            var trainerVM = mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
            return trainerVM;
        }

        public async Task<TrainerDetailsViewModel> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefault(T => T.Id == id, ct);
            if (trainer is null) return null;

            return mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<UpdateTrainerViewModel> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefault(T => T.Id == id, ct);
            if (trainer is null) return null;
            var trainerVM = mapper.Map<UpdateTrainerViewModel>(trainer);
            return trainerVM;
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel updateTrainer, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefault(T => T.Id == id, ct);
            if (trainer is null) return false;
            if (await trainerRepo.CheckPhoneEmailAsync(T => T.Email == updateTrainer.Email && T.Id != id)) return false;
            if (await trainerRepo.CheckPhoneEmailAsync(T => T.Phone == updateTrainer.Phone && T.Id != id)) return false;
            mapper.Map(updateTrainer, trainer);
            return await trainerRepo.UpdateAsync(ct) > 0;
        }
    }
}

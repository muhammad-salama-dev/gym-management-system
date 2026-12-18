using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystemBLL.ViewModels;

namespace GymManagementSystemBLL.Services.Interfaces
{
    public interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetAllTrainer();
        bool CreateTrainer(CreateTrainerViewModel CreatedTrainer);
        TrainerViewModel? GetTrainerDetails(int TrainerId);
        TrainerToUpdateViewModel? GetTrainerToUpdate(int TrainerId);
        bool UpdateTrainerDetails(int id, TrainerToUpdateViewModel updateTrainer);
        bool RemoveTrainer(int TrainerId);
    }
}

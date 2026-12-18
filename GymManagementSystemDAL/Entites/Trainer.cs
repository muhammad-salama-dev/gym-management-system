using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystemDAL.Entites.Enums;

namespace GymManagementSystemDAL.Entites
{
    public class Trainer : GymUser
    {
        // CreatedAt == HiringDate

        public Specialites Specialites { get; set; }

        #region 1:M Between Session
        
        public ICollection<Session> TrainerSessions { get; set; }

        #endregion
    }
}

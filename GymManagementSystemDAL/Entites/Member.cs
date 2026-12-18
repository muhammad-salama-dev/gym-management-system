using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystemDAL.Entites
{
    public class Member : GymUser
    {
        // CreatedAt == JoinDate => Configuration

        public string Photo {  get; set; } = null!;

        #region 1 : 1 RS Between HealthRecord

        // Nav Property
        public HealthRecord HealthRecord { get; set; } // ONE

        #endregion
        
        #region M:M Plane

        public ICollection<MemberShip> MemberShips { get; set; }

        #endregion

        #region M:M Session

        public ICollection<MemberSession> MemberSessions { get; set; }

        #endregion
    }
}

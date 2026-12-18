using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementSystemDAL.Entites.Enums;

namespace GymManagementSystemBLL.ViewModels
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string SpecializationName { get; set; } = null!;
        public string Gender { get; set; } = null!;


        // Details

        public string? DateOfBirth { get; set; }
        public string? Address { get; set; }

    }
}

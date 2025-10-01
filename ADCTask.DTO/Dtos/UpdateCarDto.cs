using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADCTask.DTO.Dtos
{
    public class UpdateCarDto
    {
        public int Id { get; set; }
        public decimal ActiveHours { get; set; }
        public decimal MaintenanceHours { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS
{
    public class DepartmentAllocated
    {
        public int Id { get; set; } = 0;
        public int EmployeeId { get; set; } = 0;
        public int DepartmentId { get; set; } = 0;
        public bool IsActive { get; set;} = true;
    }
    public class LocationAllocated
    {
        public int Id { get; set; } = 0;
        public int EmployeeId { get; set; } = 0;
        public int LocationId { get; set; } = 0;
        public bool IsActive { get; set;} = true;
    }

}

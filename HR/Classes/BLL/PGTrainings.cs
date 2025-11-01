using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace HRMS
{
    public class PGTrainings
    {
        public int EmpId { get; set; }
        public int TrainID { get; set; }
        public int CourseId { get; set; }
        public string TrainingStarts { get; set; }
        public string TrainingEnds { get; set; }
        public string TrainingStatus { get; set; }
        public string TrainingLocation { get; set; }
        public int TrainLocationID{ get; set; }
        public bool isActive { get; set; }
        public string Terminal { get; set; }
        public string TerminalIP { get; set; }
        public int insertedBy { get; set; }
        public string insertedOn { get; set; }
        public string UpdateTerminal { get; set; }
        public string UpdateTerminalIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedOn { get; set; }

        public PGTrainings()
        {
            
        }

    }
   
}

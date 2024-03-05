using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Telerik.WinControls.UI;

namespace Security
{
    public partial class PurchaseApprovalCycleControl : UserControl
    {
        public PurchaseApprovalCycleControl()
        {
            InitializeComponent();
        }
        public bool SetCycleSteps(PurchaseApprovalCycleControl approvalCycleC=null, RadGridView dgv=null, GridViewCellEventArgs e=null, DataTable dt=null)
        {
            try
            {
                approvalCycleC.ClearProgressCycle();
                int approvalStepID = Convert.ToInt16(dgv.Rows[e.RowIndex].Cells["approvalStepID"].Value);
                
                //string PHODTime = Convert.ToDateTime(dgv.Rows[e.RowIndex].Cells["PHODStatusUpdateOn"].Value).ToString("dd/MM/yyyy hh:mm tt");
                //string AuditTime = Convert.ToDateTime(dgv.Rows[e.RowIndex].Cells["AuditStatusUpdateOn"].Value).ToString("dd/MM/yyyy hh:mm tt");
                //string CommitteeTime = Convert.ToDateTime(dgv.Rows[e.RowIndex].Cells["PCommitteeStatusUpdatesOn"].Value).ToString("dd/MM/yyyy hh:mm tt");
                //string CFOTime = Convert.ToDateTime(dgv.Rows[e.RowIndex].Cells["CFOStatusUpdatesOn"].Value).ToString("dd/MM/yyyy hh:mm tt");
                //string EDTime = Convert.ToDateTime(dgv.Rows[e.RowIndex].Cells["EDStatusUpdatesOn"].Value).ToString("dd/MM/yyyy hh:mm tt");
                //Approval Cycle Step
                //

                DataRow row = dt.Rows[0];
                
                switch (approvalStepID)
                {
                   
                    case 15:
                        approvalCycleC.EDStep.IndicatorSize = new Size(60, 60);
                        approvalCycleC.EDStep.IsError = true;
                        approvalCycleC.EDStep.SecondHeader = "Executive Director";
                        approvalCycleC.EDStep.SecondDescription = "Did not Approved";
                        break;
                    case 14:
                        approvalCycleC.EDStep.IndicatorSize = new Size(60, 60);
                        approvalCycleC.EDStep.Completed = true;
                        approvalCycleC.EDStep.EnableRippleAnimation = true;
                        approvalCycleC.EDStep.RippleAnimationColor = Color.White;
                        approvalCycleC.EDStep.SecondHeader = "Executive Director";
                        approvalCycleC.EDStep.SecondDescription = "Approved the item";
                        break;
                    case 13:
                        approvalCycleC.CFOStep.IndicatorSize = new Size(60, 60);
                        approvalCycleC.CFOStep.IsError = true;
                        approvalCycleC.CFOStep.SecondHeader = "Chief Finance Officer";
                        approvalCycleC.CFOStep.SecondDescription = "Did not Approved";
                        break;
                    case 12:
                        approvalCycleC.CFOStep.IndicatorSize = new Size(60, 60);
                        approvalCycleC.CFOStep.Completed = true;
                        approvalCycleC.CFOStep.EnableRippleAnimation = true;
                        approvalCycleC.CFOStep.RippleAnimationColor = Color.White;
                        approvalCycleC.CFOStep.SecondHeader = "Chief Finance Officer";
                        approvalCycleC.CFOStep.SecondDescription = "Approved the item";
                        break;
                    case 11:
                        approvalCycleC.CommitteeStep.IndicatorSize = new Size(60, 60);
                        approvalCycleC.CommitteeStep.IsError = true;
                        approvalCycleC.CommitteeStep.SecondHeader = "Purchase Committee";
                        approvalCycleC.CommitteeStep.SecondDescription = "Did not Approved";
                        break;
                    case 10:
                        approvalCycleC.CommitteeStep.IndicatorSize = new Size(60, 60);
                        approvalCycleC.CommitteeStep.Completed = true;
                        approvalCycleC.CommitteeStep.EnableRippleAnimation = true;
                        approvalCycleC.CommitteeStep.RippleAnimationColor = Color.White;
                        approvalCycleC.CommitteeStep.SecondHeader = "Purchase Committee";
                        approvalCycleC.CommitteeStep.SecondDescription = "Approved the item";
                        break;
                    case 9:
                        approvalCycleC.AuditStep.IndicatorSize = new Size(60, 60);
                        approvalCycleC.AuditStep.IsError = true;

                        approvalCycleC.AuditStep.SecondHeader = row["AuditRemarks"].ToString();//"Audit Department";
                        approvalCycleC.AuditStep.SecondDescription = row["AuditRemarks"].ToString();//"Did not Approved";
                        break;
                    case 8:
                        approvalCycleC.AuditStep.IndicatorSize = new Size(60, 60);
                        approvalCycleC.AuditStep.Completed = true;
                        approvalCycleC.AuditStep.EnableRippleAnimation = true;
                        approvalCycleC.AuditStep.RippleAnimationColor = Color.White;
                        approvalCycleC.AuditStep.SecondHeader = row["AuditRemarks"].ToString();//"Audit Department";
                        approvalCycleC.AuditStep.SecondDescription = row["AuditRemarks"].ToString();//"Approved the item";
                        break;
                    case 7:
                        //approvalCycleC.ReferDeptStep.IndicatorSize = new Size(60, 60);
                        //approvalCycleC.ReferDeptStep.Completed = true;
                        //approvalCycleC.ReferDeptStep.EnableRippleAnimation = true;
                        //approvalCycleC.ReferDeptStep.RippleAnimationColor = Color.White;
                        //approvalCycleC.ReferDeptStep.SecondHeader = "Audit Department";
                        //approvalCycleC.ReferDeptStep.SecondDescription = "Referred to relevant Dept";
                        break;
                    case 6:
                        approvalCycleC.PHODStep.IndicatorSize = new Size(60, 60);
                        approvalCycleC.PHODStep.IsError = true;
                        approvalCycleC.PHODStep.SecondHeader = "Purchase Head";
                        approvalCycleC.PHODStep.SecondDescription = "Did not Approved";
                        break;
                    case 5:
                        approvalCycleC.PHODStep.IndicatorSize = new Size(60, 60);
                        approvalCycleC.PHODStep.Completed = true;
                        approvalCycleC.PHODStep.EnableRippleAnimation = true;
                        approvalCycleC.PHODStep.RippleAnimationColor = Color.White;
                        approvalCycleC.PHODStep.SecondHeader = "Purchase Head";
                        approvalCycleC.PHODStep.SecondDescription = "Approved the item";
                        break;
                   
                    case 2:
                        //approvalCycleC.HODStep.IndicatorSize = new Size(60, 60);
                        //approvalCycleC.HODStep.IsError = true;
                        //approvalCycleC.HODStep.SecondHeader = "Head of Department";
                        //approvalCycleC.HODStep.SecondDescription = "Did not Approved";
                        break;
                    case 1:
                        //approvalCycleC.HODStep.IndicatorSize = new Size(60, 60);
                        //approvalCycleC.HODStep.Completed = true;
                        //approvalCycleC.HODStep.EnableRippleAnimation = true;
                        //approvalCycleC.HODStep.RippleAnimationColor = Color.White;
                        //approvalCycleC.HODStep.SecondHeader = "Head of Department";
                        //approvalCycleC.HODStep.SecondDescription = "Approved the item";
                        break;
                    default:
                        approvalCycleC.ClearProgressCycle();
                        //approvalCycleC.HODStep.IndicatorSize = new Size(60, 60);
                        //approvalCycleC.HODStep.SecondHeader = "Awaiting HOD ";
                        //approvalCycleC.HODStep.SecondDescription = "Approval";
                        break;
                }
                if (approvalStepID == 0)
                {
                    return true;
                }
                else return false;

            }
            catch (Exception)
            {
               return true;
            }
        }
        public void ClearProgressCycle()
        {
            radStepProgressBar1.ResetStepSpacing();
            radStepProgressBar1.HideConnections = true;

            CommitteeStep.SecondDescription = "";
            AuditStep.SecondHeader = "";
            AuditStep.SecondDescription = "";
            EDStep.SecondDescription = "";
            
            AuditStep.ResetIndicatorSize();
            CommitteeStep.ResetIndicatorSize();
            CFOStep.ResetIndicatorSize();
            EDStep.ResetIndicatorSize();
            
            AuditStep.Progress = 0;
            CommitteeStep.Progress = 0;
            CFOStep.Progress = 0;
            EDStep.Progress = 0;
            
            AuditStep.Completed = false;
            CommitteeStep.Completed = false;
            CFOStep.Completed = false;
            EDStep.Completed = false;
            
            AuditStep.IsError = false;
            CommitteeStep.IsError = false;
            CFOStep.IsError = false;
            EDStep.IsError = false;
        }
    }
}

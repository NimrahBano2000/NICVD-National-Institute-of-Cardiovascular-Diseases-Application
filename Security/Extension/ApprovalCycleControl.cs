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
    public partial class ApprovalCycleControl : UserControl
    {
        public ApprovalCycleControl()
        {
            InitializeComponent();
        }

        public bool SetCycleSteps(ApprovalCycleControl approvalCycleC, RadGridView dgv, GridViewCellEventArgs e)
        {
            try
            {
                int approvalStepID = 0;
                ItemRequisitionDetailedDB itemDB = new ItemRequisitionDetailedDB();
                if (dgv.Rows[e.RowIndex].Cells["documentno"].Value.ToString().StartsWith("Req"))
                {
                    approvalStepID = itemDB.GetApprovalStepForReqFromPR(dgv.Rows[e.RowIndex].Cells["documentno"].Value.ToString(),dgv.Rows[e.RowIndex].Cells["ItemCode"].Value.ToString());
                }
                else
                {
                    approvalStepID = 0;
                }

                
                
                //if (dgv.Rows[e.RowIndex].Cells["approvalStepID"].Value.Equals(DBNull.Value) || dgv.Rows[e.RowIndex].Cells["approvalStepID"].Value.ToString() == "0")
                if (approvalStepID == 0)
                {
                    approvalStepID = Convert.ToInt16(dgv.Rows[e.RowIndex].Cells["approvalStepID"].Value);
                }
                
                //string PHODTime = Convert.ToDateTime(dgv.Rows[e.RowIndex].Cells["PHODStatusUpdateOn"].Value).ToString("dd/MM/yyyy hh:mm tt");
                //string AuditTime = Convert.ToDateTime(dgv.Rows[e.RowIndex].Cells["AuditStatusUpdateOn"].Value).ToString("dd/MM/yyyy hh:mm tt");
                //string CommitteeTime = Convert.ToDateTime(dgv.Rows[e.RowIndex].Cells["PCommitteeStatusUpdatesOn"].Value).ToString("dd/MM/yyyy hh:mm tt");
                //string CFOTime = Convert.ToDateTime(dgv.Rows[e.RowIndex].Cells["CFOStatusUpdatesOn"].Value).ToString("dd/MM/yyyy hh:mm tt");
                //string EDTime = Convert.ToDateTime(dgv.Rows[e.RowIndex].Cells["EDStatusUpdatesOn"].Value).ToString("dd/MM/yyyy hh:mm tt");
                ////Approval Cycle Step
                //
                switch (approvalStepID)
                {
                    case 16:
                        approvalCycleC.ITNStep.IndicatorSize = new Size(60, 60);
                        approvalCycleC.ITNStep.Completed = true;
                        approvalCycleC.ITNStep.EnableRippleAnimation = true;
                        approvalCycleC.ITNStep.RippleAnimationColor = Color.White;
                        approvalCycleC.ITNStep.SecondDescription = "Item was issued against Requisition";
                        break;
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
                        approvalCycleC.AuditStep.SecondHeader = "Audit Department";
                        approvalCycleC.AuditStep.SecondDescription = "Did not Approved";
                        break;
                    case 8:
                        approvalCycleC.AuditStep.IndicatorSize = new Size(60, 60);
                        approvalCycleC.AuditStep.Completed = true;
                        approvalCycleC.AuditStep.EnableRippleAnimation = true;
                        approvalCycleC.AuditStep.RippleAnimationColor = Color.White;
                        approvalCycleC.AuditStep.SecondHeader = "Audit Department";
                        approvalCycleC.AuditStep.SecondDescription = "Approved the item";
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
                    case 4:
                        approvalCycleC.ReferStep.IndicatorSize = new Size(60, 60);
                        approvalCycleC.ReferStep.Completed = true;
                        approvalCycleC.ReferStep.EnableRippleAnimation = true;
                        approvalCycleC.ReferStep.RippleAnimationColor = Color.White;
                        approvalCycleC.ReferStep.SecondHeader = "No Stock";
                        approvalCycleC.ReferStep.SecondDescription = "Referred to Purchase";
                        break;
                    case 3:
                        approvalCycleC.ReferStep.IndicatorSize = new Size(60, 60);
                        approvalCycleC.ReferStep.Completed = true;
                        approvalCycleC.ReferStep.EnableRippleAnimation = true;
                        approvalCycleC.ReferStep.RippleAnimationColor = Color.White;
                        approvalCycleC.ReferStep.SecondHeader = "Stock Avaialble";
                        approvalCycleC.ReferStep.SecondDescription = "Referred for Issuance";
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

           // HODStep.ResetConnectionLength();
            ReferStep.ResetConnectionLength();
            PHODStep.ResetConnectionLength();
            AuditStep.ResetConnectionLength();
            //ReferDeptStep.ResetConnectionLength();
            CommitteeStep.ResetConnectionLength();
            CFOStep.ResetConnectionLength();
            EDStep.ResetConnectionLength();
            ITNStep.ResetConnectionLength();
            //HODStep.ResetConnectionLength();

            PHODStep.SecondDescription = "";
            AuditStep.SecondDescription = "";
            //ReferDeptStep.SecondDescription = "";
            CommitteeStep.SecondDescription = "";
            CFOStep.SecondDescription = "";
            EDStep.SecondDescription = "";
            //HODStep.SecondDescription = "";
            ReferStep.SecondDescription = "";
            ITNStep.SecondDescription = "";

            PHODStep.SecondHeader = "";
            AuditStep.SecondHeader = "";
            //ReferDeptStep.SecondHeader = "";
            CommitteeStep.SecondHeader = "";
            CFOStep.SecondHeader = "";
            EDStep.SecondHeader = "";
            //HODStep.SecondHeader = "";
            ReferStep.SecondHeader = "";
            ITNStep.SecondHeader = "";

            //HODStep.ResetIndicatorSize();
            PHODStep.ResetIndicatorSize();
            AuditStep.ResetIndicatorSize();
            //ReferDeptStep.ResetIndicatorSize();
            CommitteeStep.ResetIndicatorSize();
            CFOStep.ResetIndicatorSize();
            EDStep.ResetIndicatorSize();
            //HODStep.ResetIndicatorSize();
            ReferStep.ResetIndicatorSize();
            ITNStep.ResetIndicatorSize();


            ////PHODStep.Progress = 0;
            ////AuditStep.Progress = 0;
            ////ReferDeptStep.Progress = 0;
            ////CommitteeStep.Progress = 0;
            ////CFOStep.Progress = 0;
            ////EDStep.Progress = 0;
            ////HODStep.Progress = 0;
            ////ReferStep.Progress = 0;
            ////ITNStep.Progress = 0;

            PHODStep.Completed = false;
            AuditStep.Completed = false;
            //ReferDeptStep.Completed = false;
            CommitteeStep.Completed = false;
            CFOStep.Completed = false;
            EDStep.Completed = false;
            //HODStep.Completed = false;
            ReferStep.Completed = false;
            ITNStep.Completed = false;

            PHODStep.IsError = false;
            AuditStep.IsError = false;
            //ReferDeptStep.IsError = false;
            CommitteeStep.IsError = false;
            CFOStep.IsError = false;
            EDStep.IsError = false;
            //HODStep.IsError = false;
            ReferStep.IsError = false;
            ITNStep.IsError = false;

        }
    }
}

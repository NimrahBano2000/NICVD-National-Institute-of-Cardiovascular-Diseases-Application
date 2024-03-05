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
    public partial class TestTracking : UserControl
    {
        public TestTracking()
        {
            InitializeComponent();
        }

        public bool SetCycleSteps(TestTracking approvalCycleC, RadGridView dgv, GridViewCellEventArgs e)
        {
            try
            {
              
                        if (dgv.Rows[e.RowIndex].Cells["IsBarcodeGenerated"].Value.Equals(1))
                        {
                            approvalCycleC.BGStep.IndicatorSize = new Size(60, 60);
                            approvalCycleC.BGStep.Completed = true;
                            approvalCycleC.BGStep.EnableRippleAnimation = true;
                            approvalCycleC.BGStep.RippleAnimationColor = Color.White;
                            approvalCycleC.BGStep.SecondDescription = "Barcode Generated Against Invoice on: " + Environment.NewLine + dgv.Rows[e.RowIndex].Cells["BarcodeGeneratedOn"].Value.ToString();
                           
                        }
                        else 
                        {
                            approvalCycleC.BGStep.IndicatorSize = new Size(60, 50);
                            approvalCycleC.BGStep.Completed = false;
                            approvalCycleC.BGStep.SecondDescription = "Barcode not generated";
                        }

                        if (dgv.Rows[e.RowIndex].Cells["IsSampleReceived"].Value.Equals(1))
                        {
                            string Text= "Sample Received in Lab On: " + Environment.NewLine + dgv.Rows[e.RowIndex].Cells["SampleReceivedOn"].Value.ToString();
                            approvalCycleC.SRStep.IndicatorSize = new Size(60, 60);
                            approvalCycleC.SRStep.Completed = true;
                            approvalCycleC.SRStep.EnableRippleAnimation = true;
                            approvalCycleC.SRStep.RippleAnimationColor = Color.White;
                            approvalCycleC.SRStep.SecondDescription = Text;

                        }
                        else
                        {
                            approvalCycleC.SRStep.IndicatorSize = new Size(60, 50);
                            approvalCycleC.SRStep.Completed = false;
                            approvalCycleC.SRStep.SecondDescription = "Sample didn't received in Lab";
                        }

                if (dgv.Rows[e.RowIndex].Cells["IsSampleReceived"].Value.Equals(1) && dgv.Rows[e.RowIndex].Cells["IsResultEntered"].Value.Equals(1))
                {
                    approvalCycleC.REStep.IndicatorSize = new Size(60, 60);
                    approvalCycleC.REStep.Completed = true;
                    approvalCycleC.REStep.EnableRippleAnimation = true;
                    approvalCycleC.REStep.RippleAnimationColor = Color.White;
                    approvalCycleC.REStep.SecondDescription = "Result Enter in Lab" + Environment.NewLine + dgv.Rows[e.RowIndex].Cells["ResultEnteredOn"].Value.ToString();

                }
                else
                {
                    approvalCycleC.REStep.IndicatorSize = new Size(60, 50);
                    approvalCycleC.REStep.Completed = false;
                   
                    approvalCycleC.REStep.SecondDescription = "Result Pending in Lab";
                }


                if (dgv.Rows[e.RowIndex].Cells["IsSampleReceived"].Value.Equals(1) && dgv.Rows[e.RowIndex].Cells["IsResultEntered"].Value.Equals(1) && (dgv.Rows[e.RowIndex].Cells["ResultEnteredOn"].Value.Equals(System.DBNull.Value)))
                {
                    approvalCycleC.SAStep.IndicatorSize = new Size(60, 60);
                    approvalCycleC.SAStep.Completed = true;
                    approvalCycleC.SAStep.EnableRippleAnimation = true;
                    approvalCycleC.SAStep.RippleAnimationColor = Color.White;
                    approvalCycleC.SAStep.SecondDescription = "Technologist screen after redo or enter result";

                }

                if (dgv.Rows[e.RowIndex].Cells["IsSampleReceived"].Value.Equals(1) && dgv.Rows[e.RowIndex].Cells["IsResultEntered"].Value.Equals(1) && (!dgv.Rows[e.RowIndex].Cells["ResultEnteredOn"].Value.Equals(System.DBNull.Value)))
                {
                    approvalCycleC.SAStep.IndicatorSize = new Size(60, 60);
                    approvalCycleC.SAStep.Completed = true;
                    approvalCycleC.SAStep.EnableRippleAnimation = true;
                    approvalCycleC.SAStep.RippleAnimationColor = Color.White;
                    approvalCycleC.SAStep.SecondDescription = "Waiting for Consultant Apporval";

                }

                if (dgv.Rows[e.RowIndex].Cells["IsSampleReceived"].Value.Equals(0) && dgv.Rows[e.RowIndex].Cells["IsResultEntered"].Value.Equals(0))
                {
                    approvalCycleC.SAStep.IndicatorSize = new Size(60, 60);
                    approvalCycleC.SAStep.Completed = false;
                    approvalCycleC.SAStep.SecondDescription = "Technologist send for apporval";
                }


                if (dgv.Rows[e.RowIndex].Cells["IsConsultantApproved"].Value.Equals(1))
                {
                    approvalCycleC.ACStep.IndicatorSize = new Size(60, 60);
                    approvalCycleC.ACStep.Completed = true;
                    approvalCycleC.ACStep.EnableRippleAnimation = true;
                    approvalCycleC.ACStep.RippleAnimationColor = Color.White;
                    approvalCycleC.ACStep.SecondDescription = "Result Apprved by Consultant";

                }
                else
                {
                    approvalCycleC.ACStep.IndicatorSize = new Size(60, 50);
                    approvalCycleC.ACStep.Completed = false;
                    approvalCycleC.ACStep.SecondDescription = "Result did n't apporved by Consultant";
                }

                //////if (dgv.Rows[e.RowIndex].Cells["IsAvailabletoPrint"].Value.Equals(1))
                //////{
                //////    approvalCycleC.APStep.IndicatorSize = new Size(60, 60);
                //////    approvalCycleC.APStep.Completed = true;
                //////    approvalCycleC.APStep.EnableRippleAnimation = true;
                //////    approvalCycleC.APStep.RippleAnimationColor = Color.White;
                //////    approvalCycleC.APStep.SecondDescription = "Availble to Print";

                //////}
                //////else
                //////{
                //////    approvalCycleC.APStep.IndicatorSize = new Size(60, 50);
                //////    approvalCycleC.APStep.Completed = false;
                //////    approvalCycleC.APStep.SecondDescription = "not Availble to Print";
                //////}
              
                return false;
            }
            catch (Exception)
            {
                return true;
            }
        }

        public void ClearProgressCycle()
        {

           // HODStep.ResetConnectionLength();
          
            BGStep.ResetConnectionLength();
            SRStep.ResetConnectionLength();
            //ReferDeptStep.ResetConnectionLength();
            REStep.ResetConnectionLength();
            ACStep.ResetConnectionLength();
            SAStep.ResetConnectionLength();
            //APStep.ResetConnectionLength();

            //HODStep.ResetConnectionLength();

            BGStep.SecondDescription = "";
            SRStep.SecondDescription = "";
            //ReferDeptStep.SecondDescription = "";
            REStep.SecondDescription = "";
            ACStep.SecondDescription = "";
            SAStep.SecondDescription = "";
            //APStep.SecondDescription = "";
            //HODStep.SecondDescription = "";



            BGStep.SecondHeader = "";
            SRStep.SecondHeader = "";
            //ReferDeptStep.SecondHeader = "";
            REStep.SecondHeader = "";
            ACStep.SecondHeader = "";
            SAStep.SecondHeader = "";
            //APStep.SecondHeader = "";
            //HODStep.SecondHeader = "";



            //HODStep.ResetIndicatorSize();
            BGStep.ResetIndicatorSize();
            SRStep.ResetIndicatorSize();
            //ReferDeptStep.ResetIndicatorSize();
            REStep.ResetIndicatorSize();
            ACStep.ResetIndicatorSize();
            SAStep.ResetIndicatorSize();
            //APStep.ResetIndicatorSize();
            //HODStep.ResetIndicatorSize();




            ////PHODStep.Progress = 0;
            ////AuditStep.Progress = 0;
            ////ReferDeptStep.Progress = 0;
            ////CommitteeStep.Progress = 0;
            ////CFOStep.Progress = 0;
            ////EDStep.Progress = 0;
            ////HODStep.Progress = 0;
            ////ReferStep.Progress = 0;
            ////ITNStep.Progress = 0;

            BGStep.Completed = false;
            SRStep.Completed = false;
            //ReferDeptStep.Completed = false;
            REStep.Completed = false;
            ACStep.Completed = false;
            SAStep.Completed = false;
            // APStep.Completed = false;
            //HODStep.Completed = false;



            BGStep.IsError = false;
            SRStep.IsError = false;
            //ReferDeptStep.IsError = false;
            REStep.IsError = false;
            ACStep.IsError = false;
            SAStep.IsError = false;
            // APStep.IsError = false;
            //HODStep.IsError = false;



        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Telerik.WinControls.UI;

namespace HRMS
{
    public partial class frmEmployeeInOut : MetroFramework.Forms.MetroForm
    {
        public frmEmployeeInOut()
        {
            InitializeComponent();
        }


        public frmEmployeeInOut(int MenuID)
        {
            InitializeComponent();
        }
        
        public static bool IsLoaded = false;
        DataTable dtDepartment = new DataTable();
        DataTable dtDesignation = new DataTable();
        DataTable dtLocation = new DataTable();
        DataTable dtEmployeeAttendance = new DataTable();
        DataSet dsEmployeeAttendance = new DataSet();
        DataTable dtManager = new DataTable();
        DataTable dtLeave = new DataTable();
        DataRow  dr;
        string oEmployeeCode;
        object oFromDate;
        object oToDate;
        object oDesignation;
        object oDesignationID;
        object oDerpartmentID;
        object oInLocationID;
        object oLeaveType;
        object oOutLocationID;
        object oManagerID;
        public frmReportViewer objReportViewer = new frmReportViewer();
        
        Attendance objAttendance = new Attendance();
       
        private void FrmAttandenceReport_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            dtFrom.Value = DateTime.Today;
            dtTo.Value = DateTime.Today;
            GetAllDepartment();
             
            
        }


        private void GetAllDepartment() 
        {
            //SqlConnection conn = new SqlConnection();
            ////conn.ConnectionString = ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString();
            //conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
            SqlConnection conn = Connection.FACEIDConnectionString;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand();
            cmd2.Connection = conn;

            //cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
            cmd2.CommandText = "Select DepartmentID, description from tblDepartment Order by description ASC";
            SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            //dtUserLogin = new DataTable();
            sda2.Fill(dtDepartment);
            conn.Close();
            dr = dtDepartment.NewRow();
            dr["description"] = "SELECT";
            dr["DepartmentID"] = -1;
            dtDepartment.Rows.InsertAt(dr, 0);
            cmbDeparment.DataSource = dtDepartment;
            cmbDeparment.DisplayMember = "description";
            cmbDeparment.ValueMember = "DepartmentID";
           
        }

       

       


        
        private void FrmAttandenceReport_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

       


     

        private void radButton1_Click(object sender, EventArgs e)
        {
           


            IFormatProvider format = new System.Globalization.CultureInfo("en-US", true);


            
                oInLocationID = System.DBNull.Value.ToString();
           
                    oOutLocationID = System.DBNull.Value.ToString();
               
            if (cmbDeparment.SelectedValue.ToString().Equals("-1"))
                oDerpartmentID = System.DBNull.Value;

            else
                oDerpartmentID = cmbDeparment.SelectedValue.ToString();


           
                oLeaveType = System.DBNull.Value;

            
                oManagerID = System.DBNull.Value;


            if (cmbDesignation.SelectedValue == null)
                oDesignationID = System.DBNull.Value;
            else
                oDesignationID = cmbDesignation.SelectedValue.ToString();

            //if (cmbDesignation.SelectedValue.ToString().Equals("SELECT"))
            //    oDesignation = System.DBNull.Value;
            //else
            //    oDesignation = cmbDesignation.SelectedValue.ToString();


            if (txtEmployeeCode.Text.Trim() == string.Empty)
                oEmployeeCode = System.DBNull.Value.ToString();
            else
                oEmployeeCode = txtEmployeeCode.Text.Trim();

           
            oFromDate = Convert.ToDateTime(dtFrom.Value.ToString("yyyy-MM-dd") + " 00:00:00");

       
            oToDate = Convert.ToDateTime(dtTo.Value.ToString("yyyy-MM-dd") + " 23:59:59");
           
            Cursor.Current = Cursors.WaitCursor;

            // Execute your time-intensive hashing code here...


                dtEmployeeAttendance = objAttendance.GetEmployeeInOutReport(oFromDate, oToDate, oEmployeeCode, null, oDesignationID, oDerpartmentID, oInLocationID, oOutLocationID);
               
                if (dtEmployeeAttendance.Rows.Count > 0)
                {

                    ConditionalFormattingObject obj1 = new ConditionalFormattingObject("MyCondition1", ConditionTypes.Equal, "01", "", false);
                    ConditionalFormattingObject obj2 = new ConditionalFormattingObject("MyCondition2", ConditionTypes.Equal, "02", "", false);
                    obj1.CellBackColor = Color.SkyBlue;
                    obj1.CellForeColor = Color.White;

                    obj2.CellBackColor = Color.SeaShell;
                    obj2.CellForeColor = Color.Black;
                    //obj.TextAlignment = ContentAlignment.MiddleRight;
                    dgvParameter.Columns["StatusInOut"].ConditionalFormattingObjectList.Add(obj1);
                    dgvParameter.Columns["StatusInOut"].ConditionalFormattingObjectList.Add(obj2);
                    dgvParameter.DataSource = dtEmployeeAttendance;
                    
                   

                }
                else
                {
                    System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                }
                       // Set cursor as default arrow
            Cursor.Current = Cursors.Default;
        }

      

        private void cmbDeparment_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbDeparment.SelectedIndex != 0 && cmbDeparment.SelectedValue.ToString()!= "")
            {
               FillCombo(cmbDesignation,11, Convert.ToInt32(cmbDeparment.SelectedValue));
                cmbDesignation.SelectedIndex = 0;
            }
        }

        private void FillCombo(RadDropDownList cb, int type, int thirdParameter)
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            try
            {
                SqlCommand cmd = new SqlCommand("usp_Master_RegisterationFillCombo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@thirdParam", thirdParameter);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dr = dt.NewRow();
                dr["Value"] = -1;
                dr["Key"] = "SELECT";
                dt.Rows.InsertAt(dr, 0);
                cb.DataSource = dt;
                cb.ValueMember = "Value";
                cb.DisplayMember = "Key";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbDesignation_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            oDesignationID = cmbDesignation.SelectedValue;
        }
    }
   
}

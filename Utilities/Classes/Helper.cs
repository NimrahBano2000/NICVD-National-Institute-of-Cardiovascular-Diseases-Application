using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Configuration;
using System.Windows.Forms;
using System.IO;
using Microsoft.Win32;
// For RegistryKey
using CrystalDecisions.CrystalReports.Engine;
using System.Data.SqlClient;
using System.Collections;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using Telerik.WinControls;
using Telerik.WinControls.UI;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Utilities
{
    
    public static class Helper
    {
        static Helper()
        {
            MasterConfigTable = ConfigurationTable();
        }
        #region Properties

        public static string CompanyName = "NATIONAL INSTITUTE OF CARDIO VASCULAR DISEASES";
        public static string CompanyAddress = "Rafiqi (H.J) Shaheed Road، Karachi Cantonment, Karachi City, Sindh 75510, Pakistan";
        public static string CompanyPhoneLines = "Phone:(021) 99201271.";
        //public static Dictionary<int , string> Stores = new Dictionary<int, string>();
        //public static int GeneralStoreID = 20;
        //public static int AngioStoreID = 22;
        //public static int MedicineStoreID = 21;
        //public static int SurgicalStoreID = 23;
        public static DataTable MasterConfigTable = new DataTable();
        public static string CompanyURLs = "URL:http://www.nicvd.org   E-Mail:mail@nicvd.com";
        public static string CompanyNameLine1 = "NATIONAL INSTITUTE OF CARDIO VASCULAR DISEASES";
        public static string CompanyNameLine2 = "Post Graduate Training Institute";
        public static string hostName = Dns.GetHostName(); // Retrive the Name of HOST
        public static string userDesignation = ""; // Retrive the Name of HOST
        public static int ProcedureID;
        public static int HeartDominanceID;
        public static int LesionType;
        public static string CurrentFinancialYear = String.Empty;
  

        public delegate void DemandItem(string values);
        public static string Terminal = System.Windows.Forms.SystemInformation.ComputerName;
        public static string TerminalIP = GetLocalIPAddress();//Dns.GetHostEntry(hostName).AddressList[1].ToString();
        public static DataTable dtUserLoginInfo = new DataTable();
        public static DataTable dtItemCategory = new DataTable();
        public delegate void FormSwitcher();
        public static System.DateTime DEFAULT_DATE = DateTime.Parse("1/1/1900");
        

        #endregion
        
        
        #region Finance Related Helpers
        
        public class Bill
        {
            public int BillID { get; set; }
            public decimal BillAmount { get; set; } = 0;
            public string BillNumber { get; set; }
            public int WHTax { get; set; } = 0;
            public decimal WHTPercent { get; set; } = 0;
            public int SalesTax { get; set; } = 0;
            public decimal SalesTaxPercent { get; set; } = 0;
            public int SindhTax { get; set; } = 0;
            public decimal SindhTaxPercent { get; set; } = 0;
            
            

            public Bill(int billID, string billNumber, int wht, int sindh, int sales, decimal whtPercent ,decimal sindhPercent ,decimal salesPercent, decimal billAmount )
            {
                BillID = billID;
                BillAmount = billAmount;
                BillNumber = billNumber;
                WHTax = wht;
                WHTPercent = whtPercent;
                SalesTax = sales;
                SalesTaxPercent = salesPercent;
                SindhTax = sindh;
                SindhTaxPercent = sindhPercent;
            }
            public override string ToString()
            {
                return $"BillID: {BillID} and Bill Number: {BillNumber} ";
            }
        }

        public static string WHTNarration(this List<Bill> bills)
        {
            var billInfo = bills.Select(b => $"Bill {b.BillNumber} having Withholding Tax ({b.WHTPercent}%) of {b.WHTax.ToString("c",CultureInfo.CreateSpecificCulture("ur-PK"))}");
            int totalWHTax = bills.Sum(b => b.WHTax);
            string billDetails = string.Join(", ", billInfo);
            return $"Total WHT Tax for the selected bills is {totalWHTax.ToString("c",CultureInfo.CreateSpecificCulture("ur-PK"))}. {billDetails}";
            

        }

        public static string SalesTaxNarration(this List<Bill> bills)
        {
            var billInfo = bills.Select(b => $"Bill {b.BillNumber} having Sales Tax ({b.SalesTaxPercent}%) of {b.SalesTax.ToString("c",CultureInfo.CreateSpecificCulture("ur-PK"))}");
            int totalSalesTax = bills.Sum(b => b.SalesTax);
            string billDetails = string.Join(", ", billInfo);
            return $"Total Sales Tax for the selected bills is {totalSalesTax.ToString("c",CultureInfo.CreateSpecificCulture("ur-PK"))}. Details: {billDetails}";
        }

        public static string SindhTaxNarration(this List<Bill> bills)
        {
            var billInfo = bills.Select(b => $"Bill {b.BillNumber} having SST ({b.SindhTaxPercent}%) of {b.SindhTax.ToString("c", CultureInfo.CreateSpecificCulture("ur-PK"))}");
            int totalSindhTax = bills.Sum(b => b.SindhTax);
            string billDetails = string.Join(", ", billInfo);
            return $"Total Sindh Tax for the selected bills is {totalSindhTax.ToString("c",CultureInfo.CreateSpecificCulture("ur-PK"))}. Details: {billDetails}";
        }


        public static void ActiveFinancialYear()
        {
            try
            {
                if (CurrentFinancialYear == String.Empty)
                {
                    if (Connection.HMSConnection.State == ConnectionState.Open)
                        Connection.HMSConnection.Close();
                    SqlConnection dbConn = Connection.HMSConnection;
                    SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetActiveFinancialYear", dbConn);
                    dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                    DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");
                    dbAdapter.Fill(dtMasterItemCategory);
                    DataRow dr = dtMasterItemCategory.Rows[0];
                    CurrentFinancialYear = dr["financialyearid"].ToString();
                }

           

            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                //  return "";
            }
        }

       


        #endregion

        
        #region Configuration Utilities

        public static DataTable ConfigurationTable()
        {
            try
            {
                if (MasterConfigTable.Rows.Count == 0)
                {
                    if (Connection.HMSConnection.State == ConnectionState.Open)
                        Connection.HMSConnection.Close();
                    SqlConnection dbConn = Connection.HMSConnection;
                    SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetMasterConfigurationUtilities", dbConn);
                    dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                    MasterConfigTable = new DataTable("MasterItemCategory");
                    dbAdapter.Fill(MasterConfigTable);

                    // return MasterConfigTable;
                }

                return MasterConfigTable;
                
            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return new DataTable();
            }
        }

        public static string ExtractValueFromConfigurationTable(string key)
        {
            try
            {
                //Getting the conversion rate from configuration table
                var value = MasterConfigTable
                    .AsEnumerable()
                    .Where(x=>x.Field<string>("Keyfield") == key)
                    .Select(x => x.Field<string>("Value"))
                    .FirstOrDefault();

                return value;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        #endregion

        #region Other Helper Methods


        public static string ReturnQueryFromStoreProcedure(string StoreProcedure, SqlDataAdapter adp)
        {
            // Manually construct the SQL query
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append("EXEC " + StoreProcedure + " ");

            foreach (SqlParameter parameter in adp.SelectCommand.Parameters)
            {
                if (parameter.Value != null && parameter.Value != DBNull.Value)
                {
                    sqlQuery.AppendFormat("{0} = '{1}', ", parameter.ParameterName, parameter.Value);
                }
                else
                {
                    sqlQuery.AppendFormat("{0} = NULL, ", parameter.ParameterName);
                }
            }

            // Remove the trailing comma and space
            if (sqlQuery.Length > 2)
            {
                sqlQuery.Length -= 2;
            }

            // Print or use the SQL query as needed
            return sqlQuery.ToString();
        }
        public static void UpdateDataTableRows(DataTable dtToUpdate, DataTable dtToCompare, string[] columnsToCompare)
        {
            foreach (DataRow row1 in dtToUpdate.Rows)
            {
                foreach (DataRow row2 in dtToCompare.Rows)
                {
                    bool rowsMatch = true;

                    foreach (string columnName in columnsToCompare)
                    {
                        if (!row1[columnName].Equals(row2[columnName]))
                        {
                            rowsMatch = false;
                            break;
                        }
                    }

                    if (rowsMatch)
                    {
                        // Update values in dtToUpdate with values from dtToCompare
                        for (int i = 0; i < dtToUpdate.Columns.Count; i++)
                        {
                            row1[i] = row2[i];
                        }

                        // If you want to update only specific columns, modify the loop accordingly
                    }
                }
            }
        }

        public static string GetDisableDeleteMessage(string strParentClass, string strChildClass, Helper.Status enStatus, Helper.ErrorTypes enErrorType)
        {
            return GetDisableDeleteMessage(strParentClass, strChildClass, enStatus, enErrorType, "", "");
        }
        public static System.DateTime GetDefaultDateTime()
        {
            return DEFAULT_DATE;
            //Return Date.Parse("01/01/1980")
        }
        public static K FindFirstKeyByValue<K, V>(this Dictionary<K, V> dict, V val)
        {
            return dict.FirstOrDefault(entry =>
                EqualityComparer<V>.Default.Equals(entry.Value, val)).Key;
        }

        public static string GetDisableDeleteMessage(string strParentClass, string strChildClass, Helper.Status enStatus, Helper.ErrorTypes enErrorType, string strDesignation)
        {
            return GetDisableDeleteMessage(strParentClass, strChildClass, enStatus, enErrorType, strDesignation, "");
        }


        public static IDictionary<string, string> CategoryCode = new Dictionary<string, string>() {
            { "01", "GI"},
            { "02", "MED"},
            { "03", "LAB"},
            { "04", "FSD"}
        };

        public static DateTime ServerTime()
        {
            	
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection connection = Connection.HMSConnection;
            
            // Open the connection
            connection.Open();

            // Create a SqlCommand object with the query to retrieve the current date and time from the SQL Server
            using (SqlCommand command = new SqlCommand("SELECT GETDATE()", connection))
            {
                // Execute the query and retrieve the result
                DateTime serverTime = (DateTime)command.ExecuteScalar();
                connection.Close();
                // Use the server time in your code
                return serverTime;
                
            }
            
        }

        // Helper method to convert cell value to int.
        public static int ConvertToInt(object value)
        {
            return (value == null || value.ToString() == String.Empty) ? 0 : Convert.ToInt32(value);
        }

        public static decimal ConvertToDecimal(object value)
        {
            return (value == null || value.ToString() == String.Empty) ? 0 : Convert.ToDecimal(value);
        }

        public delegate void AddItems(List<Item> _items);
        public static string GetDisableDeleteMessage(string strParentClass, string strChildClass, Helper.Status enStatus, Helper.ErrorTypes enErrorType, string strDesignation, string strEmployeeName)
        {

            // Declare the variable locally
            string strMessage = null;
            string strStatus = null;

            // Get the strStatus
            if (enStatus == Status.DISABLED)
            {
                strStatus = "disable";
            }
            else if (enStatus == Status.DELETED)
            {
                strStatus = "delete";
            }

            // if Error occurs due to the existing of child
            if (enErrorType == ErrorTypes.CHILD_EXISTS)
            {
                // Creating the Message for Disable Record
                strMessage = strParentClass + " cannot be " + strStatus + "d. To " + strStatus + ", first " + strStatus + " the " + strChildClass + " under this " + strParentClass + ".";

                // if error occurs due to Employee Existis
            }
            else if (enErrorType == ErrorTypes.EMPLOYEE_EXISTS)
            {
                // Creating the Message for Disable Record
                strMessage = strParentClass + " cannot be " + strStatus + "d. This " + strParentClass + " is linked to the " + strDesignation + ", '" + strEmployeeName + "'. To " + strStatus + ", you must remove this link.";

            }
            else if (enErrorType == ErrorTypes.MAPPING_EXISTS)
            {
                // Creating the Message for Disable Record

                strMessage = " " + strChildClass + " Mapping.";

                // strMessage = strParentClass & " cannot be " & strStatus & "d. To " & strStatus & _
                // ", first " & strStatus & " the " & strChildClass & " Mapping."

            }

            // Return the Message
            return strMessage;

        }

        public static void GridSetEmptyCellsZero(RadGridView dgv, string columnname)
        {
            foreach (GridViewDataRowInfo row in dgv.Rows)
            {
                
                foreach (GridViewCellInfo cell in row.Cells)
                {
                    if (cell.ColumnInfo.Name.ToUpper() == columnname.ToUpper())
                    {
                        string value = Convert.ToString(cell.Value);
                        if (value == string.Empty)
                        {
                            cell.Value = 0;
                        }
                        
                    }
                }
            }


        }
        public static byte[] SaveImage(RadPictureBox pb)
        {
            MemoryStream ms = new MemoryStream();
            pb.Image.Save(ms, pb.Image.RawFormat);
            return ms.GetBuffer();
        }

        public static Image DisplayImage(byte[] photo)
        {
            MemoryStream ms = new MemoryStream(photo);
            return Image.FromStream(ms);
        }
        public static DialogResult DialogMessage(string caption, string message)
        {
            DialogResult ds;
            ds = RadMessageBox.Show(message, caption, MessageBoxButtons.YesNo, RadMessageIcon.Question, MessageBoxDefaultButton.Button1);
            return ds;
        }

        public static void ErrorMessage(Exception ex)
        {
            MessageBoxButtons buttons = MessageBoxButtons.OK;
            RadMessageIcon icon = RadMessageIcon.Error;
            RadMessageBox.SetThemeName("visualStudio2022LightTheme1");
            RadMessageBox.Show(ex.Message, "Error Occured", buttons, icon, MessageBoxDefaultButton.Button1);
        }

        public static void UpdateMessage(string title)
        {
            MessageBoxButtons buttons = MessageBoxButtons.OK;
            RadMessageIcon icon = RadMessageIcon.Info;
            RadMessageBox.SetThemeName("visualStudio2022LightTheme1");
            RadMessageBox.Show("Records were Updated Successfully", $"{title} Updated Successfully", buttons, icon, MessageBoxDefaultButton.Button1);
        }

        public static void CustomMessage(string message = null, string caption = null, RadMessageIcon icon = RadMessageIcon.None, MessageBoxButtons button = MessageBoxButtons.OK)
        {
            RadMessageBox.SetThemeName("visualStudio2022LightTheme1");
            RadMessageBox.Show(message, caption, button, icon, MessageBoxDefaultButton.Button1);
        }

        public static void SaveMessage(string title)
        {
            MessageBoxButtons buttons = MessageBoxButtons.OK;
            RadMessageIcon icon = RadMessageIcon.Info;
            RadMessageBox.SetThemeName("visualStudio2022LightTheme1");
            RadMessageBox.Show($"Record has been successfully saved!", $"{title} Saved Successfully", buttons, icon, MessageBoxDefaultButton.Button1);
        }
        public static string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            throw new Exception("No network adapters with an IPv4 address in the system!");
        }

        public enum Status : int
        {
            ENABLED = 1,
            DISABLED = 2,
            DELETED = 3
        }

        public enum ErrorTypes : int
        {
            CHILD_EXISTS = 1,
            EMPLOYEE_EXISTS = 2,
            MAPPING_EXISTS = 3
        }


        public static ReportDocument LoadReport(string reportName, string reportHeader, DataTable dtRadAppt)
        {
            // DataTable dtRadAppt = new DataTable();
            //this.reportTitle = reportTitle;
            System.Globalization.CultureInfo ci = new System.Globalization.CultureInfo("en-US");
            ReportDocument rdc_do = new ReportDocument();
            string time = DateTime.Now.ToShortTimeString();

            rdc_do = new ReportDocument();
            //  rdc_do.Load(@"C:\NewReportCache\V101\" + reportName);
            try
            {
                //// rdc_do.Load(System.Configuration.ConfigurationSettings.AppSettings["ReportPath"].ToString() + "\\" + reportName);
                rdc_do.Load(Application.StartupPath + "\\" + reportName);
                rdc_do.DataDefinition.FormulaFields["Time"].Text = "\"" + DateTime.Now.ToString("D", ci) + " " + time + "\"";

                rdc_do.DataDefinition.FormulaFields["ReportHeader"].Text = "'" + reportHeader + "'";



                rdc_do.SetDataSource(dtRadAppt);

                return rdc_do;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }


        }

        public static DataTable ExportGridViewToTable(RadGridView gridview)
        {
            DataTable dataTable = new DataTable();

            //create columns
            for (int i = 0; i < gridview.Columns.Count; i++)
            {
                dataTable.Columns.Add("column" + i.ToString());
            }

            //populate data
            foreach (GridViewDataRowInfo row in gridview.Rows)
            {
                DataRow dr = dataTable.NewRow();
                for (int j = 0; j < gridview.Columns.Count; j++)
                {
                    dr["column" + j.ToString()] = row.Cells[j].Value;
                }

                dataTable.Rows.Add(dr);
            }

            return dataTable;

        }

        public static ReportDocument LoadReport(string reportName, string reportTitle, bool IsChkPrintCriteria, string ReportCriteria, DataTable dtRadAppt)
        {
            // DataTable dtRadAppt = new DataTable();
            //this.reportTitle = reportTitle;
            System.Globalization.CultureInfo ci = new System.Globalization.CultureInfo("en-US");
            ReportDocument rdc_do = new ReportDocument();
            string time = DateTime.Now.ToShortTimeString();

            rdc_do = new ReportDocument();
            //  rdc_do.Load(@"C:\NewReportCache\V101\" + reportName);
            try
            {
                rdc_do.Load(System.Configuration.ConfigurationSettings.AppSettings["ReportPath"].ToString() + "\\" + reportName);
                ////////  rdc_do.SetDatabaseLogon("sa", "TkcDba");
                // rdc_do.Load("C:\Users\azadar.hussain\AppData\Local\Temp\"+reportName);
                //File.Copy(@"\\server-01\Reports\rptRequisitionStatus.rpt", @"C:\Inetpub\rptRequisitionStatus.rpt", true);
                //rdc_do.DataDefinition.FormulaFields("Time", DateTime.Now.ToString("D", ci) + " " + time);
                //rdc_do.SetParameterValue("ReportCriteria", ReportCriteria);
                rdc_do.DataDefinition.FormulaFields["Time"].Text = "\"" + DateTime.Now.ToString("D", ci) + " " + time + "\"";

                // rdc_do.DataDefinition.FormulaFields["ReportHeader"].Text = CompanyName;

                if (!string.IsNullOrEmpty(reportTitle))
                {
                    // rdc_do.DataDefinition.FormulaFields["ReportTitle"].Text = "\"" + reportTitle + "\"";
                    rdc_do.DataDefinition.FormulaFields["ReportTitle"].Text = "'" + reportTitle + "'";
                }
                if (IsChkPrintCriteria)
                {
                    rdc_do.DataDefinition.FormulaFields["ReportCriteria"].Text = "'" + ReportCriteria + "'";
                }
                else
                {
                    rdc_do.DataDefinition.FormulaFields["ReportCriteria"].Text = string.Empty;
                }

                rdc_do.SetDataSource(dtRadAppt);

                return rdc_do;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }


        }

        public static ReportDocument LoadReport(string reportName, string reportTitle, bool IsChkPrintCriteria, string ReportCriteria, DataTable dtRadAppt, ref ReportDocument RDC)
        {
            // DataTable dtRadAppt = new DataTable();
            //this.reportTitle = reportTitle;
            System.Globalization.CultureInfo ci = new System.Globalization.CultureInfo("en-US");
            ReportDocument rdc_do = new ReportDocument();

            string time = DateTime.Now.ToShortTimeString();

            rdc_do = new ReportDocument();
            //  rdc_do.Load(@"C:\NewReportCache\V101\" + reportName);
            try
            {
                rdc_do.Load(System.Configuration.ConfigurationSettings.AppSettings["ReportPath"].ToString() + "\\" + reportName);
                ////////  rdc_do.SetDatabaseLogon("sa", "TkcDba");
                // rdc_do.Load("C:\Users\azadar.hussain\AppData\Local\Temp\"+reportName);
                //File.Copy(@"\\server-01\Reports\rptRequisitionStatus.rpt", @"C:\Inetpub\rptRequisitionStatus.rpt", true);
                //rdc_do.DataDefinition.FormulaFields("Time", DateTime.Now.ToString("D", ci) + " " + time);
                //rdc_do.SetParameterValue("ReportCriteria", ReportCriteria);
                rdc_do.DataDefinition.FormulaFields["Time"].Text = "\"" + DateTime.Now.ToString("D", ci) + " " + time + "\"";

                // rdc_do.DataDefinition.FormulaFields["ReportHeader"].Text = CompanyName;

                if (!string.IsNullOrEmpty(reportTitle))
                {
                    // rdc_do.DataDefinition.FormulaFields["ReportTitle"].Text = "\"" + reportTitle + "\"";
                    rdc_do.DataDefinition.FormulaFields["ReportTitle"].Text = "'" + reportTitle + "'";
                }
                if (IsChkPrintCriteria)
                {
                    rdc_do.DataDefinition.FormulaFields["ReportCriteria"].Text = "'" + ReportCriteria + "'";
                }
                else
                {
                    rdc_do.DataDefinition.FormulaFields["ReportCriteria"].Text = string.Empty;
                }

                rdc_do.SetDataSource(dtRadAppt);
                RDC = rdc_do;
                return rdc_do;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }


        }
        public static void ExportReport(string reportName, string reportTitle, bool IsChkPrintCriteria, string ReportCriteria, DataTable dtRadAppt)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            ReportDocument rpt;
            string FilePath = string.Empty;
            saveFileDialog1.InitialDirectory = Convert.ToString(Environment.SpecialFolder.MyDocuments);
            saveFileDialog1.Filter = "pdf Files (*.PDF)|*.pdf|Execl files (*.xls)|*.xls|Word Document (*.DOC)|*.doc";
            saveFileDialog1.FilterIndex = 1;
            //Microsoft Office Excel 97-2003 Worksheet (.xls)
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FilePath = saveFileDialog1.FileName;
                rpt = LoadReport(reportName, reportTitle, IsChkPrintCriteria, ReportCriteria, dtRadAppt);
                if (FilePath.Contains(".pdf"))
                {
                    rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, FilePath);
                }
                else if (FilePath.Contains(".xlsx") || FilePath.Contains(".xls"))
                {
                    rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.ExcelRecord, FilePath);
                }
                else if (FilePath.Contains(".doc"))
                {
                    rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, FilePath);
                }
                rpt.Close();
                MessageBox.Show("Export Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        public static void ExportReport(ReportDocument _assignRpt)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            ReportDocument rpt;
            string FilePath = string.Empty;
            saveFileDialog1.InitialDirectory = Convert.ToString(Environment.SpecialFolder.MyDocuments);
            saveFileDialog1.Filter = "pdf Files (*.PDF)|*.pdf|Execl files (*.xls)|*.xls|Word Document (*.DOC)|*.doc";
            saveFileDialog1.FilterIndex = 1;
            //Microsoft Office Excel 97-2003 Worksheet (.xls)
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FilePath = saveFileDialog1.FileName;
                rpt = _assignRpt;
                if (FilePath.Contains(".pdf"))
                {
                    rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, FilePath);
                }
                else if (FilePath.Contains(".xlsx") || FilePath.Contains(".xls"))
                {
                    rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.ExcelRecord, FilePath);
                }
                else if (FilePath.Contains(".doc"))
                {
                    rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, FilePath);
                }
                rpt.Close();
                MessageBox.Show("Export Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
        public static DataTable GetMessage(int id) {
            SqlConnection conn = Connection.HMSConnection;
            SqlCommand cmd = new SqlCommand("usp_GetAllApplicationMessages", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_nId", id);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            
            return dt;
        }

        public static void FillCombo(int appID, ComboBox cb, int type, int branchid, string byid = null, int select = 0)
        {
            try
            {
                string storeProcedureName = "";

                switch (appID)
                {
                    case 1:
                        storeProcedureName = "usp_Master_FillCombo";
                        break;
                    case 2:
                        storeProcedureName = "usp_Master_FillCombo";
                        break;
                    case 3:
                        storeProcedureName = "usp_Master_FillCombo";
                        break;
                    case 4:
                        storeProcedureName = "usp_Master_FillComboCath";
                        break;
                    default:
                        storeProcedureName = "usp_Master_FillCombo";
                        break;
                }

                SqlConnection conn = Connection.HMSConnection;
                SqlCommand cmd = new SqlCommand(storeProcedureName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@branchid", branchid);
                //cmd.Parameters.AddWithValue("@byid", Convert.ToInt32(byid));
                cmd.Parameters.AddWithValue("@byid", byid);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (select == 1)
                {
                    DataRow dr;
                    dr = dt.NewRow();
                    dr["Value"] = "0";
                    //dr["Key"] = "SELECT";
                    dr["Key"] = "Please Select an Option";
                    dt.Rows.InsertAt(dr, 0);
                }

                cb.ValueMember = "Value";
                cb.DisplayMember = "Key";
                cb.DataSource = dt;
                cb.SelectedIndex = 0;

            }
            catch (Exception ex)
            {
                var exp = ex.Message;

            }
        }
        public static void TelerikFillCombo(int appID, RadDropDownList cb, int type, int branchid, string byid = null, int select = 0, string byParameter = null)
        {
            try
            {
                string storeProcedureName = "";

                switch (appID)
                {
                    case 1:
                        storeProcedureName = "usp_Master_FillCombo";
                        break;
                    case 2:
                        storeProcedureName = "usp_Master_FillCombo";
                        break;
                    case 3:
                        storeProcedureName = "usp_Master_FillCombo";
                        break;
                    case 4:
                        storeProcedureName = "usp_Master_FillComboCath";
                        break;
                    default:
                        storeProcedureName = "usp_Master_FillCombo";
                        break;
                }

                SqlConnection conn = Connection.HMSConnection;
                SqlCommand cmd = new SqlCommand(storeProcedureName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@branchid", branchid);

                if (byid != null)
                {
                    cmd.Parameters.AddWithValue("@byid", Convert.ToInt32(byid));
                }
                else
                {
                    cmd.Parameters.AddWithValue("@byid", System.DBNull.Value);
                }
                if (byParameter != null)
                {
                    cmd.Parameters.AddWithValue("@byparameter", byParameter);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@byparameter", System.DBNull.Value);
                }
               // cmd.Parameters.AddWithValue("@byid", Convert.ToInt32(byid));
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (@select == 1)
                {
                    DataRow dr;
                    dr = dt.NewRow();
                    dr["Value"] = 0;
                    dr["Key"] = "Please Select an Option";
                    dt.Rows.InsertAt(dr, 0);
                }

                cb.ValueMember = "Value";
                cb.DisplayMember = "Key";
                cb.DataSource = dt;
                cb.SelectedIndex = 0;

            }
            catch (Exception ex)
            {
                var exp = ex.Message;
                MessageBox.Show(exp);
            }
        }
        public static void TelerikFillCombo(RadDropDownList cb, int type, int branchid, string byid = null, int select = 0)
        {
            try
            {
                SqlConnection conn = Connection.HMSConnection;
                SqlCommand cmd = new SqlCommand("usp_Master_FillCombo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@branchid", branchid);

                if (byid != null)
                {
                    cmd.Parameters.AddWithValue("@byid", Convert.ToInt32(byid));
                }
                else
                {
                    cmd.Parameters.AddWithValue("@byid", System.DBNull.Value);
                }
               
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (@select == 1)
                {
                    DataRow dr;
                    dr = dt.NewRow();
                    dr["Value"] = 0;
                    dr["Key"] = "Please Select an Option";
                    dt.Rows.InsertAt(dr, 0);
                }

                cb.ValueMember = "Value";
                cb.DisplayMember = "Key";
                cb.DataSource = dt;
                cb.SelectedIndex = 0;

            }
            catch (Exception ex)
            {
                var exp = ex.Message;
                MessageBox.Show(exp);
            }
        }

        public static DataTable DataTableFillCombo(int type, int branchid, string byid = null, int select = 0)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection conn = Connection.HMSConnection;
                SqlCommand cmd = new SqlCommand("usp_Master_FillCombo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@branchid", branchid);

                if (byid != null)
                {
                    cmd.Parameters.AddWithValue("@byid", Convert.ToInt32(byid));
                }
                else
                {
                    cmd.Parameters.AddWithValue("@byid", System.DBNull.Value);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
              
                da.Fill(dt);
                if (@select == 1)
                {
                    DataRow dr;
                    dr = dt.NewRow();
                    dr["Value"] = 0;
                    dr["Key"] = "Please Select an Option";
                    dt.Rows.InsertAt(dr, 0);
                }

                return dt;

            }
            catch (Exception ex)
            {
                var exp = ex.Message;
                MessageBox.Show(exp);
                return dtUserLoginInfo;
            }
        }
        public static void setcheckedboxvalues(CheckedListBox checkedListBox1, string s)
        {
          
            string[] values = s.Split(',');
            for (int i = 0; i < values.Length; i++)
            {
                values[i] = values[i].Trim();
            }

            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                //checkedListBox1.SetItemChecked(i, false);//First uncheck the old value!
                //
                for (int x = 0; x < values.Length; x++)
                {
                    var row = (checkedListBox1.Items[i] as DataRowView).Row["Value"].ToString();
                    var va = values[x].ToString();
                    if (row == va)
                    {
                        //Check only if they match! 
                        checkedListBox1.SetItemChecked(i, true);
                    }
   
                }
            }

        }

        public static void Filllistbox(ListBox cb, int type, int branchid, string byid = null, int select = 0)
        {
            try
            {

                SqlConnection conn = Connection.HMSConnection;
                SqlCommand cmd = new SqlCommand("usp_Master_FillCombo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@branchid", branchid);
                cmd.Parameters.AddWithValue("@byid", Convert.ToInt32(byid));
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (select == 1)
                {
                    DataRow dr;
                    dr = dt.NewRow();
                    dr["Value"] = '0';
                    dr["Key"] = "SELECT";
                    dt.Rows.InsertAt(dr, 0);
                }
                cb.DataSource = dt;
                cb.ValueMember = "Value";
                cb.DisplayMember = "Key";
                cb.SelectedIndex = 0;

            }
            catch (Exception ex)
            {
                var exp = ex.Message;

            }
        }


        public static void Uncheckchecklistitem(CheckedListBox clb)
            {
                while (clb.CheckedIndices.Count > 0)
                    clb.SetItemChecked(clb.CheckedIndices[0], false);
            }
        

        private static void ClearControlValue(Control con)
        {
            if (con is TextBox)
            {
                TextBox tb = (TextBox)con;
                con.Tag = "";
                con.Text = "";
            }
            
            else if (con is MaskedTextBox)
            {
                MaskedTextBox mtb = (MaskedTextBox)con;
                mtb.Text = "";
            }
            else if (con is CheckBox)
            {
                CheckBox cb = (CheckBox)con;
                cb.Checked = false;
            }
            
            else if (con is DataGridView)
            {
                try
                {
                    ((DataGridView)con).Rows.Clear();
                }
                catch (Exception )
                {
                    try
                    {
                        ((DataTable)((DataGridView)con).DataSource).Rows.Clear();
                    }
                    catch (Exception )
                    { }
                }
            }
            else if (con is GroupBox)
            {
                GroupBox cb = (GroupBox)con;
                ClearForms(cb);
            }
            else if (con is TabControl)
            {
                try
                {
                    TabControl tab = con as TabControl;
                    ClearForms(tab);
                }
                catch (Exception )
                { }
            }
            else if (con is DateTimePicker)
            {
                try
                {
                    if (con.Name.ToUpper().Contains("WEF"))
                        ((DateTimePicker)con).Value = DateTime.Now.AddHours(1);
                    else
                        ((DateTimePicker)con).Value = DateTime.Now;
                }
                catch (Exception )
                { }
            }
        }

        public static void ClearForms(Form gb)
        {
            foreach (Control con in gb.Controls)
            {
                ClearControlValue(con);
            }
        }

        public static void ClearForms(RadForm gb)
        {
            foreach (Control con in gb.Controls)
            {
                ClearControlValue(con);
            }
        }

        public static void ClearForms(GroupBox gb)
        {
            foreach (Control con in gb.Controls)
            {
                ClearControlValue(con);
            }
        }

        public static void ClearForms(TabControl tabCon)
        {
            foreach (TabPage tbpg in tabCon.TabPages)
            {
                ClearTabPage(tbpg);
            }
        }

        public static void ClearTabPage(TabPage tabPG)
        {
            foreach (Control con in tabPG.Controls)
            {
                ClearControlValue(con);
            }
        }

        public static void HideShowColumns(DataGridView dg)
        {
            if (dg == null)
            {
                return;
            }
            // Loop through all of the columns in the grid.
            foreach (Object col in dg.Columns)
            {
                if (col is DataGridViewTextBoxColumn)
                {
                    DataGridViewTextBoxColumn dgTextBox = (DataGridViewTextBoxColumn)col;
                    if (dgTextBox.HeaderText == "InsertedBy")
                    {
                        dgTextBox.Visible = false;
                    }
                }
                if (col is DataGridViewTextBoxColumn)
                {
                    DataGridViewTextBoxColumn dgTextBox = (DataGridViewTextBoxColumn)col;
                    if (dgTextBox.HeaderText == "InsertedOn")
                    {
                        dgTextBox.Visible = false;
                    }
                }
                if (col is DataGridViewTextBoxColumn)
                {
                    DataGridViewTextBoxColumn dgTextBox = (DataGridViewTextBoxColumn)col;
                    if (dgTextBox.HeaderText == "EditedBy")
                    {
                        dgTextBox.Visible = false;
                    }
                }
                if (col is DataGridViewTextBoxColumn)
                {
                    DataGridViewTextBoxColumn dgTextBox = (DataGridViewTextBoxColumn)col;
                    if (dgTextBox.HeaderText == "EditedOn")
                    {
                        dgTextBox.Visible = false;
                    }
                }
                if (col is DataGridViewTextBoxColumn)
                {
                    DataGridViewTextBoxColumn dgTextBox = (DataGridViewTextBoxColumn)col;
                    if (dgTextBox.HeaderText == "ComputerID")
                    {
                        dgTextBox.Visible = false;
                    }
                }
                if (col is DataGridViewTextBoxColumn)
                {
                    DataGridViewTextBoxColumn dgTextBox = (DataGridViewTextBoxColumn)col;
                    if (dgTextBox.HeaderText == "ApplicationID")
                    {
                        dgTextBox.Visible = false;
                    }
                }
                if (col is DataGridViewCheckBoxColumn)
                {
                    DataGridViewCheckBoxColumn dgTextBox = (DataGridViewCheckBoxColumn)col;
                    if (dgTextBox.HeaderText == "Deleted")
                    {
                        dgTextBox.Visible = false;
                    }
                }

                if (col is DataGridViewCheckBoxColumn)
                {
                    DataGridViewCheckBoxColumn dgTextBox = (DataGridViewCheckBoxColumn)col;
                    if (dgTextBox.HeaderText == "IsAssignable")
                    {
                        dgTextBox.Visible = false;
                    }
                }
                // Hide the Salary and SS# Columns.

            }
        }

        public static void HideShowColumns(DataGridView dg, string TextBoxHeaderText1, string TextBoxHeaderText2, string TextBoxHeaderText3, string TextBoxHeaderText4)
        {
            if (dg == null)
            {
                return;
            }
            // Loop through all of the columns in the grid.
            foreach (DataGridViewColumn col in dg.Columns)
            {
                if (col.HeaderText == TextBoxHeaderText1)
                {
                    col.Visible = false;
                }
                if (col.HeaderText == TextBoxHeaderText2)
                {
                    col.Visible = false;
                }
                if (col.HeaderText == TextBoxHeaderText3)
                {
                    col.Visible = false;
                }
                if (col.HeaderText == TextBoxHeaderText4)
                {
                    col.Visible = false;
                }
            }
        }

        public static void HideShowColumns(DataGridView dg, string TextBoxHeaderText1, string TextBoxHeaderText2, string TextBoxHeaderText3)
        {
            if (dg == null)
            {
                return;
            }
            // Loop through all of the columns in the grid.
            foreach (DataGridViewColumn col in dg.Columns)
            {
                if (col.HeaderText == TextBoxHeaderText1)
                {
                    col.Visible = false;
                }
                if (col.HeaderText == TextBoxHeaderText2)
                {
                    col.Visible = false;
                }
                if (col.HeaderText == TextBoxHeaderText3)
                {
                    col.Visible = false;
                }
            }
        }

        public static void HideShowColumns(DataGridView dg, string TextBoxHeaderText1, string TextBoxHeaderText2)
        {
            if (dg == null)
            {
                return;
            }
            // Loop through all of the columns in the grid.
            foreach (DataGridViewColumn col in dg.Columns)
            {
                if (col.HeaderText == TextBoxHeaderText1)
                {
                    col.Visible = false;
                }
                if (col.HeaderText == TextBoxHeaderText2)
                {
                    col.Visible = false;
                }
            }
        }

        public static void HideShowTelerikColumns(RadGridView dg, string TextBoxHeaderText1)
        {
            if (dg == null)
            {
                return;
            }
            // Loop through all of the columns in the grid.
            foreach (GridViewColumn column in dg.Columns)
            {
                if (column.HeaderText == TextBoxHeaderText1)
                {
                    column.IsVisible = false;
                }

            }
        }
        public static void HideShowTelerikColumns(RadGridView dg, string TextBoxHeaderText1, string TextBoxHeaderText2)
        {
            if (dg == null)
            {
                return;
            }
            // Loop through all of the columns in the grid.
            foreach (GridViewColumn column in dg.Columns)
            {
                if (column.HeaderText == TextBoxHeaderText1)
                {
                    column.IsVisible = false;
                }
                if (column.HeaderText == TextBoxHeaderText2)
                {
                    column.IsVisible = false;
                }
               
            }
        }
        public static void HideShowTelerikColumns(RadGridView dg, string TextBoxHeaderText1, string TextBoxHeaderText2, string TextBoxHeaderText3)
        {
            if (dg == null)
            {
                return;
            }
            // Loop through all of the columns in the grid.
            foreach (GridViewColumn column in dg.Columns)
            {
                if (column.HeaderText == TextBoxHeaderText1)
                {
                    column.IsVisible = false;
                }
                if (column.HeaderText == TextBoxHeaderText2)
                {
                    column.IsVisible = false;
                }
                if (column.HeaderText == TextBoxHeaderText3)
                {
                    column.IsVisible = false;
                }
               
            }
        }
        public static void HideShowTelerikColumns(RadGridView dg, string TextBoxHeaderText1, string TextBoxHeaderText2, string TextBoxHeaderText3, string TextBoxHeaderText4)
        {
            if (dg == null)
            {
                return;
            }
            // Loop through all of the columns in the grid.
            foreach (GridViewColumn column in dg.Columns)
            {
                if (column.HeaderText == TextBoxHeaderText1)
                {
                    column.IsVisible = false;
                }
                if (column.HeaderText == TextBoxHeaderText2)
                {
                    column.IsVisible = false;
                }
                if (column.HeaderText == TextBoxHeaderText3)
                {
                    column.IsVisible = false;
                }
                if (column.HeaderText == TextBoxHeaderText4)
                {
                    column.IsVisible = false;
                }
               
            }
        }

        public static void HideShowTelerikColumns(RadGridView dg, string TextBoxHeaderText1, string TextBoxHeaderText2, string TextBoxHeaderText3, string TextBoxHeaderText4, string TextBoxHeaderText5)
        {
            if (dg == null)
            {
                return;
            }
            // Loop through all of the columns in the grid.
            foreach (GridViewColumn column in dg.Columns)
            {
                if (column.HeaderText == TextBoxHeaderText1)
                {
                    column.IsVisible = false;
                }
                if (column.HeaderText == TextBoxHeaderText2)
                {
                    column.IsVisible = false;
                }
                if (column.HeaderText == TextBoxHeaderText3)
                {
                    column.IsVisible = false;
                }
                if (column.HeaderText == TextBoxHeaderText4)
                {
                    column.IsVisible = false;
                }
                if (column.HeaderText == TextBoxHeaderText5)
                {
                    column.IsVisible = false;
                }
            }
        }
    }

    public static class FieldValidate
    {
        static Func<string, bool> ivalid = m => m == "0" || m == string.Empty ?
            false : true;

        public static bool ForEachLoop(this DataGridView values, string columnName, string MessageBoxCaption)
        {
            foreach (DataGridViewRow dgvr in values.Rows)
            {
                return IsMessageBox(dgvr.Cells[columnName].Value.ToString(), MessageBoxCaption);
            }
            return true;

        }
        public static bool IsMessageBox(string value, string MessageBoxCaption)
        {
            if (!ivalid(value))
            {
                MessageBox.Show(MessageBoxCaption, "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            return true;
        }
        public static bool TextBoxMessage(this TextBox value, string MessageBoxCaption)
        {
            if (!ivalid(value.Text))
            {
                MessageBox.Show(MessageBoxCaption, "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                value.Focus();
                return false;
            }
            return true;
        }


        static Func<DateTime, bool> isvalidate = m => m <= DateTime.Now ?
           false : true;

        public static bool DuplicateValue(this System.Data.DataTable dt, string ColumnName, string CompareValue, string MessageBoxCaption)
        {
            foreach (DataRow dr in dt.Rows)
            {
                if (CompareValue == dr[ColumnName].ToString())
                {
                    MessageBox.Show(MessageBoxCaption, "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
            }
            return true;
        }


        public static bool DuplicateGridValue(Telerik.WinControls.UI.RadGridView grid, string ColumnName, string CompareValue, string MessageBoxCaption)
        {
            
            foreach (Telerik.WinControls.UI.GridViewRowInfo row in grid.Rows)
            {
                if (CompareValue == row.Cells[ColumnName].Value.ToString())
                {
                    MessageBox.Show(MessageBoxCaption, "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
            }
            return true;
        }

        public static int BedServicesAgainstWardCategory(this string value)
        {
            int ServicID = 0;
            switch (value)
            {
                case "1": // Delux
                    ServicID = 1395;
                    break;
                case "2": // Private
                    ServicID = 1394;
                    break;
                case "3": // Semi Private
                    ServicID = 1393;
                    break;
                case "4": // General
                    ServicID = 1392;
                    break;
            }

            return ServicID;
        }

        public static int ConsultantServicesAgainstWardCategory(this string value)
        {
            int ServicID = 0;
            switch (value.ToString())
            {
                case "1": // Delux
                    ServicID = 1400;
                    break;
                case "2": // Private
                    ServicID = 1399;
                    break;
                case "3": // Semi Private
                    ServicID = 1398;
                    break;
                case "4": // General
                    ServicID = 1397;
                    break;
            }

            return ServicID;
        }

        public static bool GridColumnsValidate(this DataGridViewRow dgv, string cellName)
        {
            if (!ivalid(dgv.Cells[cellName].Value.ToString()))
            {
                return false;
            }
            return true;
        }

        public static bool ValidatedWithCurrentDateTime(this DateTimePicker dtp, string MessageCaption)
        {
            if (!isvalidate(dtp.Value))
            {
                MessageBox.Show(MessageCaption, "Stop", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                dtp.Focus();
                return false;
            }
            return true;
        }

        public static int RoundOff_10(this decimal i)
        {
            if (i > 0)
            {
                return ((int)((i + 5) / 10)) * 10; //((int)Math.Round(i / 10)) * 10;
            }
            else
            {
                int total = 0;
                total = ((int)((Math.Abs(i) + 5) / 10)) * 10;
                return -1 * total;
            }
           
        }

        public static int RoundOff_10(this double i)
        {
            return ((int)Math.Round(Math.Abs(i) / 10)) * 10;
        }

        public static string ToInitcap(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;
            char[] charArray = new char[str.Length];
            bool newWord = true;
            for (int i = 0; i < str.Length; ++i)
            {
                Char currentChar = str[i];
                if (Char.IsLetter(currentChar))
                {
                    if (newWord)
                    {
                        newWord = false;
                        currentChar = Char.ToUpper(currentChar);
                    }
                    else
                    {
                        currentChar = Char.ToLower(currentChar);
                    }
                }
                else if (Char.IsWhiteSpace(currentChar))
                {
                    newWord = true;
                }
                charArray[i] = currentChar;
            }
            return new string(charArray);
        }
    }

        #endregion

       
}

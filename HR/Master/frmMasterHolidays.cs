using HRMS;
using HRMS.Classes.DLL;
using Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;
using Telerik.WinControls;
using Utilities;

namespace HRMS.Master
{
    public partial class frmMasterHolidays : FormExtention
    {
        public static bool IsLoaded = false;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        HolidayMaster _holidayMaster = null;
        HolidayMasterDB holidayDB = new HolidayMasterDB();
        private int locationChangeCount = 0;
        private int religionChangeCount = 0;

        int holidayId;
        private int _menuID = 493;

        public frmMasterHolidays()
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);
        }
        public frmMasterHolidays(int menuID)
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);
        }

        private void frmMasterHolidays_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            BindCombos();

            dtToDate.Value = DateTime.Now;
            dtFromDate.Value = DateTime.Now;
            txtTotalDays.Value = "1";

            ClearControl();

            ucToolBar2.btnDelete.Visible = false;
        }

        public override void BindCombos()
        {
            Helper.TelerikFillCombo(1, cmbLocation, 303, m_objUser.BranchID, null, 0);
            Helper.TelerikFillCombo(1, cmbReligion, 136, m_objUser.BranchID, null, 0);


        }

        private void LoadGradeData()
        {
            //DataTable dataTable = allowanceDB.GetAllAllowanceMaster();
            //dtGradeMaster.DataSource = dataTable;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmMasterHolidays_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }


        #region UCToolBar_Event

        public override MasterUserCreation GetUser()
        {
            return m_objUser;
        }

        public override SecurityManagerDB GetSecurityManagerDB()
        {
            return objSecManagerDB;
        }
        public override bool Save_Document()
        {
            try
            {
                //if (isValidated)
                Save();
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
                return false;
            }

            return true;
        }

        public override void ClearControls()
        {
            bUpdateMode = false;
            ClearControl();
        }

        private void ClearControl()
        {
            holidayId = 0;

            txtHolidayName.Text = "";
            chkIsLunar.IsChecked = false;
            dtFromDate.Value = DateTime.Now;
            dtToDate.Value = DateTime.Now;
            cmbLocation.CheckedItems.Clear();
            cmbReligion.CheckedItems.Clear();
            cmbLocation.SelectedIndex = 0;
            locationChangeCount = 0;
            religionChangeCount = 0;
            cmbReligion.SelectedIndex = 0;
            //txtTotalDays.Text = "1";

            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            ucToolBar2.btnDelete.Enabled = false;

        }


        public override bool UpdateRecord()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }

            return true;
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(txtHolidayName.Text))
            {
                Helper.CustomMessage("Name of Holiday Required!", "Blank", RadMessageIcon.Exclamation);
            }
            else if (Convert.ToInt32(txtTotalDays.Text) <= 0)
            {
                Helper.CustomMessage("Days selected are Invalid", "Invalid Days", RadMessageIcon.Exclamation);

            }
            else if (cmbLocation.CheckedItems.Count == 0 || cmbReligion.CheckedItems.Count == 0)
            {
                Helper.CustomMessage("Location or Religion selection is Invalid", "Invalid Location or Religion", RadMessageIcon.Exclamation);
            }
            else
            {

                _holidayMaster = new HolidayMaster();
                _holidayMaster.Id = holidayId;
                _holidayMaster.HolidayName = txtHolidayName.Text;
                _holidayMaster.StartDate = dtFromDate.Value;
                _holidayMaster.EndDate = dtToDate.Value;
                _holidayMaster.TotalDays = Convert.ToInt32(txtTotalDays.Text);
                _holidayMaster.IsLunar = Convert.ToBoolean(chkIsLunar.IsChecked);

                //if (_holidayMaster.Id <= 0)
                {
                    var dup = holidayDB.GetAllHolidayMaster(
                        holidayName: txtHolidayName.Text);
                    if (dup.Rows.Count > 0)
                    {
                        if (dup.Rows[0]["Id"].ToString() == _holidayMaster.Id.ToString())
                        {

                        }
                        else
                        {
                            Helper.CustomMessage("Holiday Name already Exists", "Duplicate Entry", RadMessageIcon.Exclamation);
                            return;
                        }
                    }
                }

                DataTable duplicate = holidayDB.GetAllHolidayMaster(
                    //holidayName: txtHolidayName.Text,
                    //totalDays: txtTotalDays.Text,
                    //isLunar: chkIsLunar.IsChecked,
                    startDate: dtFromDate.Value.ToString("yyyy/MM/dd"),
                    endDate: dtToDate.Value.ToString("yyyy/MM/dd"));
                if (duplicate.Rows.Count > 0)
                {
                    if (_holidayMaster.Id <= 0)
                    {
                        Helper.CustomMessage("You are trying to add a Holiday which was already created", "Duplicate Entry", RadMessageIcon.Exclamation);
                        return;
                    }
                    if (duplicate.Rows.Count > 1)
                    {
                        Helper.CustomMessage("Holiday already created for selected dates", "Duplicate Entry", RadMessageIcon.Exclamation);
                        return;
                    }

                    if (Convert.ToInt32(duplicate.Rows[0]["Id"].ToString()) != _holidayMaster.Id)
                    {
                        Helper.CustomMessage("Holiday already created for selected dates", "Duplicate Entry", RadMessageIcon.Exclamation);
                        return;
                    }
                }
                //else
                {
                    if (bUpdateMode)
                    {
                        if (holidayDB.UpdateHolidayMaster(_holidayMaster, cmbLocation, cmbReligion))
                        {
                            Helper.UpdateMessage("Holiday");
                            ClearControls();
                        }
                    }
                    else
                    {
                        if (holidayDB.InsertHolidayMaster(_holidayMaster, cmbLocation, cmbReligion))
                        {
                            Helper.SaveMessage("Holiday");
                            ClearControls();
                        }
                    }
                }

            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(139);
                objRecordSearch.ShowDialog();


                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    ClearControls();
                    bUpdateMode = true;
                    holidayId = Convert.ToInt32(objRecordSearch.ReturnColumn);
                    _holidayMaster = holidayDB.GetHolidayMaster(holidayId);
                    if (_holidayMaster != null)
                    {
                        MapHoliday();
                    }
                }
            }

            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        private void MapHoliday()
        {
            try
            {
                holidayId = _holidayMaster.Id;
                txtHolidayName.Text = _holidayMaster.HolidayName;
                dtFromDate.Value = _holidayMaster.StartDate.Date;
                dtToDate.Value = _holidayMaster.EndDate;
                txtTotalDays.Text = _holidayMaster.TotalDays.ToString();
                chkIsLunar.IsChecked = _holidayMaster.IsLunar;

                DataTable religionList = holidayDB.GetAllReligionWiseHoliday(holidayId);
                DataTable locationList = holidayDB.GetAllLocationWiseHoliday(holidayId);

                foreach (var religion in cmbReligion.Items)
                {
                    for (int i = 0; i < religionList.Rows.Count; i++)
                    {
                        if (religionList.Rows[i]["religionId"].ToString() == religion.Value.ToString())
                        {
                            cmbReligion.SelectedValue = religion.Value;

                        }
                    }
                }

                religionChangeCount = cmbReligion.CheckedItems.Count;

                foreach (var location in cmbLocation.Items)
                {
                    for (int i = 0; i < locationList.Rows.Count; i++)
                    {
                        if (locationList.Rows[i]["LocationId"].ToString() == location.Value.ToString())
                        {
                            cmbLocation.SelectedValue = location.Value;

                        }
                    }
                }

                ucToolBar2.btnSave.Enabled = true;
                ucToolBar2.btnSavenClose.Enabled = false;


                locationChangeCount = cmbLocation.CheckedItems.Count;

            }
            catch (Exception e)
            {
                Console.WriteLine(e);

            }
        }

        private void dtToDate_ValueChanged(object sender, EventArgs e)
        {
            //if (_holidayMaster == null || bUpdateMode == false)
            //{
            //    var startDate = dtFromDate.Value;
            //    var endDate = dtToDate.Value;


            //    if (endDate < startDate)
            //    {
            //        dtToDate.Value = dtFromDate.Value;
            //    }
            //    else
            //    {
            //        var days = (endDate - startDate).TotalDays +1;
            //        txtTotalDays.Text = days.ToString();
            //    }
            //}
            //else
            //{
            //    var startDate = _holidayMaster.StartDate;
            //    var endDate = _holidayMaster.EndDate;


            //    if (endDate < startDate)
            //    {
            //        dtToDate.Value = dtFromDate.Value;
            //    }
            //    else
            //    {
            //        var days = (endDate - startDate).TotalDays +1;
            //        txtTotalDays.Text = days.ToString();
            //    }
            //}

            var startDate = dtFromDate.Value;
            var endDate = dtToDate.Value;

            if (endDate < startDate)
            {
                dtToDate.Value = dtFromDate.Value;
                endDate = dtToDate.Value;
            }

            var days = (endDate - startDate).TotalDays + 1;
            txtTotalDays.Text = days.ToString();

        }

        private void dtFromDate_ValueChanged(object sender, EventArgs e)
        {
            //if (_holidayMaster == null|| bUpdateMode == false)
            //{
            //    var startDate = dtFromDate.Value;
            //    var endDate = dtToDate.Value;

            //    if (startDate > endDate)
            //    {
            //        dtFromDate.Value = dtToDate.Value;
            //    }
            //    else
            //    {
            //        var days = (endDate - startDate).TotalDays+1;
            //        txtTotalDays.Text = days.ToString();
            //    }
            //}
            //else
            //{
            //    var startDate = _holidayMaster.StartDate;
            //    var endDate = _holidayMaster.EndDate;


            //    if (endDate < startDate)
            //    {
            //        dtToDate.Value = dtFromDate.Value;
            //    }
            //    else
            //    {
            //        var days = (endDate - startDate).TotalDays + 1;
            //        txtTotalDays.Text = days.ToString();
            //    }
            //}

            dtToDate_ValueChanged(null, null);

        }
        #endregion
    }
}

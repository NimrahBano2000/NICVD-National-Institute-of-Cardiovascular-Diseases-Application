using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utilities;

namespace Security
{
    public partial class frmReportViewer : FormExtention
    {
        private string AdmissionNo = "";
        bool isValidated = false;
        public static bool isLoaded = false;
        private int procedureID;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        public UserDB objUserDB = new UserDB();
        DataTable dt = new DataTable();
        private int _menuID = 0;
       //Complications objLeftVentriculogram = new Complications();
       //ComplicationsDB objLeftVentriculogramDB = new ComplicationsDB();
        public frmReportViewer()
        {
            InitializeComponent();
        }

       

        private void frmAddScanProcedureItems_Load(object sender, EventArgs e)
        {
            
            isLoaded = true;
            
        }
       
      

 




       
        
        

      
    }


  
    }


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HRMS
{
    
    public partial class frmExitApplication : Form
    {
        public static bool IsLoaded = false;
        public frmExitApplication()
        {
            InitializeComponent();
        }

        public frmExitApplication(int MenuID)
        {
            InitializeComponent();
        }

        private void frmExitApplication_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            Application.Exit();
        }

        private void frmExitApplication_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }
    }
}

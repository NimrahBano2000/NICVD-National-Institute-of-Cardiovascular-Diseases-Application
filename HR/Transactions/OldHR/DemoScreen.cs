using System;
using System.Collections.Generic;
using System.Windows.Forms;


namespace HRMS.MasterSetup
{
    public partial class DemoScreen : MetroFramework.Forms.MetroForm
    {
        public static bool IsLoaded = false;
        
        public DemoScreen()
        {
            InitializeComponent();
        }
        public DemoScreen(int menuID)
        {
            InitializeComponent();
        }

        private void DemoScreen_Load(object sender, EventArgs e)
        {
            IsLoaded = true;  
        }

        
        private void DemoScreen_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }
       
    }
}

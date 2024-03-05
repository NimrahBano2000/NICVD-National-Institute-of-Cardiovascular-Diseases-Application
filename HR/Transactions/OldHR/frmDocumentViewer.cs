using System;
using System.Windows.Forms;

namespace HRMS
{
    public partial class frmDocumentViewer : MetroFramework.Forms.MetroForm
    {
        string filepath;
        string fileformat;


        public frmDocumentViewer()
        {
            InitializeComponent();

        }

        public frmDocumentViewer(string filename, string filetype)
        {
            InitializeComponent();
            filepath = filename;
            fileformat = filetype;

        }

        private void frmDocumentViewer_Load(object sender, System.EventArgs e)
        {
            try
            {
                if (fileformat != ".pdf")
                {
                    
                    docViewer1.Visible = true;
                    docViewer1.LoadFromFile(filepath);
                }
                else
                {
                    radPdfViewer1.Visible = true;
                    radPdfViewer1.LoadDocument(filepath);
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Security
{
    public partial class SplashScreenForm : Form
    {
        delegate void StringParameterDelegate(string Text);
        delegate void StringParameterWithStatusDelegate(string Text, TypeOfMessage tom);
        delegate void SplashShowCloseDelegate();
        

        /// <summary>
        /// To ensure splash screen is closed using the API and not by keyboard or any other things
        /// </summary>
        bool CloseSplashScreenFlag = false;

        /// <summary>
        /// Base constructor
        /// </summary>
        public SplashScreenForm()
        {
            InitializeComponent();
           // bw.DoWork += new DoWorkEventHandler(bw_DoWork);
          //  bw.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
           // bw.ProgressChanged += new ProgressChangedEventHandler(bw_ProgressChanged);

            timer1.Interval = 90;
            timer1.Tick += new EventHandler(timer1_Tick);
            timer1.Start();
            //radWaitingBar1.StartWaiting();
        }

        void timer1_Tick(object sender, EventArgs e)
        {
            // Increment the value of the ProgressBar a value of one each time.
            progressBar.Increment(1);
            // Display the textual value of the ProgressBar in the StatusBar control's first panel.
            label2.Text = "Loading..";
            label2.Text = progressBar.Value.ToString() + "% Completed";
            // Determine if we have completed by comparing the value of the Value property to the Maximum value.
            if (progressBar.Value == 5000)
                // Stop the timer.
                timer1.Stop();
        }

        /// <summary>
        /// Displays the splashscreen
        /// </summary>
        /// 

        private void bw_DoWork(object sender, DoWorkEventArgs e)
        {
          //  MakeReportCache();
        }
        private void bw_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
           // progressBar1.Visible = false;
        }

        void bw_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            this.progressBar.Value = e.ProgressPercentage;
        }
        public void ShowSplashScreen()
        {

           // DeleteDirectory(@"D:\NewReportCache");
            if (InvokeRequired)
            {
                // We're not in the UI thread, so we need to call BeginInvoke
                 
                BeginInvoke(new SplashShowCloseDelegate(ShowSplashScreen));                
                return;
            }
            //bw.RunWorkerAsync();
            this.Show();

            Application.Run(this);
        }
        //private void MakeReportCache()
        //{
        //    string fileName = string.Empty;

        //    try
        //    {
        //        string sourcePath = @"\\server-01\Reports";
        //        string targetPath = @"D:\NewReportCache\V101";
        //        string sourceFile = System.IO.Path.Combine(sourcePath);
        //        string destFile = System.IO.Path.Combine(targetPath);
        //        if (!System.IO.Directory.Exists(targetPath))
        //        {
        //            System.IO.Directory.CreateDirectory(targetPath);
        //        }

        //        if (System.IO.Directory.Exists(sourcePath))
        //        {
        //            string[] files = System.IO.Directory.GetFiles(sourcePath);


        //            foreach (string s in files)
        //            {
        //                fileName = System.IO.Path.GetFileName(s);
        //                destFile = System.IO.Path.Combine(targetPath, fileName);
        //                System.IO.File.Copy(s, destFile, true);
        //            }
        //        }
        //        else
        //        {
        //            MessageBox.Show("Report Cache Source path does not exist!");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //MessageBox.Show(ex.Message);
        //    }

        //}
        //public static bool DeleteDirectory(string target_dir)
        //{
        //    bool result = false;
        //    try
        //    {
        //        string[] files = Directory.GetFiles(target_dir);
        //        string[] dirs = Directory.GetDirectories(target_dir);

        //        foreach (string file in files)
        //        {
        //            File.SetAttributes(file, FileAttributes.Temporary);
        //            File.Delete(file);
                    
        //        }

        //        foreach (string dir in dirs)
        //        {
        //            DeleteDirectory(dir);
        //        }

        //        if (Directory.Exists(target_dir))
        //            Directory.Delete(target_dir, false);
        //    }
        //    catch (Exception ex)
        //    {
        //        Security.SecurityManagerDB secDb = new Security.SecurityManagerDB();
        //        secDb.SystemExpection("SplashScreenForm", "Delete Files", ex.Message, DateTime.Now, SystemInformation.ComputerName, 0);
        //    }
        //    return result;
        //}
        /// <summary>
        /// Closes the SplashScreen
        /// </summary>
        public void CloseSplashScreen()
        {
            if (InvokeRequired)
            {
                // We're not in the UI thread, so we need to call BeginInvoke
                BeginInvoke(new SplashShowCloseDelegate(CloseSplashScreen));
                return;
            }
            CloseSplashScreenFlag = true;
            this.Close();
        }

        /// <summary>
        /// Update text in default green color of success message
        /// </summary>
        /// <param name="Text">Message</param>
        public void UdpateStatusText(string Text)
        {
            if (InvokeRequired)
            {
                // We're not in the UI thread, so we need to call BeginInvoke
                BeginInvoke(new StringParameterDelegate(UdpateStatusText), new object[] { Text });
                return;
            }
            // Must be on the UI thread if we've got this far
            
        }


        /// <summary>
        /// Update text with message color defined as green/yellow/red/ for success/warning/failure
        /// </summary>
        /// <param name="Text">Message</param>
        /// <param name="tom">Type of Message</param>
        public void UdpateStatusTextWithStatus(string Text, TypeOfMessage tom)
        {
            if (InvokeRequired)
            {
                // We're not in the UI thread, so we need to call BeginInvoke
                BeginInvoke(new StringParameterWithStatusDelegate(UdpateStatusTextWithStatus), new object[] { Text, tom });
                return;
            }
            // Must be on the UI thread if we've got this far
            
        }

        /// <summary>
        /// Prevents the closing of form other than by calling the CloseSplashScreen function
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SplashForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (CloseSplashScreenFlag == false)
                e.Cancel = true;
        }
    }
}

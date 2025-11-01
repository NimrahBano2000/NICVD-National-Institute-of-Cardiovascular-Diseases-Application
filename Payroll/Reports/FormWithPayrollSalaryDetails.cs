using Security;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Telerik.Documents.SpreadsheetStreaming;
using Telerik.WinControls.Export;
using Telerik.WinControls.UI;

namespace Payroll.Reports
{
    public partial class FormWithPayrollSalaryDetails : FormExtention
    {
        private DataTable _data;
        public FormWithPayrollSalaryDetails()
        {
            InitializeComponent();
        }


        // Constructor to accept DataTable
        public FormWithPayrollSalaryDetails(DataTable data)
        {
            InitializeComponent();
            _data = data; // Store the DataTable
        }
        private void FormWithPayrollSalaryDetails_Load(object sender, EventArgs e)
        {
            // Bind the DataTable to the grid
            radGridView1.DataSource = _data;

            // Optional: Auto-size columns to fit the data
            radGridView1.AutoSizeColumnsMode = GridViewAutoSizeColumnsMode.Fill;
            radGridView1.AutoGenerateColumns = true;
            radGridView1.BestFitColumns();
        }

        private void btnExportToExcel_Click(object sender, EventArgs e)
        {

            try
            {
                // Show a save file dialog to choose the export location
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Files (*.xlsx)|*.xlsx";
                saveFileDialog.FileName = "SalaryDetailsData.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Export the RadGridView data to the selected file
                    ExportToExcel(saveFileDialog.FileName, radGridView1);

                    MessageBox.Show("Data exported to Excel successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while exporting to Excel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void ExportToExcel(string filePath, RadGridView gridView)
        {
            // Create a new Excel workbook
            using (FileStream stream = new FileStream(filePath, FileMode.Create))
            {
                using (IWorkbookExporter workbook = SpreadExporter.CreateWorkbookExporter(SpreadDocumentFormat.Xlsx, stream))
                {
                    // Add a worksheet to the workbook
                    using (IWorksheetExporter worksheet = workbook.CreateWorksheetExporter("Sheet1"))
                    {
                        // Export column headers
                        using (IRowExporter row = worksheet.CreateRowExporter())
                        {
                            foreach (GridViewColumn column in gridView.Columns)
                            {
                                using (ICellExporter cell = row.CreateCellExporter())
                                {
                                    cell.SetValue(column.HeaderText);
                                }
                            }
                        }

                        // Export data rows
                        foreach (GridViewRowInfo rowInfo in gridView.Rows)
                        {
                            using (IRowExporter row = worksheet.CreateRowExporter())
                            {
                                foreach (GridViewColumn column in gridView.Columns)
                                {
                                    using (ICellExporter cell = row.CreateCellExporter())
                                    {
                                        var cellValue = rowInfo.Cells[column.Name].Value;
                                        cell.SetValue(cellValue?.ToString());
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }





    }
}

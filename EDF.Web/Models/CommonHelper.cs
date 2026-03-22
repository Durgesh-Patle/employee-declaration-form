using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Configuration;
using Newtonsoft.Json;
using DocumentFormat.OpenXml.Packaging;
using iTextSharp.text.pdf;
using iTextSharp.text.exceptions;
using EDF.Web.DataAccessLayer;

namespace EDF.Web.Models
{
    public class Helper
    {
        public static DataTable GetDataTableFromExcel(string path, bool hasHeader = true)
        {
            using (var pck = new OfficeOpenXml.ExcelPackage())
            {
                using (var stream = File.OpenRead(path))
                {
                    pck.Load(stream);
                }
                var ws = pck.Workbook.Worksheets.First();
                DataTable tbl = new DataTable();
                foreach (var firstRowCell in ws.Cells[1, 1, 1, ws.Dimension.End.Column])
                {
                    tbl.Columns.Add(hasHeader ? firstRowCell.Text : string.Format("Column {0}", firstRowCell.Start.Column));
                }
                var startRow = hasHeader ? 2 : 1;
                for (int rowNum = startRow; rowNum <= ws.Dimension.End.Row; rowNum++)
                {
                    var wsRow = ws.Cells[rowNum, 1, rowNum, ws.Dimension.End.Column];
                    DataRow row = tbl.Rows.Add();
                    foreach (var cell in wsRow)
                    {
                        row[cell.Start.Column - 1] = cell.Text;
                    }
                }
                return tbl;
            }
        }


        //public static void write_log(string message)
        //{
        //    string ErrorLogDir = ConfigurationManager.AppSettings.Get("ErrorLogFile");
        //    if (!Directory.Exists(ErrorLogDir))
        //        Directory.CreateDirectory(ErrorLogDir);

        //    ErrorLogDir += "\\ams_Error_Log_" + ".txt";

        //    using (StreamWriter sw = new StreamWriter(ErrorLogDir, true))
        //    {
        //        sw.WriteLine(DateTime.Now.ToString("dd-MMM-yy HH:mm:ss") + "\t" + message);
        //    }
        //}

        // Check if a PDF file is password-protected using iTextSharp
        public static bool IsPdfPasswordProtected(Stream fileStream)
        {
            try
            {
                PdfReader pdfReader = new PdfReader(fileStream);
                return pdfReader.IsEncrypted();
            }
            catch (BadPasswordException ex)
            {
                CommonHelper.write_log("Error in IsPdfPasswordProtected(): " + ex.Message);
                return true; // PDF is password-protected
            }
            catch (Exception ex)
            {
                CommonHelper.write_log("Other Error in IsPdfPasswordProtected(): " + ex.Message);
                return false; // Other errors (e.g., not a PDF file)
            }
        }

        // Check if a DOCX file is password-protected




        public static bool IsDocxPasswordProtected(Stream fileStream)
        {
            try
            {
                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(fileStream, false))
                {
                    return false; // DOCX opened successfully, so it's not password-protected
                }
            }
            catch (OpenXmlPackageException ex)
            {
                CommonHelper.write_log("Error in IsDocxPasswordProtected(): " + ex.Message);
                return true;
            }
            catch (Exception ex)
            {
                CommonHelper.write_log("Error in IsDocxPasswordProtected(): " + ex.Message);
                return true; // Other errors (e.g., not a DOCX file)
            }
        }

        // Check if a DOC file is password-protected
        public static bool IsDocPasswordProtected(Stream fileStream)
        {
            try
            {
                byte[] buffer = new byte[512];
                fileStream.Read(buffer, 0, buffer.Length);

                if (buffer[11] == 0x13 || buffer[11] == 0xF)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                CommonHelper.write_log("Error in IsDocPasswordProtected(): " + ex.Message);
                return false;
            }
            return false;
        }

        public static bool IsFilePasswordProtected(Stream fileStream, string fileExtension)
        {
            fileStream.Position = 0;

            if (fileExtension.Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                return IsPdfPasswordProtected(fileStream);
            }

            if (fileExtension.Equals(".docx", StringComparison.OrdinalIgnoreCase))
            {
                return IsDocxPasswordProtected(fileStream);
            }
            else if (fileExtension.Equals(".doc", StringComparison.OrdinalIgnoreCase))
            {
                return IsDocPasswordProtected(fileStream);
            }
            return false;
        }


    }

    public class UserManager
    {
        public static LoginModelDetails User
        {
            get
            {
                return JsonConvert.DeserializeObject<LoginModelDetails>(Convert.ToString(HttpContext.Current.Session["UserDetails"]));
            }
        }
    }
}
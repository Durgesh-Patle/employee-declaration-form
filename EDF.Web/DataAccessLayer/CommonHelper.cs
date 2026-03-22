using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;

namespace EDF.Web.DataAccessLayer
{
    //public class CommonHelper
    //{

    //}

    public class ExceptionLogging
    {
        public static void LogException(Exception ex)
        {
            CommonHelper.write_log("error :" + ex.Message);
        }
        public static void LogException(string msg, Exception ex)
        {
            CommonHelper.write_log(msg + " |" + ex.Message);
        }
    }

    public class CommonHelper
    {
        public static string GetConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["mycon"].ToString();
            }
        }

        public static string GetConnectionStringENF
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["myconn"].ToString();
            }
        }

        public static void write_log(string message)
        {
            try
            {
                string ErrorLogDir = ConfigurationManager.AppSettings["Error_log"].ToString();
                if (!Directory.Exists(ErrorLogDir))
                    Directory.CreateDirectory(ErrorLogDir);

                ErrorLogDir += "\\edf_error_log" + DateTime.Now.ToString("dd-MMM-yyyy") + ".txt";

                using (StreamWriter sw = new StreamWriter(ErrorLogDir, true))
                {
                    sw.WriteLine(DateTime.Now.ToString("dd-MMM-yy HH:mm:ss") + "\t" + message);
                }
            }
            catch (Exception exx)
            {


            }
        }
    }

}
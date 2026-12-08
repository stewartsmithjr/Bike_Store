using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Bike_Store
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Show and log any error a screen doesn't catch.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) =>
                HandleUnexpectedError(e.Exception, "An unexpected error occurred.");
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
                HandleUnexpectedError(e.ExceptionObject as Exception,
                    "An unexpected error occurred and the application must close.");

            AppDomain.CurrentDomain.SetData("DataDirectory", System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..")));
           
            Application.Run(new Login_Form());
            // Application.Run(new Invoice());
        }

        private static void HandleUnexpectedError(Exception ex, string userMessage)
        {
            if (ex == null)
                return;

            ErrorLog.LogError(ex, FindSourceInThisApp(ex));
            MessageBox.Show(
                userMessage + Environment.NewLine + Environment.NewLine + ex.GetBaseException().Message,
                "|| Unexpected Error ||",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        // Log our method that failed, not the .NET method underneath it.
        private static string FindSourceInThisApp(Exception ex)
        {
            Assembly thisApp = typeof(Program).Assembly;
            foreach (StackFrame frame in new StackTrace(ex).GetFrames() ?? new StackFrame[0])
            {
                MethodBase method = frame.GetMethod();
                if (method?.DeclaringType != null && method.DeclaringType.Assembly == thisApp)
                    return method.DeclaringType.Name + "." + method.Name;
            }
            return "Unhandled";
        }
    }
}

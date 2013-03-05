using System;
using System.Windows.Forms;
using System.IO;
using Microsoft.VisualBasic.ApplicationServices;
using System.Net.NetworkInformation;
using HLN.Classes;
using HLN.Forms;
using HLN.DatabaseConnectors;


namespace HLN
{
    static class Program
    {       
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {            
            /*try
            {*/
                //Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                //Get application path
                Common.AppPath = System.Windows.Forms.Application.StartupPath;
                //Load user configuration
                Common.configuration = new Configuration();
                //Load system configuration
                Common.SystemConfiguration = new SystemConfiguration();
                Common.SystemConfiguration.Load();
                Common.ServerDomain = Common.SystemConfiguration.ServerDomain;
                //Check data path
                if (!CheckDataPath()) return;

                Common.CurrentUser = FormLogin.Show();
                if (Common.CurrentUser == null) return;

                // Check current user's data path
                CheckUserDataPath();
                //initialize data connector
                Common.DataConnector = new XmlConnector();               
                //start main UI
                App myApp = new App();
                myApp.Run(args);                
                //save data
                Common.DataConnector.SaveWordData();
            /*}
            catch (Exception ex)
            {                
                Utils.LogException(ex);
                throw ex;
            }*/
        }        
         
        public static bool CheckDataPath()
        {            
            if (Common.SystemConfiguration.DataPath == "")
            {
                DialogResult result = FormDirectoryChoice.Show("Hãy chọn thư mục sẽ lưu dữ liệu của bạn", buttonOK: true, buttonCancel: true);
                if (result == DialogResult.OK)
                {
                    Common.SystemConfiguration.DataPath = FormDirectoryChoice.ChosenPath;
                    Common.SystemConfiguration.Save();
                }
                else
                {
                    return false;
                }
            }
            Common.DataPath = Common.SystemConfiguration.DataPath;            
            return true;
        }

        public static void CheckUserDataPath()
        {
            Common.UserDataPath = Path.Combine(Common.DataPath, Common.CurrentUser.DataPath);
            if (!Directory.Exists(Common.UserDataPath))
            {
                Directory.CreateDirectory(Common.UserDataPath);
            }
            Common.LiveDataPath = Path.Combine(Common.UserDataPath, "LiveData");
            if (!Directory.Exists(Common.LiveDataPath))
            {
                Directory.CreateDirectory(Common.LiveDataPath);
            }            
        }

        /// <summary>
        /// We inherit from the VB.NET WindowsFormApplicationBase class, which has the 
        /// single-instance functionality.
        /// </summary>
        class App : WindowsFormsApplicationBase
        {
            public App()
            {
                // Make this a single-instance application
                this.IsSingleInstance = true;
                this.EnableVisualStyles = true;                

                // There are some other things available in the VB application model, for
                // instance the shutdown style:
                this.ShutdownStyle = Microsoft.VisualBasic.ApplicationServices.ShutdownMode.AfterMainFormCloses;

                // Add StartupNextInstance handler
                this.StartupNextInstance += new StartupNextInstanceEventHandler(this.SIApp_StartupNextInstance);
            }

            /// <summary>
            /// We are responsible for creating the application's main form in this override.
            /// </summary>
            protected override void OnCreateMainForm()
            {
                // Create an instance of the main form and set it in the application; 
                // but don't try to run it.
                this.MainForm = new MainForm();
                Common.theMainForm = (MainForm)this.MainForm;

                // We want to pass along the command-line arguments to this first instance

                // Allocate room in our string array
                //((MainForm)this.MainForm).Args = new string[this.CommandLineArgs.Count];

                // And copy the arguments over to our form
                //this.CommandLineArgs.CopyTo(((MainForm)this.MainForm).Args, 0);
            }

            /// <summary>
            /// This is called for additional instances. The application model will call this 
            /// function, and terminate the additional instance when this returns.
            /// </summary>
            /// <param name="eventArgs"></param>
            protected void SIApp_StartupNextInstance(object sender,
                StartupNextInstanceEventArgs eventArgs)
            {
                // Copy the arguments to a string array
                string[] args = new string[eventArgs.CommandLine.Count];
                eventArgs.CommandLine.CopyTo(args, 0);

                // Create an argument array for the Invoke method
                object[] parameters = new object[2];
                parameters[0] = this.MainForm;
                parameters[1] = args;

                // Need to use invoke to b/c this is being called from another thread.
               // this.MainForm.Invoke(new MainForm.ProcessParametersDelegate(
                    //((MainForm)this.MainForm).ProcessParameters),
                    //parameters);
            }
        }
    }
    
}
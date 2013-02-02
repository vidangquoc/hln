using System;
using System.Windows.Forms;
using HLN.Classes;
using HLN.Forms;
using System.Net.NetworkInformation;
using System.Drawing;


namespace HLN
{
    public partial class MainForm : Form
    {
        NetworkAvailabilityChangedEventHandler networkChangeHandler = null;
        FormWall tipForm = null;
        private static int WM_QUERYENDSESSION = 0x11;
        private static bool systemShutdown = false;

        public MainForm()
        {           
            Common.theMainForm = this;
            Common.configuration = Common.configuration.Load();        
            InitializeComponent();
            this.Initialize();
        }       

        private void Initialize()
        {
            this.ucWordEdit.Initialize();
            this.ucReviewWord.Initialize();                
            this.CheckNetworkAvailability();        
        }

        private void CheckNetworkAvailability() 
        {
            //event handler for network availability changes
            networkChangeHandler = new NetworkAvailabilityChangedEventHandler(NetworkChange_NetworkAvailabilityChanged);
            NetworkChange.NetworkAvailabilityChanged += networkChangeHandler;
            //Check if network connection is available
            Common.NetworkAvailable = NetworkInterface.GetIsNetworkAvailable();            
        }

        private void NetworkChange_NetworkAvailabilityChanged(object sender, NetworkAvailabilityEventArgs e)
        {
            Common.NetworkAvailable = e.IsAvailable;            
        }                

        private void newWord_Enter(object sender, EventArgs e)
        {
            this.ucWordEdit.Initialize();
        }

        private void reviewWord_Enter(object sender, EventArgs e)
        {
            this.ucReviewWord.LoadCategories();
            this.ucReviewWord.ExcludeDeletedWords();
        }

        private void searchWord_Enter(object sender, EventArgs e)
        {
            this.ucSearchWord.Initialize();
        }

        private void categoryList_Enter(object sender, EventArgs e)
        {            
            this.ucCategoryList.Initialize();
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            if(FormWindowState.Minimized == WindowState)
            {
                ucReviewWord.ParentFormMinimized();        
            }
            else
            {
                ucReviewWord.ParentFormUnMinimized();
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.WindowsShutDown)
            {                
                Common.DataConnector.SaveWordData();
            }
            else
            {
                this.Hide();
                e.Cancel = true; // this cancels the close event.
            }
        }        

        private void notifyIcon_DoubleClick(object sender, EventArgs e)
        {
            this.Show();
        }

        private void contextMenuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {            
            if (e.ClickedItem.Name == "exit")
            {
                this.ucReviewWord.ParentFormClosing();
                NetworkChange.NetworkAvailabilityChanged -= networkChangeHandler;
                //save data
                Common.DataConnector.SaveWordData();                
                this.Dispose();
            }
            else if (e.ClickedItem.Name == "wall")
            {
                if (this.tipForm == null || this.tipForm.IsDisposed)
                {
                    this.tipForm = new FormWall();
                }
                this.tipForm.Show();
            }
            else if (e.ClickedItem.Name == "main")
            {
                this.Show();
            }
        }        
    }
}
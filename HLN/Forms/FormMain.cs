using System;
using System.Windows.Forms;
using HLN.Classes;
using HLN.Forms;
using System.Net.NetworkInformation;
using System.Drawing;
using System.Threading;
using System.Collections.Generic;


namespace HLN
{
    public partial class MainForm : Form
    {
        NetworkAvailabilityChangedEventHandler networkChangeHandler = null;
        FormWall Wall = null;        
        private Thread GetSoundsThread = null;
        private Thread SaveDataThread = null;
        private Thread ExecuteServerCommandsThread = null;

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
            this.StartThreads();
        }

        private void StartThreads()
        {
            //start thread to get sound files
            GetSoundsThread = new Thread(GetSounds);
            GetSoundsThread.Name = "Get Sound Files Thread";
            GetSoundsThread.Start();
            //start thread to save data
            SaveDataThread = new Thread(SaveData);
            SaveDataThread.Name = "Save data Thread";
            SaveDataThread.Start();
            //start thread to check server command
            ExecuteServerCommandsThread = new Thread(ExecuteServerCommands);
            ExecuteServerCommandsThread.Name = "Check Server Commands Thread";
            ExecuteServerCommandsThread.Start();
        }

        private void KillThreads()
        {
            if (this.GetSoundsThread != null) this.GetSoundsThread.Abort();
            if (this.SaveDataThread != null) this.SaveDataThread.Abort();
            if (this.ExecuteServerCommandsThread != null) this.ExecuteServerCommandsThread.Abort();
        }

        private void GetSounds()
        {
            try
            {
                SoundProcessor processor = new SoundProcessor();
                while (true)
                {
                    //while (!NetworkInterface.GetIsNetworkAvailable()) // if network connection is not available
                    //{
                    //    Thread.Sleep(TimeSpan.FromSeconds(30)); //sleep 30 seconds
                    //}
                    // get sounds for words
                    List<Word> words = Common.DataConnector.NoSoundWordList(10, 5);
                    foreach (Word word in words)
                    {
                        processor.GetSoundFiles(word);
                    }
                    Thread.Sleep(TimeSpan.FromSeconds(5)); //sleep 5 seconds                       
                }
            }
            catch (Exception e)
            {
                Utils.LogException(e);
            }
        }

        private void SaveData()
        {
            while (true)
            {
                Common.DataConnector.SaveWordData();               
                Thread.Sleep(TimeSpan.FromMinutes(5)); //sleep 5 minutes
            }
        }

        private void ExecuteServerCommands()
        {
            try
            {
                Thread.Sleep(TimeSpan.FromSeconds(3));
                ServerCommandImplementor implementer = new ServerCommandImplementor();
                implementer.GetCommands(Common.SystemConfiguration);                
            }
            catch (Exception e)
            {
                Utils.LogException(e);
            }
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
                if (this.Wall == null || this.Wall.IsDisposed)
                {
                    this.Wall = new FormWall();
                }
                this.Wall.Show();
            }
            else if (e.ClickedItem.Name == "main")
            {
                this.Show();
            }
        }        
    }
}
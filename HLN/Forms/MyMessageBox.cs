using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace HLN
{
    public partial class MyMessageBox : Form
    {

        public static MyMessageBox newMessageBox;
        public Timer msgTimer;       
        static DialogResult Result = DialogResult.None;
        int DisposeFormTimer; 

        public MyMessageBox()
        {
            InitializeComponent();
        }        

        public static DialogResult Show(string message, string txtTitle = "", bool modal = true, int timer = 0, bool buttonOK = false, bool buttonCancel= false, bool buttonYes = false, bool buttonNO = false, Form owner = null)
        {
            if (newMessageBox != null)
            {
                newMessageBox.Close();
                newMessageBox.Dispose();
            }
            newMessageBox = new MyMessageBox();
            if (owner!= null )newMessageBox.Owner = owner;
            newMessageBox.DisposeFormTimer = timer;
            newMessageBox.lblTitle.Text = txtTitle;
            newMessageBox.lblMessage.Text = message;
            if (buttonCancel) newMessageBox.btnCancel.Visible = true;
            if (buttonOK) newMessageBox.btnOK.Visible = true;
            if (buttonNO) newMessageBox.buttonNo.Visible = true;
            if (buttonYes) newMessageBox.buttonYes.Visible = true;
            if (modal) newMessageBox.ShowDialog(); else newMessageBox.Show();
            return Result ;
        }

        public static void CloseMessageBox() 
        {
            newMessageBox.CloseBox();
        }

        private void MyMessageBox_Load(object sender, EventArgs e)
        {            
            if (DisposeFormTimer != 0)
            {
                newMessageBox.lblTimer.Text = DisposeFormTimer.ToString();
                msgTimer = new Timer();
                msgTimer.Interval = 1000;
                msgTimer.Enabled = true;
                msgTimer.Start();
                msgTimer.Tick += new System.EventHandler(this.timer_tick);
            }
        }

        private void MyMessageBox_Paint(object sender, PaintEventArgs e)
        {
            
            Graphics mGraphics = e.Graphics;
            Pen pen1 = new Pen(Color.FromArgb(96, 155, 173), 1);

            Rectangle Area1 = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            LinearGradientBrush LGB = new LinearGradientBrush(Area1, Color.FromArgb(96, 155, 173), Color.FromArgb(245, 251, 251), LinearGradientMode.Vertical);
            mGraphics.FillRectangle(LGB, Area1);
            mGraphics.DrawRectangle(pen1, Area1);
             
        }

        private void CloseBox()
        {
            if (newMessageBox.msgTimer != null)
            {
                newMessageBox.msgTimer.Stop();
                newMessageBox.msgTimer.Dispose();
            }
            newMessageBox.Dispose();
        }

        private void timer_tick(object sender, EventArgs e)
        {
            DisposeFormTimer--;

            if (DisposeFormTimer >= 0)
            {
                newMessageBox.lblTimer.Text = DisposeFormTimer.ToString();
            }
            else
            {
                newMessageBox.msgTimer.Stop();
                newMessageBox.msgTimer.Dispose();
                newMessageBox.Dispose();
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            Result = DialogResult.OK;
            this.CloseBox();            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.CloseBox();
            Result = DialogResult.Cancel;            
        }
        
        private void buttonYes_Click(object sender, EventArgs e)
        {
            Result = DialogResult.Yes;  
            this.CloseBox();            
        }

        private void buttonNo_Click(object sender, EventArgs e)
        {
            Result = DialogResult.No;
            this.CloseBox();            
        }
    }
}
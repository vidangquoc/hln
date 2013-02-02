using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HLN.Classes;

namespace HLN.Forms
{
    public delegate void WallConfigurationChangeCallBack();
    
    public partial class FormWallConfig : Form
    {
        private WallConfigurationChangeCallBack ChangeCallBack = null;
        private Graphics Graphics = null;
        private SolidBrush TextBrush = null;
        private SolidBrush ShadowBrush = null;

        private Configuration Config = new Configuration();

        public FormWallConfig(WallConfigurationChangeCallBack changeCallBack = null, FormWall owner = null)
        {
            InitializeComponent();
            this.Owner = owner;
            this.ChangeCallBack = changeCallBack;
            this.Graphics = this.panelShowWord.CreateGraphics();
            this.TextBrush = new SolidBrush(Color.FromArgb(this.Config.WallForeColor));
            this.Config = this.Config.Load();
            this.SetValues();            
        }        

        private void SetValues() 
        {
            foreach (object item in comboBoxPauseTime.Items)
            {
                if (this.Config.WallPauseTime == Convert.ToDouble(item.ToString()))
                {
                    comboBoxPauseTime.SelectedItem = item;
                }
            }            
            foreach (object item in comboBoxFontSize.Items)
            {
                if (this.Config.WallFontSize == Convert.ToInt32(item.ToString()))
                {
                    comboBoxFontSize.SelectedItem = item;
                }
            }                        
            foreach (object item in comboBoxWordNum.Items)
            {
                if (this.Config.WallMaxNumberOfWords == Convert.ToInt32(item.ToString()))
                {
                    comboBoxWordNum.SelectedItem = item;
                }
            }
            this.TextBrush = new SolidBrush(Color.FromArgb(this.Config.WallForeColor));            
            this.radioButtonTextStyleFlat.Checked = this.Config.WallDisplayType == 0 ? true : false;
            this.radioButtonTextStyleFloat.Checked = this.Config.WallDisplayType == 1 ? true : false;
            this.checkBoxAutoRead.Checked = this.Config.WallAutoRead;
        }

        private void buttonSaveConfig_Click(object sender, EventArgs e)
        {           
            this.Config.WallPauseTime = Convert.ToDouble(comboBoxPauseTime.SelectedItem);
            this.Config.WallFontSize = Convert.ToInt32(comboBoxFontSize.SelectedItem);            
            this.Config.WallForeColor = this.TextBrush.Color.ToArgb();
            this.Config.WallMaxNumberOfWords = Convert.ToInt32(comboBoxWordNum.SelectedItem);
            this.Config.WallAutoRead = checkBoxAutoRead.Checked;
            this.Config.Save();
            Common.configuration = this.Config;
            //apply changes
            if (this.ChangeCallBack != null) this.ChangeCallBack();
            this.Close();
        }

        private void buttonForeColor_Click(object sender, EventArgs e)
        {
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {                                
                this.TextBrush = new SolidBrush(colorDialog.Color);
                this.DrawText();
            }
        }        

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonRestoreDefault_Click(object sender, EventArgs e)
        {
            if (MyMessageBox.Show("Hủy cài đặt hiện tại và khôi phục cài đặt mặc định?", buttonYes:true, buttonNO: true) == DialogResult.Yes)
            {
                this.Config.RestoreWallDefaults(); //restore defauts
                this.Config.Save();
                Common.configuration = this.Config; //apply changes                
                if (this.ChangeCallBack != null) this.ChangeCallBack();
                this.Close();
            }
        }

        private void comboBoxFontSize_SelectedIndexChanged(object sender, EventArgs e)
        {     
            this.Config.WallFontSize = Convert.ToInt32(comboBoxFontSize.SelectedItem);             
            this.DrawText();
        }

        private void DrawText()
        {
            string text = "I love you";    
            Font font = Utils.ChangeFontSize(this.Font,this.Config.WallFontSize);
            //calculate form size
            SizeF size = this.Graphics.MeasureString(text, font);
            //clear graphic interface    
            this.Graphics.Clear(this.panelShowWord.BackColor);                   
            int x = Convert.ToInt32((this.panelShowWord.Width - size.Width) / 2);
            int y = Convert.ToInt32((this.panelShowWord.Height - size.Height) / 2);            
            this.ShadowBrush = new SolidBrush(Color.FromArgb(this.Config.WallShadowColor));
            Utils.Draw3DText(this.Graphics, this.ShadowBrush, this.TextBrush, font, text, x, y, this.Config.WallDisplayType);           
        }             

        protected override void OnPaint(PaintEventArgs e)
        {
            this.DrawText();
        }

        private void radioButtonTextStyleFloat_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonTextStyleFloat.Checked == true) 
            {
                this.Config.WallDisplayType = 1;                
                this.buttonTextShadowColor.Enabled = true;
                this.DrawText();
            }
        }

        private void radioButtonTextStyleFlat_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonTextStyleFlat.Checked == true)
            {
                this.Config.WallDisplayType = 0;                
                this.buttonTextShadowColor.Enabled = false;
                this.DrawText();
            }
        }        

        private void buttonTextShadowColor_Click(object sender, EventArgs e)
        {
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                this.Config.WallShadowColor = colorDialog.Color.ToArgb();               
            }
            this.DrawText();
        }
        
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HLN.Classes;

namespace HLN
{
    public delegate void ConfigurationChangeCallBack();

    public partial class ConfigForm : Form
    {
        private ConfigurationChangeCallBack ChangeCallBack = null;

        private Graphics graphics = null;
        private SolidBrush textBrush = null;
        private SolidBrush shadowBrush = null;                                            

        private Configuration Config = new Configuration();

        public ConfigForm(ConfigurationChangeCallBack changeCallBack = null)
        {
            InitializeComponent();
            this.Owner = Common.theMainForm;
            this.ChangeCallBack = changeCallBack;
            this.graphics = this.panelShowWord.CreateGraphics();
            this.textBrush = new SolidBrush(Color.FromArgb(this.Config.WordPlayingForeColor));
            this.Config = this.Config.Load();
            this.SetValues();          
        }

        private void SetValues() 
        {
            foreach (object item in comboBoxPauseTime.Items)
            {
                if (this.Config.WordPlayingPauseTime == Convert.ToDouble(item.ToString()))
                {
                    comboBoxPauseTime.SelectedItem = item;
                }
            }            
            foreach (object item in comboBoxFontSize.Items)
            {
                if (this.Config.WordPlayingFontSize == Convert.ToInt32(item.ToString()))
                {
                    comboBoxFontSize.SelectedItem = item;
                }
            }                        
            foreach (object item in comboBoxWordNum.Items)
            {
                if (this.Config.WordPlayingMaxNumberOfWords == Convert.ToInt32(item.ToString()))
                {
                    comboBoxWordNum.SelectedItem = item;
                }
            }

            this.textBrush = new SolidBrush(Color.FromArgb(this.Config.WordPlayingForeColor));            
            this.radioButtonTextStyleFlat.Checked = this.Config.WordPlayingType == 0 ? true : false;
            this.radioButtonTextStyleFloat.Checked = this.Config.WordPlayingType == 1 ? true : false;
            this.checkBoxEffect.Checked = this.Config.WordPlayingEffect;            
        }

        private void buttonSaveConfig_Click(object sender, EventArgs e)
        {           
            this.Config.WordPlayingPauseTime = Convert.ToDouble(comboBoxPauseTime.SelectedItem);
            this.Config.WordPlayingFontSize = Convert.ToInt32(comboBoxFontSize.SelectedItem);            
            this.Config.WordPlayingForeColor = this.textBrush.Color.ToArgb();
            this.Config.WordPlayingMaxNumberOfWords = Convert.ToInt32(comboBoxWordNum.SelectedItem);                 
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
                this.textBrush = new SolidBrush(colorDialog.Color);
                this.DrawText();
            }
        }

        private void buttonBackColor_Click(object sender, EventArgs e)
        {
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {                
                this.Config.WordPlayingBackColor = colorDialog.Color.ToArgb();                
            }
            this.DrawText();
        }   

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonRestoreDefault_Click(object sender, EventArgs e)
        {
            if (MyMessageBox.Show("Hủy cài đặt hiện tại và khôi phục cài đặt mặc định?", buttonYes:true, buttonNO: true) == DialogResult.Yes)
            {
                //apply changes
                this.Config = new Configuration();
                this.Config.Save();
                Common.configuration = this.Config;
                //refresh form
                this.SetValues();
                this.DrawText();
                if (this.ChangeCallBack != null) this.ChangeCallBack();
            }
        }

        private void comboBoxFontSize_SelectedIndexChanged(object sender, EventArgs e)
        {     
            this.Config.WordPlayingFontSize = Convert.ToInt32(comboBoxFontSize.SelectedItem);             
            this.DrawText();
        }

        private void DrawText()
        {
            string text = "I love you";    
            Font font = Utils.ChangeFontSize(this.Font,this.Config.WordPlayingFontSize);
            //calculate form size
            SizeF size = graphics.MeasureString(text, font);
            //clear graphic interface           
            graphics.Clear(Color.FromArgb(this.Config.WordPlayingBackColor));            
            int x = Convert.ToInt32((this.panelShowWord.Width - size.Width) / 2);
            int y = Convert.ToInt32((this.panelShowWord.Height - size.Height) / 2);            
            shadowBrush = new SolidBrush(Color.FromArgb(this.Config.WordPlayingShadowColor));
            Utils.Draw3DText(graphics, shadowBrush, this.textBrush, font, text, x, y, this.Config.WordPlayingType, this.Config.WordPlayingEffect, this.Config.WordPlayingEffectColor, this.Config.WordPlayingBackColor);           
        }             

        protected override void OnPaint(PaintEventArgs e)
        {
            this.DrawText();
        }

        private void radioButtonTextStyleFloat_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonTextStyleFloat.Checked == true) 
            {
                this.Config.WordPlayingType = 1;
                this.checkBoxEffect.Enabled = true;                
                this.buttonEffectCenterColor.Enabled = this.checkBoxEffect.Checked;
                this.buttonTextShadowColor.Enabled = true;
                this.DrawText();
            }
        }

        private void radioButtonTextStyleFlat_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonTextStyleFlat.Checked == true)
            {
                this.Config.WordPlayingType = 0;
                this.checkBoxEffect.Enabled = false;
                this.buttonEffectCenterColor.Enabled = false;
                this.buttonTextShadowColor.Enabled = false;
                this.DrawText();
            }
        }

        private void buttonEffectCenterColor_Click(object sender, EventArgs e)
        {
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                this.Config.WordPlayingEffectColor = colorDialog.Color.ToArgb();               
            }
            this.DrawText();
        }

        private void buttonTextShadowColor_Click(object sender, EventArgs e)
        {
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                this.Config.WordPlayingShadowColor = colorDialog.Color.ToArgb();               
            }
            this.DrawText();
        }

        private void checkBoxEffect_CheckedChanged(object sender, EventArgs e)
        {           
            this.Config.WordPlayingEffect = checkBoxEffect.Checked;
            this.buttonEffectCenterColor.Enabled = checkBoxEffect.Checked;
            this.DrawText();       
        }
    }
}

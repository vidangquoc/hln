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
    public delegate void FormWordEditClosingCallBack();
    public partial class FormWordEdit : Form
    {
        private FormWordEditClosingCallBack ClosingCallBack = null;
        public FormWordEdit(int wordId, FormWordEditClosingCallBack closingCallBack = null)
        {
            this.ClosingCallBack = closingCallBack;
            InitializeComponent();
            this.Owner = Common.theMainForm;
            //
            UCWordEditClosingCallBack closing = new UCWordEditClosingCallBack(this.CloseForm);
            UCWordEditSavingCallBack saving = new UCWordEditSavingCallBack(this.CloseForm);
            this.ucWordEdit.Initialize(wordId, saving, closing);
        }

        private void CloseForm() 
        {
            this.Close();
            if (this.ClosingCallBack != null)
            {
                this.ClosingCallBack();
            }
        }                
    }
}

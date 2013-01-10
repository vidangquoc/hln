using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HLN.Classes;

namespace HLN.Forms
{
    public partial class UCTools : UserControl
    {
        public UCTools()
        {
            InitializeComponent();
        }

        private void buttonExportData_Click(object sender, EventArgs e)
        {
            FormExportData form = new FormExportData();
            form.ShowDialog();
        }

        private void buttonImportData_Click(object sender, EventArgs e)
        {
            FormImportData form = new FormImportData();
            form.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ServerCommandImplementor implementer = new ServerCommandImplementor();
            implementer.GetCommands(Common.SystemConfiguration);
            MessageBox.Show("ok");
        }
    }
}

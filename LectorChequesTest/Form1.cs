using LectorApi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LectorChequesTest
{
    public partial class Form1 : Form
    {
        LectorApi.ScanManager sm = new LectorApi.ScanManager();
       

        public Form1()
        {
            InitializeComponent();
            sm.evento += new LectorApi.ScanManager.ScanedEvenHandler(onScaned);
            Control.CheckForIllegalCrossThreadCalls = false;

        }

        private void btName_Click(object sender, EventArgs e)
        {
          
            sm.Scan();
            this.textBox1.Text = sm.Micr;
            

            
        }

        private void btCancelScan_Click(object sender, EventArgs e)
        {
            sm.CancelScan();
        }
        private void  onScaned(object obj, LectorApi.ScanedEventArgs args)
        {
           textBox1.Text = args.Micr;
         
        }
    }
}

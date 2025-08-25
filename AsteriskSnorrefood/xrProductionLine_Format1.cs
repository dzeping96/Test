using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace AsteriskSnorreFood
{
    public partial class xrProductionLine_Format1 : DevExpress.XtraReports.UI.XtraReport
    {
        public xrProductionLine_Format1()
        {
            InitializeComponent();
        }

        private void xrPictureBox1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            XRPictureBox pb = (XRPictureBox)sender; 
            bool show = Convert.ToBoolean(GetCurrentColumnValue("HalalLogo")); 
            pb.Visible = show;
        }

        private void xrLabel18_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            XRLabel lbl = (XRLabel)sender;
            bool show = Convert.ToBoolean(GetCurrentColumnValue("HalalLogo"));
            lbl.Visible = show;
        }
         
    }
}

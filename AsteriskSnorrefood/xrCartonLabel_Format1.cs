using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace AsteriskSnorreFood
{
    public partial class xrCartonLabel_Format1 : DevExpress.XtraReports.UI.XtraReport
    {
        public xrCartonLabel_Format1()
        {
            InitializeComponent();
        }

        private void xrPictureBox1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            XRPictureBox pb = (XRPictureBox)sender;
            bool show = Convert.ToBoolean(GetCurrentColumnValue("HalalLogo"));
            pb.Visible = show;
        }

        private void xrLabel4_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            XRLabel lbl = (XRLabel)sender;
            bool show = Convert.ToBoolean(GetCurrentColumnValue("HalalLogo"));
            lbl.Visible = show;
        }

        private void xrLabel10_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            XRLabel lbl = (XRLabel)sender;
            string itemMode = Convert.ToString(GetCurrentColumnValue("ItemMode"));
            lbl.Visible = itemMode.Equals("Weight");
        }

        private void xrLabel9_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            XRLabel lbl = (XRLabel)sender;
            string  itemMode = Convert.ToString(GetCurrentColumnValue("ItemMode"));
            lbl.Visible = itemMode.Equals("Weight");  
        }

        private void xrLabel11_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            XRLabel lbl = (XRLabel)sender;
            string itemMode = Convert.ToString(GetCurrentColumnValue("ItemMode"));
            lbl.Visible = itemMode.Equals("Weight");
        }

        private void xrLabel22_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            XRLabel lbl = (XRLabel)sender;
            bool show = Convert.ToBoolean(GetCurrentColumnValue("ShowCartonNo"));
            lbl.Visible = show;
        }

        private void xrLabel23_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            XRLabel lbl = (XRLabel)sender;
            bool show = Convert.ToBoolean(GetCurrentColumnValue("ShowCartonNo"));
            lbl.Visible = show;
        }

        private void xrLabel24_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            XRLabel lbl = (XRLabel)sender;
            bool show = Convert.ToBoolean(GetCurrentColumnValue("ShowCartonNo"));
            lbl.Visible = show;
        }

        private void xrLabel2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            XRLabel lbl = (XRLabel)sender;
            bool show = Convert.ToBoolean(GetCurrentColumnValue("ShowBalance"));
            lbl.Visible = show;
        }
    }
}

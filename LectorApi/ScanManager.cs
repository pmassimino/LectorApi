using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.epson.bank.driver;
using System.Runtime.InteropServices;

namespace LectorApi
{
    [InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
    public interface IwwScanedEvents
    {
        void ScanedEvenHandler(Object sender, ScanedEventArgs e);
    }

    [ComSourceInterfaces(typeof(IwwScanedEvents))]
    public class ScanManager
    {
        public System.Drawing.Image imageFront { get; set; }
        public System.Drawing.Image imageBack { get; set; }
        public string imagenameFront { get; set; }
        public string imagenameBack { get; set; }
        private ApiUsage m_objApi;
        private int m_iStartTransactionNumber;
        private System.DateTime m_dtStartTime;
        private Properties m_objConfig = null;
        public string path { get ; set; } = "c:/tmp/"; 
        public  string Micr { get; set; }
        public string Text { get; set; }
        public string strOcr { get; set; }
        public string strBarcode { get; set; }
        public string strBarcodeBack { get; set; }
        public bool InvokeRequired { get; set; } = false;
      
        //Delegate
        public delegate void ScanedEvenHandler(Object sender, ScanedEventArgs e);

        //Events             
        public event ScanedEvenHandler evento;
        public  void OnScanedEvent()
        {
            if (evento == null)
                return;
            ScanedEventArgs arg = new ScanedEventArgs();
            arg.Micr = this.Micr;
            arg.strBarcode = this.strBarcode;
            arg.strBarcodeBack = this.strBarcodeBack;
            arg.strOcr = this.strOcr;           
            //Set att
            arg.imageBack = this.imageBack;
            arg.imageFront = this.imageFront;           
                       
            evento(this, arg);
        }
      
        public ScanManager()
        {
            this.init();
        }
        private void init()
        {
            m_objApi = new ApiUsage();
            m_objApi.MainFormItem(this);
            m_objConfig = new Properties();          
            m_objApi.Configure(m_objConfig);
            
        }
        // This method is called when the user clicks the scan button
         public void Scan()
        {            
            m_iStartTransactionNumber = m_objApi.GetTransactionNumber();
            m_dtStartTime = DateTime.Now;
            this.Clean();
            m_objApi.Scan();
        }
        public void CancelScan()
        {
            m_objApi.CancelScan();
        }
        //llamar a este metodo antes de salir fel formulario de scan.
        public void Close()
        {
            m_objApi.Close();           
        }
        public void Clean()
        {
            this.Micr = "";
            this.imageBack = null;
            this.imageFront = null;
            this.strOcr = "";
            this.Text = "";
            this.strBarcode = "";
            this.strBarcodeBack = "";
        }
        public void Cleaning()
        {
            m_objApi.Cleaning();           
        }

        // This delegate enables asynchronous calls for setting.
        delegate void ComplateCallback(int transactionNumber);

        // This method is called when the Complete scan
        public void Complate(int transactionNumber)
        {
            //if (this.buttonScan.InvokeRequired)
            //{
            //    ComplateCallback c = new ComplateCallback(Complate);
            //    this.Invoke(c, new object[] { transactionNumber });
            //}
           // else
            //{
                // Calculation as a result of measuring
                TimeSpan spanTime = DateTime.Now - m_dtStartTime;
                spanTime = spanTime - m_objApi.GetStartWaitTime();
                long lScanCount = transactionNumber - m_iStartTransactionNumber + 1;
                double dRate = (double)lScanCount / spanTime.TotalMinutes;
                string pText = "TM-S1000SampleStep2 Scan Complete(" + lScanCount.ToString() + " @ " + dRate.ToString("G4") + " DPM )";
                
            //}
        }
               

        // this method is display MICR data
        public void SetMicr(string strMicr)
        {
            Micr = strMicr;
            this.OnScanedEvent();
        }

        // this method is display front image
        public void SetFrontImage(System.Drawing.Image FrontImage)
        {
            imageFront = FrontImage;
            string sufName = "frontImage";
            if (this.Micr.Length > 17)
            {
                sufName = this.Micr.Substring(11, 8);
            }
            if (sufName.Contains("?")) { sufName = ""; }
            string filenamefront = this.path + sufName + "front.jpg";
            //Save Images in dir
            this.imagenameFront = filenamefront;          
            this.imageFront.Save(filenamefront, System.Drawing.Imaging.ImageFormat.Jpeg);
        }

        // this method is display back image
        public void SetBackImage(System.Drawing.Image BackImage)
        {
            imageBack = BackImage;            
            string sufName = "backImage";
            if (this.Micr.Length > 17)
            {
                sufName = this.Micr.Substring(11, 8);
            }
            if (sufName.Contains("?")) { sufName = ""; }
            string filenameback = this.path + sufName + "back.jpg";
            //Save Images in dir
            this.imagenameBack = filenameback;
            this.imageBack.Save(filenameback, System.Drawing.Imaging.ImageFormat.Jpeg);
        }
        // this method is display OCR data
        public void SetOcr(string strOcr)
        {
            this.strOcr= strOcr;
        }
        public void SetBarcodeFront(string strBarcode)
        {
            this.strBarcode = strBarcode;
        }
        public void SetBarcodeBack(string strBarcode)
        {
            this.strBarcodeBack = strBarcode;
        }
       
        public void SetIqaResult(MFIqaResult mfIqaResult)
        {
            
        }
        public bool Confirmation()
        {
            return true;
        }
    }
    public class ScanedEventArgs : EventArgs
    {
        public string Micr { get; set; }
        public string Text { get; set; }
        public string strOcr { get; set; }
        public string strBarcode { get; set; }
        public string strBarcodeBack { get; set; }
        public System.Drawing.Image imageFront { get; set; }
        public System.Drawing.Image imageBack { get; set; }
    }
}


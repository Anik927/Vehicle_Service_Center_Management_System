using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace Final_Project.Model
{
    internal class PrintRceipt
    {

        string filePath = $@"C:\Users\Anik\Desktop\receipt_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
        string customerName;
        string serviceName = "Full Service";
        decimal totalAmount;
        DateTime dateTime;       
        public PrintRceipt(string customerName, decimal totalAmount, DateTime dateTime)
        {
            Document doc = new Document();
            PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
            doc.Open();

            doc.Add(new Paragraph("Vehicle Service Center"));
            doc.Add(new Paragraph("------ Receipt ------"));
            doc.Add(new Paragraph($"Customer: {customerName}"));
            doc.Add(new Paragraph($"Service: {serviceName}"));
            doc.Add(new Paragraph($"Total Amount: ৳{totalAmount}"));
            doc.Add(new Paragraph($"Date: {dateTime.ToString("dd/MM/yyyy")}"));
            doc.Add(new Paragraph("----------------------"));
            doc.Add(new Paragraph("Thank you for choosing us!"));

            doc.Close();
        }
       
    }
}

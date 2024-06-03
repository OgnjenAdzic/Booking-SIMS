using BookingApp.Model;
using BookingApp.Model.Enums;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BookingApp.Utility
{
    public class PDFReportGenerator
    {
        public void GeneratePDF(List<RescheduleReservations> reservations, string filePath)
        {
            // Filtrirajte rezervacije sa statusom "PENDING"
            var pendingReservations = reservations.Where(r => r.Status == StatusOfReschedule.PENDING).ToList();

            Document document = new Document();
            PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
            document.Open();

            // Add title
            var titleFont = FontFactory.GetFont("Arial", 18, Font.BOLD);
            Paragraph title = new Paragraph("Active Reschedule Requests", titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            document.Add(title);

            document.Add(new Paragraph(" "));

            // Add table
            PdfPTable table = new PdfPTable(7); // 7 columns

            // Set column widths (relative widths)
            float[] widths = new float[] { 2f, 5f, 4f, 4f, 4f, 4f, 4f };
            table.SetWidths(widths);

            // Add table headers
            AddCellToHeader(table, "No.");
            AddCellToHeader(table, "Accommodation Name");
            AddCellToHeader(table, "Old Check-in Date");
            AddCellToHeader(table, "Old Check-out Date");
            AddCellToHeader(table, "New Check-in Date");
            AddCellToHeader(table, "New Check-out Date");
            AddCellToHeader(table, "Status");

            // Add table rows
            int rowNumber = 1;
            foreach (var reservation in pendingReservations)
            {
                AddCellToBody(table, rowNumber.ToString());
                AddCellToBody(table, reservation.Reservation.accommodation.name);
                AddCellToBody(table, reservation.Reservation.checkIn.ToShortDateString());
                AddCellToBody(table, reservation.Reservation.checkOut.ToShortDateString());
                AddCellToBody(table, reservation.NewCheckIn.ToShortDateString());
                AddCellToBody(table, reservation.NewCheckOut.ToShortDateString());
                AddCellToBody(table, reservation.Status.ToString());
                rowNumber++;
            }

            document.Add(table);
            document.Close();
        }

        private void AddCellToHeader(PdfPTable table, string text)
        {
            table.AddCell(new PdfPCell(new Phrase(text, FontFactory.GetFont("Arial", 12, Font.BOLD)))
            {
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 5,
                BackgroundColor = BaseColor.LIGHT_GRAY
            });
        }

        private void AddCellToBody(PdfPTable table, string text)
        {
            table.AddCell(new PdfPCell(new Phrase(text, FontFactory.GetFont("Arial", 12, Font.NORMAL)))
            {
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 5
            });
        }

    }
}

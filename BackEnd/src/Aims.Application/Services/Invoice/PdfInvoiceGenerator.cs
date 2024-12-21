using Aims.Domain.Entities;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Bouncycastleconnector;
using iText.IO.Image;


namespace Aims.Application.Services.Invoice
{
    public class PdfInvoiceGenerator : IInvoiceGenerator
    {
        private readonly HttpClient _httpClient;
        public PdfInvoiceGenerator(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }
        public async Task<byte[]> GenerateInvoicePdf(Aims.Domain.Entities.Order order, List<Aims.Domain.Entities.Media> mediaItems)
        {
            using var memoryStream = new MemoryStream();
            var writer = new PdfWriter(memoryStream);
            var pdf = new PdfDocument(writer);
            var document = new iText.Layout.Document(pdf);
            try
            {
                // Add header
                document.Add(new Paragraph($"Invoice #{order.Id}")
                .SetFontSize(20)
                .SetBold()
                .SetTextAlignment(TextAlignment.CENTER));

                document.Add(new Paragraph($"Date: {order.CreatedAt:d}")
                    .SetTextAlignment(TextAlignment.RIGHT));

                // Add delivery info
                var deliveryInfo = new iText.Layout.Element.Table(2)
                    .UseAllAvailableWidth()
                    .SetMarginTop(20);

                deliveryInfo.AddCell(new Cell().Add(new Paragraph("Delivery Information:")));
                deliveryInfo.AddCell(new Cell().Add(new Paragraph($"Name: {order.DeliveryInfo["username"]}\n" +
                    $"Phone: {order.DeliveryInfo["phoneNumber"]}\n" +
                    $"Address: {order.DeliveryInfo["village"]}, {order.DeliveryInfo["district"]}, {order.DeliveryInfo["province"]}")));

                document.Add(deliveryInfo);

                // Add items table
                var itemsTable = new iText.Layout.Element.Table(5)
                    .UseAllAvailableWidth()
                    .SetMarginTop(20);

                // Add header row
                itemsTable.AddHeaderCell("Image");
                itemsTable.AddHeaderCell("Product");
                itemsTable.AddHeaderCell("Quantity");
                itemsTable.AddHeaderCell("Price");
                itemsTable.AddHeaderCell("Total");

                // Add items
                foreach (var item in order.OrderItems)
                {
                    var media = mediaItems.First(m => m.Id == item.MediaId);
                    var imageCell = new Cell();
                    try
                    {
                        var imageBytes = await DownloadImage(media.ImageUrl);
                        if (imageBytes.Length > 0)
                        {
                            var imageData = ImageDataFactory.Create(imageBytes);
                            var image = new Image(imageData)
                                .SetWidth(50)
                                .SetHeight(50)
                                .SetAutoScale(true);
                            imageCell.Add(image);
                        }
                    }
                    catch
                    {
                        imageCell.Add(new Paragraph("No image"));
                    }
                    itemsTable.AddCell(imageCell);
                    itemsTable.AddCell(media.Name);
                    itemsTable.AddCell(item.Quantity.ToString());
                    itemsTable.AddCell($"{item.Price:F2}vnd");
                    itemsTable.AddCell($"{(item.Price * item.Quantity):F2}vnd");
                }

                document.Add(itemsTable);

                // Add summary
                var subtotal = order.OrderItems.Sum(item => item.Price * item.Quantity);

                var summaryTable = new iText.Layout.Element.Table(2)
                    .UseAllAvailableWidth()
                    .SetMarginTop(20);

                summaryTable.AddCell(new Cell().Add(new Paragraph("Subtotal:")).SetTextAlignment(TextAlignment.RIGHT));
                summaryTable.AddCell(new Cell().Add(new Paragraph($"{subtotal:F2} vnd")));

                summaryTable.AddCell(new Cell().Add(new Paragraph("Shipping Fee:")).SetTextAlignment(TextAlignment.RIGHT));
                summaryTable.AddCell(new Cell().Add(new Paragraph($"{order.ShippingFee:F2} vnd")));

                summaryTable.AddCell(new Cell().Add(new Paragraph("Total:")).SetBold().SetTextAlignment(TextAlignment.RIGHT));
                summaryTable.AddCell(new Cell().Add(new Paragraph($"{order.Invoice!.Amount:F2} vnd")).SetBold());

                document.Add(summaryTable);

                document.Close();
                return memoryStream.ToArray();
            }
            catch (Exception)
            {
                // Make sure to close the document even if an error occurs
                document.Close();
                throw;
            }
        }
        private async Task<byte[]> DownloadImage(string imageUrl)
        {
            try
            {
                return await _httpClient.GetByteArrayAsync(imageUrl);
            }
            catch
            {
                return Array.Empty<byte>();
            }
        }
    }
}

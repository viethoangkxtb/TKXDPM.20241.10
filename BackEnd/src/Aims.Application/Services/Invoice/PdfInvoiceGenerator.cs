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
        private readonly HttpClient _httpClient; // HTTP client for downloading image
        public PdfInvoiceGenerator(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient(); // Initialize HTTP client
        }

        // Generates a PDF invoice based on the order and associated media items
        public async Task<byte[]> GenerateInvoicePdf(Aims.Domain.Entities.Order order, List<Aims.Domain.Entities.Media> mediaItems)
        {
            using var memoryStream = new MemoryStream(); // Stream to store PDF data
            var writer = new PdfWriter(memoryStream); // Writer to write PDF content
            var pdf = new PdfDocument(writer); // PDF document object
            var document = new iText.Layout.Document(pdf); // Document layout object
            try
            {
                // Add header
                document.Add(new Paragraph($"Invoice #{order.Id}") // Invoice ID as header
                .SetFontSize(20) // Set font size
                .SetBold() // Make text bold
                .SetTextAlignment(TextAlignment.CENTER)); // Center align

                document.Add(new Paragraph($"Date: {order.CreatedAt:d}") // Display order creation date
                    .SetTextAlignment(TextAlignment.RIGHT)); // Align to the right

                // Add delivery info
                var deliveryInfo = new iText.Layout.Element.Table(2) // Create table with 2 columns
                    .UseAllAvailableWidth() // Use full available width
                    .SetMarginTop(20); // Add margin on top


                // Add delivery info cells
                deliveryInfo.AddCell(new Cell().Add(new Paragraph("Delivery Information:")));
                deliveryInfo.AddCell(new Cell().Add(new Paragraph($"Name: {order.DeliveryInfo["username"]}\n" +
                    $"Phone: {order.DeliveryInfo["phoneNumber"]}\n" +
                    $"Address: {order.DeliveryInfo["village"]}, {order.DeliveryInfo["district"]}, {order.DeliveryInfo["province"]}")));

                document.Add(deliveryInfo); // Add delivery info table to document

                // Add items table
                var itemsTable = new iText.Layout.Element.Table(5) // Create table with 5 columns
                    .UseAllAvailableWidth() // Use full available width
                    .SetMarginTop(20); // Add margin on top

                // Add header row, add header row for items table
                itemsTable.AddHeaderCell("Image");
                itemsTable.AddHeaderCell("Product");
                itemsTable.AddHeaderCell("Quantity");
                itemsTable.AddHeaderCell("Price");
                itemsTable.AddHeaderCell("Total");

                // Add items
                foreach (var item in order.OrderItems) // Loop through order items
                {
                    var media = mediaItems.First(m => m.Id == item.MediaId); // Find media item by ID
                    var imageCell = new Cell();
                    try
                    {
                        var imageBytes = await DownloadImage(media.ImageUrl); // Download image bytes
                        if (imageBytes.Length > 0) // Check if image is available
                        {
                            var imageData = ImageDataFactory.Create(imageBytes); // Create image data
                            var image = new Image(imageData) // Create image object
                                .SetWidth(50) // Set image width
                                .SetHeight(50) // Set image height
                                .SetAutoScale(true); // Enable auto-scaling
                            imageCell.Add(image); // Add image to cell
                        }
                    }
                    catch
                    {
                        imageCell.Add(new Paragraph("No image")); // Add placeholder if image is not available
                    }
                    itemsTable.AddCell(imageCell); // Add image cell to table
                    itemsTable.AddCell(media.Name); // Add product name
                    itemsTable.AddCell(item.Quantity.ToString()); // Add quantity
                    itemsTable.AddCell($"{item.Price:F2}vnd"); // Add price
                    itemsTable.AddCell($"{(item.Price * item.Quantity):F2}vnd"); // Add total price for the item
                }

                document.Add(itemsTable); // Add items table to document

                // Add summary
                var subtotal = order.OrderItems.Sum(item => item.Price * item.Quantity); // Calculate subtotal

                var summaryTable = new iText.Layout.Element.Table(2) // Create summary table with 2 columns
                    .UseAllAvailableWidth() // Use full available width
                    .SetMarginTop(20); // Add margin on top

                // Add summary rows
                summaryTable.AddCell(new Cell().Add(new Paragraph("Subtotal:")).SetTextAlignment(TextAlignment.RIGHT));
                summaryTable.AddCell(new Cell().Add(new Paragraph($"{subtotal:F2} vnd")));

                summaryTable.AddCell(new Cell().Add(new Paragraph("Shipping Fee:")).SetTextAlignment(TextAlignment.RIGHT));
                summaryTable.AddCell(new Cell().Add(new Paragraph($"{order.ShippingFee:F2} vnd")));

                summaryTable.AddCell(new Cell().Add(new Paragraph("Total:")).SetBold().SetTextAlignment(TextAlignment.RIGHT));
                summaryTable.AddCell(new Cell().Add(new Paragraph($"{order.Invoice!.Amount:F2} vnd")).SetBold());

                document.Add(summaryTable); // Add summary table to document

                document.Close(); // Close the document
                return memoryStream.ToArray(); // Return PDF as byte array
            }
            catch (Exception)
            {
                // Make sure to close the document even if an error occurs
                document.Close();
                throw; // Re-throw the exception
            }
        }

        // Helper method to download image bytes from a URL
        private async Task<byte[]> DownloadImage(string imageUrl)
        {
            try
            {
                return await _httpClient.GetByteArrayAsync(imageUrl); // Download and return image bytes
            }
            catch
            {
                return Array.Empty<byte>(); // Return empty array if download fails
            }
        }
    }
}

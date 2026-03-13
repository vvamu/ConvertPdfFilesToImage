using Aspose.Pdf;
using Aspose.Pdf.Devices;

internal static class PdfToJpegConverter
{
	internal static void ConvertFilesByPdfToImages(string pdfFolder, string outputFolder)
	{
		string[] pdfFiles = Directory.GetFiles(pdfFolder, "*.pdf");
		if (pdfFiles.Count() == 0) return;

		if (!Directory.Exists(outputFolder))
			Directory.CreateDirectory(outputFolder);

		string[] fileJpg = Directory.GetFiles(outputFolder);
		foreach (string filePath in fileJpg)
		{
			File.Delete(filePath);
		}

		foreach (string pdfPath in pdfFiles)
		{
			using (Document pdfDocument = new Document(pdfPath))
			{
				Resolution resolution = new Resolution(200); // Разрешением 150 DPI
				JpegDevice jpegDevice = new JpegDevice(resolution, 90); // 90 - качество

				
				for (int pageCount = 1; pageCount <= pdfDocument.Pages.Count; pageCount++)
				{
					if (pageCount > 1)
					{
						Console.WriteLine($"Pages count > 1 in file {Path.GetFileNameWithoutExtension(pdfPath)}");
						continue;
					}
					string fileName = Path.GetFileNameWithoutExtension(pdfPath);
					string outputPath = $"{outputFolder}{fileName}.jpg";

					using (FileStream imageStream = new FileStream(outputPath, FileMode.Create))
					{
						jpegDevice.Process(pdfDocument.Pages[pageCount], imageStream);
					}
				}
			}
		}

		Console.WriteLine("Конвертация завершена!");
	}
}

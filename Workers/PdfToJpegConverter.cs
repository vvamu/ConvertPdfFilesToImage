using Aspose.Pdf;
using Aspose.Pdf.Devices;
using ConvertPdfFilesToImage.Logging;

internal static class PdfToJpegConverter
{
	internal static void ConvertFilesByPdfToImages(string pdfFolder, string outputFolder)
	{
		int dpi = 200; // Разрешением 150 DPI
		int percentCompression = 90; // 90 - качество

		Resolution resolution = new Resolution(dpi); 
		JpegDevice jpegDevice = new JpegDevice(resolution, percentCompression); 

		string[] pdfFiles = Directory.GetFiles(pdfFolder, "*.pdf");
		if (pdfFiles.Count() == 0) return;

		if (!Directory.Exists(outputFolder))
			Directory.CreateDirectory(outputFolder);

		string[] fileJpg = Directory.GetFiles(outputFolder);
		foreach (string filePath in fileJpg)
		{
			File.Delete(filePath);
		}

		if (fileJpg.Length > 0)
			Logger.Log($"{fileJpg.Length} files by folder {outputFolder} removed");

		foreach (string pdfPath in pdfFiles)
		{
			using (Document pdfDocument = new Document(pdfPath))
			{
				for (int pageCount = 1; pageCount <= pdfDocument.Pages.Count; pageCount++)
				{
					if (pageCount > 1)
					{
						Logger.Log($"Pages count > 1 in file {Path.GetFileNameWithoutExtension(pdfPath)}");
						continue;
					}
					string fileName = Path.GetFileNameWithoutExtension(pdfPath);
					string outputPath = $"{outputFolder}{fileName}.jpg";

					using (FileStream imageStream = new FileStream(outputPath, FileMode.Create))
					{
						jpegDevice.Process(pdfDocument.Pages[pageCount], imageStream);
					}
					Logger.Log($"File {pdfFolder} coverted to {outputFolder}");
				}
			}
		}
		Logger.Log($"Pdf files by folder {pdfFolder} converted to .jpg {outputFolder} with DPI - {dpi} Compression - {percentCompression}");
	}
}

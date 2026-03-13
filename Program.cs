using System;
using System.IO;


class Converter
{
	static void Main(string[] args)
	{

		string pdfFolder = @"d:\nadezhda\Работа 2025.10-2026.01\2026_03_10_Рассылка_сертификатов\1.2\pdfs\";
		string jpgFolder = @"d:\nadezhda\Работа 2025.10-2026.01\2026_03_10_Рассылка_сертификатов\1.2\images\";
		string jpfEditedFolder = @"d:\nadezhda\Работа 2025.10-2026.01\2026_03_10_Рассылка_сертификатов\1.2\images\edited\";
		string jpfRanamedFolder = @"d:\nadezhda\Работа 2025.10-2026.01\2026_03_10_Рассылка_сертификатов\1.2\images\renamed\";

		string path = Path.Combine(
			Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName,
			"data.json");


		//PdfToJpegConverter.ConvertFilesByPdfToImages(pdfFolder, jpgFolder);
		//ImageEditor.CropTop(jpgFolder, jpfEditedFolder);
		Renamer.Rename(path, jpfEditedFolder, jpfRanamedFolder);

		 Console.WriteLine("End of working programm");
	}
}

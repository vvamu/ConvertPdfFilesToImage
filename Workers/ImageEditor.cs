using ConvertPdfFilesToImage.Logging;
using System.Drawing;
using System.Drawing.Imaging;

internal static class ImageEditor
{
	internal static void CropTopFilesByFolder(string jpgFolder, string outputFolder, int cropPixels = 70)
	{
		string[] jpgFiles = Directory.GetFiles(jpgFolder, "*.jpg");
		if (jpgFiles.Count() == 0) return;

		if (!Directory.Exists(outputFolder))
			Directory.CreateDirectory(outputFolder);

		string[] fileJpg = Directory.GetFiles(outputFolder);
		foreach (string filePath in fileJpg)
		{
			File.Delete(filePath);
		}

		if (fileJpg.Length > 0) 
			Logger.Log($"{fileJpg.Length} files by folder {outputFolder} removed");

		foreach (string jpgPath in jpgFiles)
		{
			string fileName = Path.GetFileName(jpgPath);
			var outputPath = Path.Combine(outputFolder, fileName);
			Image file = CropTopFile(jpgPath, cropPixels);
			file.Save(outputPath, ImageFormat.Jpeg);
			Logger.Log($"File '{fileName}' saved");
		}
		Logger.Log($"All files are cropped");
	}

	internal static Image CropTopFile(string jpgPath, int cropPixels)
	{
		string fileName = Path.GetFileNameWithoutExtension(jpgPath);
		var inputPath = jpgPath;

		using (var originalImage = Image.FromFile(jpgPath))
		{
			var cropRect = new Rectangle(
				0,
				cropPixels,
				originalImage.Width,
				originalImage.Height - cropPixels
			);

			var croppedImage = new Bitmap(cropRect.Width, cropRect.Height);
			using (var graphics = Graphics.FromImage(croppedImage))
			{
				graphics.DrawImage(
					originalImage,
					new Rectangle(0, 0, cropRect.Width, cropRect.Height),
					cropRect,
					GraphicsUnit.Pixel
				);
			}
			Logger.Log($"File '{fileName}' cut off at the top by {cropPixels}px");
			return croppedImage;
		}
	}
}
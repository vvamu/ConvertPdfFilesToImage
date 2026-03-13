using System.Drawing;
using System.Drawing.Imaging;

internal static class ImageEditor
{
	internal static void CropTop(string jpgFolder, string outputFolder, int cropPixels = 60)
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

		foreach (string jpgPath in jpgFiles)
		{
			string fileName = Path.GetFileName(jpgPath);

			var inputPath = jpgPath;
			var outputPath = outputFolder + fileName;

			using (var originalImage = System.Drawing.Image.FromFile(inputPath))
			{
				var cropRect = new System.Drawing.Rectangle(
					0,
					cropPixels,
					originalImage.Width,
					originalImage.Height - cropPixels
				);

				using (var croppedImage = new Bitmap(cropRect.Width, cropRect.Height))
				{
					using (var graphics = Graphics.FromImage(croppedImage))
					{
						graphics.DrawImage(
							originalImage,
							new System.Drawing.Rectangle(0, 0, cropRect.Width, cropRect.Height),
							cropRect,
							GraphicsUnit.Pixel
						);
					}
					croppedImage.Save(outputPath, ImageFormat.Jpeg);
					Console.WriteLine($"File {fileName} created");
				}
			}

		}
		Console.WriteLine("Обрезка завершена!");
	}
}
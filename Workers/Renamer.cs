
using ConvertPdfFilesToImage.Logging;
using ConvertPdfFilesToImage.Models;
using System.Text.Json;


internal static class Renamer
{
	private static List<OlimpUser> itemsByDatabase;
	internal static void Rename(string datafilePath,string filesToRenamePath, string outputFolder)
	{
		itemsByDatabase = GetDataByFile(datafilePath);
		if (itemsByDatabase?.Count() == 0) return;

		var items = Directory.GetFiles(filesToRenamePath);
		if (items.Count() == 0) return;

		if (!Directory.Exists(outputFolder))
		{
			Logger.Log($"Folder {outputFolder} created");
			Directory.CreateDirectory(outputFolder);
		}
			
		foreach (var item in items)
		{
			var resultFileName = GetNameByFile(item);
			if (string.IsNullOrEmpty(resultFileName))
			{
				Logger.Log($"Not found {item}");
				continue;
			}
			var newFilePath = Path.Combine(outputFolder, resultFileName + Path.GetExtension(item));
			File.Copy(item, newFilePath);
			Logger.Log($"File {item} copied to {newFilePath}");
		}

		Logger.Log($"Files '{filesToRenamePath}' renamed to '{outputFolder}' by file {datafilePath}");
	}

	internal static string? GetNameByFile(string filenameToRename)
	{
		var fileName = Path.GetFileNameWithoutExtension(filenameToRename);
		return itemsByDatabase.FirstOrDefault(x=>x.Id == fileName)?.ToString();
	}
	private static List<OlimpUser>? GetDataByFile(string dataPath)
	{
		if (!File.Exists(dataPath)) throw new FileNotFoundException();
		var data = File.ReadAllText(dataPath);
		var res = JsonSerializer.Deserialize<List<OlimpUser>>(data);
		return res;
	}
}
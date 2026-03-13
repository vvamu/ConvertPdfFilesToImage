using System;
using System.Collections.Generic;
using System.Text;

namespace ConvertPdfFilesToImage.Models;

internal record OlimpUser(

	string? Id,
	string? Surname,
	string? Name,
	string? Patronymic,
	string? SectionId

)
{
	public override string ToString()
	{
		var parts = new[] { SectionId, Surname, Name, Patronymic }.Where(x => !string.IsNullOrEmpty(x));
		return string.Join("_", parts);
	}
}
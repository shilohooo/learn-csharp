// See https://aka.ms/new-console-template for more information

using System.Diagnostics;
using MiniExcel.Demo.Domain;
using MiniExcelLib;
using MiniExcelLib.OpenXml;

var outputPath = $"/Users/shiloh/Downloads/Users_{DateTimeOffset.Now:yyyyMMdd_HHmmss}.xlsx";
var stopwatch = Stopwatch.StartNew();
try
{
    var exporter = MiniExcelV2.Templaters.GetOpenXmlTemplater();

    List<User> users =
    [
        .. Enumerable.Range(1, 5000)
            .Select(i => new User
            {
                Name = $"User-{i}",
                Mobile = $"1234567890{i}",
                Email = $"{i}@gmail.com",
                Address = $"Address-{i}"
            })
    ];

    await using var outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
    var templatePath = Path.Combine(AppContext.BaseDirectory, "Templates", "UserExportTemplate.xlsx");
    await using var templateStream = new FileStream(templatePath, FileMode.Open, FileAccess.Read);
    await exporter.FillTemplateAsync(outputStream, templateStream, new { Users = users });
}
finally
{
    stopwatch.Stop();
    Console.WriteLine($"Exported 1000000 users to {outputPath} in {stopwatch.ElapsedMilliseconds}ms");
}
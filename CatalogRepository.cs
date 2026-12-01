using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace katalog;

public static class CatalogRepository
{
    public static List<CatalogItem> LoadItems()
    {
        var path = GetDataFilePath();

        if (!File.Exists(path))
        {
            return new List<CatalogItem>();
        }

        var items = new List<CatalogItem>();

        foreach (var line in File.ReadAllLines(path, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split(';');
            if (parts.Length != 3)
            {
                continue;
            }

            var title = parts[0].Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                continue;
            }

            if (!int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var year))
            {
                continue;
            }

            if (!int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var rating))
            {
                continue;
            }

            items.Add(new CatalogItem { Title = title, Year = year, Rating = rating });
        }

        return items;
    }

    public static void SaveItems(List<CatalogItem> items)
    {
        var path = GetDataFilePath();
        var directory = Path.GetDirectoryName(path);

        if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var content = string.Join(
            Environment.NewLine,
            items.Select(item => $"{item.Title};{item.Year};{item.Rating}"));

        File.WriteAllText(path, content + (items.Count > 0 ? Environment.NewLine : string.Empty), Encoding.UTF8);
    }

    public static string GetDataFilePath() => GetDataFilePath(AppContext.BaseDirectory);

    public static string GetDataFilePath(string applicationBaseDirectory)
    {
        var current = new DirectoryInfo(applicationBaseDirectory);
        string? copiedDataFile = null;

        while (current is not null)
        {
            var projectFile = Path.Combine(current.FullName, "katalog.csproj");
            var sourceDataFile = Path.Combine(current.FullName, "dane", "pozycje.txt");
            if (File.Exists(projectFile))
            {
                return sourceDataFile;
            }

            var candidate = Path.Combine(current.FullName, "dane", "pozycje.txt");
            if (copiedDataFile is null && File.Exists(candidate))
            {
                copiedDataFile = candidate;
            }

            current = current.Parent;
        }

        return copiedDataFile ?? Path.Combine(applicationBaseDirectory, "dane", "pozycje.txt");
    }
}

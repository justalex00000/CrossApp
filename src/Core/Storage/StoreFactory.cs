using Core;
using Core.Abstractions;

namespace Core.Storage;

public static class StoreFactory
{
    public static ICatalogStore Create(
        string[] args,
        string? dataFilePath = null)
    {
        if (args.Contains("--file"))
        {
            string path = dataFilePath ??
                Path.Combine(
                    AppContext.BaseDirectory,
                    "data",
                    "items.json");

            return new FileCatalogStore(path);
        }

        return new InMemoryCatalogStore(SampleData.Products());
    }
}
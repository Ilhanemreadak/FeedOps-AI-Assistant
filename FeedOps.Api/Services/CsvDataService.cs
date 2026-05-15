using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using FeedOps.Api.Models;

namespace FeedOps.Api.Services;

public class CsvDataService
{
    private readonly string _dataFolder;

    public CsvDataService(IWebHostEnvironment env)
    {
        _dataFolder = Path.Combine(env.ContentRootPath, "Data");
    }

    public List<ProductionRecord> LoadProduction() =>
        Load<ProductionRecord>("production.csv");

    public List<InventoryRecord> LoadInventory() =>
        Load<InventoryRecord>("inventory.csv");

    public List<ShipmentRecord> LoadShipments() =>
        Load<ShipmentRecord>("shipment.csv");

    public List<QualityRecord> LoadQuality() =>
        Load<QualityRecord>("quality.csv");

    private List<T> Load<T>(string fileName)
    {
        var path = Path.Combine(_dataFolder, fileName);
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            TrimOptions = TrimOptions.Trim,
            PrepareHeaderForMatch = args => args.Header.Replace("_", "").ToLowerInvariant()
        };
        using var reader = new StreamReader(path, System.Text.Encoding.UTF8);
        using var csv = new CsvReader(reader, config);
        return csv.GetRecords<T>().ToList();
    }
}

using System.CommandLine;
using System.Globalization;

using CsvHelper;

using Dapper;

using Microsoft.Data.Sqlite;

using PKBridge;

using PKHeX.Core;

static SaveFile GetSaveFile(string savePath)
{
    if (!SaveUtil.TryGetSaveFile(savePath, out SaveFile? saveFile))
    {
        throw new InvalidDataException($"Failed to load or recognize the save file format at: {savePath}");
    }
    Console.WriteLine($"Game: {saveFile.Version}");
    Console.WriteLine($"Generation: {saveFile.Generation}");
    Console.WriteLine($"Trainer: {saveFile.OT}");
    Console.WriteLine($"TID: {saveFile.DisplayTID}");
    return saveFile;
}

static List<PKMSummary> ExtractPKMs(SaveFile saveFile, GameStrings gameStrings, Guid saveID)
{
    var allPokemon = saveFile.HasParty
        ? saveFile.PartyData.Concat(saveFile.BoxData)
        : throw new InvalidDataException("No party.");

    // don't export eggs
    List<PKMSummary> summaries = allPokemon.Where(p => p.Species != 0).Select(pkmn => new PKMSummary(pkmn, gameStrings, saveID)).ToList();

    return summaries;
}

void ExportToCsv(List<PKMRecord> pkmRecords, string csvPath)
{
    using (var writer = new StreamWriter(csvPath))
    using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
    {
        csv.WriteRecords(pkmRecords);
    }

    Console.WriteLine($"Successfully exported {pkmRecords.Count} Pokémon to {csvPath}.");
}

void ExportToDb(List<PKMRecord> pkmRecords, SaveRecord saveRecord, string dbPath)
{
    var connectionString = $"Data Source={dbPath}";

    using var connection = new SqliteConnection($"Data Source={dbPath}");
    connection.Open();

    connection.Execute(Queries.CreateSavesTable);
    connection.Execute(Queries.CreatePkmsTable);

    using var transaction = connection.BeginTransaction();
    // connection.Execute(Queries.TruncSaves, transaction);
    connection.Execute(Queries.InsertSaves, saveRecord, transaction);

    // connection.Execute(Queries.TruncPkmns, transaction);
    connection.Execute(Queries.InsertPkmns, pkmRecords, transaction);
    transaction.Commit();

    Console.WriteLine($"Successfully inserted {pkmRecords.Count} Pokémon into {dbPath}.");
}


var inputOption = new Option<FileInfo>("--input", "-i")
{
    Description = "The path to the .sav file.",
};

var outputOption = new Option<DirectoryInfo>("--output", "-o")
{
    Description = "The folder to save results.",
    DefaultValueFactory = _ => new DirectoryInfo("./output")
};

var formatOption = new Option<string>("--format", "-s")
{
    Description = "Export format: 'csv' or 'db'.",
    DefaultValueFactory = _ => "db"
};

var rootCommand = new RootCommand("PKBridge CLI");
rootCommand.Options.Add(inputOption);
rootCommand.Options.Add(outputOption);
rootCommand.Options.Add(formatOption);

rootCommand.SetAction(parseResult =>
{
    string inputPath = parseResult.GetValue(inputOption)!.FullName;
    DirectoryInfo outputPath = parseResult.GetValue(outputOption)!;
    string format = parseResult.GetValue(formatOption)!;
    if (!outputPath.Exists) outputPath.Create();

    try
    {
        string dbPath = Path.Combine(outputPath.FullName, "test.sqlite");
        string csvPath = Path.Combine(outputPath.FullName, "output.csv");

        GameStrings gameStrings = GameInfo.GetStrings("en");

        SaveFile saveFile = GetSaveFile(inputPath);

        SaveSummary saveSummary = new SaveSummary(saveFile, gameStrings);
        SaveRecord saveRecord = new SaveRecord(saveSummary);

        List<PKMSummary> pkmSummaries = ExtractPKMs(saveFile, gameStrings, saveRecord.ID);
        List<PKMRecord> pkmRecords = pkmSummaries.Select(s => new PKMRecord(s)).ToList();

        switch (format) {
            case "db":
                ExportToDb(pkmRecords, saveRecord, dbPath);
                break;
            case "csv":
                ExportToCsv(pkmRecords, csvPath);
                break;
        }
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"Error: {ex.Message}");
    }
});

rootCommand.Parse(args).Invoke();
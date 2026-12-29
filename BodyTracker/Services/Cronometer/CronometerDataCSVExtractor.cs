using BodyTracker.Models;
using CsvHelper;
using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BodyTracker.Services.Cronometer
{
    public class CronometerDataCSVExtractor
    {
        /// <summary>
        /// Asynchronously extracts and parses food intake data records from a specified CSV file.
        /// </summary>
        /// <remarks>Reads the file line by line using CsvHelper, skipping description and header rows, maps records using <see cref="CronometerNutritionEntryCSVMapping"/>, and reports extraction progress asynchronously.</remarks>
        /// <param name="filePath">The file system path to the source CSV data file.</param>
        /// <param name="progress">An optional progress reporter for tracking percentage completion. Defaults to null.</param>
        /// <param name="status">An optional progress reporter for tracking status messages. Defaults to null.</param>
        /// <returns>A task representing the asynchronous operation, containing a list of extracted <see cref="CronometerFoodNutritionEntryModel"/> records.</returns>
        public static async Task<List<CronometerFoodNutritionEntryModel>> ParseFoodIntakeAsync(string filePath,
                                                                               IProgress<double>? progress = null,
                                                                               IProgress<string>? status = null)
        {
            var result = new List<CronometerFoodNutritionEntryModel>();

            var totalLines = File.ReadLines(filePath).Count() - 1;
            var currentLine = 0;

            using var reader = new StreamReader(filePath);

            // The first line in the csv file can ingnore because it is just a description of the file.
            // The second line is the header line, which will be used by CsvHelper to map the columns to the properties of the model.
            //  await reader.ReadLineAsync();

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true
            };

            using var csvReader = new CsvReader(reader, config);

            csvReader.Context.RegisterClassMap<CronometerNutritionEntryCSVMapping>();

            await foreach (var record in csvReader.GetRecordsAsync<CronometerFoodNutritionEntryModel>())
            {
                record.DataUuid = GenerateCronometerHash(record);
                
                result.Add(record);

                currentLine++;

                progress?.Report(currentLine * 100.0 / totalLines);
            }

            return result;
        }


        /// <summary>
        /// Generates a deterministic SHA256 hash based on all nutritional
        /// values, the entry date, and the completion status.
        /// </summary>
        /// <param name="nutrition">
        /// The Cronometer nutrition entry containing the data to hash.
        /// </param>
        /// <returns>
        /// A SHA256 hash representing the complete nutrition entry.
        /// </returns>
        public static string GenerateCronometerHash(CronometerFoodNutritionEntryModel nutrition)
        {
            ArgumentNullException.ThrowIfNull(nutrition);

            static string Format(double? value)
            {
                return value.HasValue
                    ? value.Value.ToString("R", CultureInfo.InvariantCulture)
                    : "<null>";
            }

            var rawString = string.Join("|",
                nutrition.Date.ToString("yyyyMMdd", CultureInfo.InvariantCulture),

                // General
                Format(nutrition.EnergyKcal),
                Format(nutrition.AlcoholG),
                Format(nutrition.CaffeineMg),
                Format(nutrition.OxalateMg),
                Format(nutrition.PhytateMg),
                Format(nutrition.WaterG),

                // Vitamins
                Format(nutrition.B1ThiamineMg),
                Format(nutrition.B2RiboflavinMg),
                Format(nutrition.B3NiacinMg),
                Format(nutrition.B5PantothenicAcidMg),
                Format(nutrition.B6PyridoxineMg),
                Format(nutrition.B12CobalaminUg),
                Format(nutrition.FolateUg),
                Format(nutrition.VitaminAUg),
                Format(nutrition.VitaminCMg),
                Format(nutrition.VitaminDIU),
                Format(nutrition.VitaminEMg),
                Format(nutrition.VitaminKUg),

                // Minerals
                Format(nutrition.CalciumMg),
                Format(nutrition.CopperMg),
                Format(nutrition.IronMg),
                Format(nutrition.MagnesiumMg),
                Format(nutrition.ManganeseMg),
                Format(nutrition.PhosphorusMg),
                Format(nutrition.PotassiumMg),
                Format(nutrition.SeleniumUg),
                Format(nutrition.SodiumMg),
                Format(nutrition.ZincMg),

                // Carbohydrates
                Format(nutrition.NetCarbsG),
                Format(nutrition.CarbsG),
                Format(nutrition.FiberG),
                Format(nutrition.InsolubleFiberG),
                Format(nutrition.SolubleFiberG),
                Format(nutrition.StarchG),
                Format(nutrition.SugarsG),
                Format(nutrition.AddedSugarsG),

                // Fats
                Format(nutrition.FatG),
                Format(nutrition.CholesterolMg),
                Format(nutrition.MonounsaturatedG),
                Format(nutrition.PolyunsaturatedG),
                Format(nutrition.SaturatedG),
                Format(nutrition.TransFatsG),
                Format(nutrition.Omega3G),
                Format(nutrition.ALAG),
                Format(nutrition.DHAG),
                Format(nutrition.EPAG),
                Format(nutrition.Omega6G),
                Format(nutrition.AAG),
                Format(nutrition.LAG),

                // Amino Acids
                Format(nutrition.CystineG),
                Format(nutrition.HistidineG),
                Format(nutrition.IsoleucineG),
                Format(nutrition.LeucineG),
                Format(nutrition.LysineG),
                Format(nutrition.MethionineG),
                Format(nutrition.PhenylalanineG),
                Format(nutrition.ProteinG),
                Format(nutrition.ThreonineG),
                Format(nutrition.TryptophanG),
                Format(nutrition.TyrosineG),
                Format(nutrition.ValineG),

                // Status
                nutrition.Completed ? "true" : "false"
            );

            using var sha = SHA256.Create();

            var bytes = Encoding.UTF8.GetBytes(rawString);

            return Convert.ToHexString(sha.ComputeHash(bytes));
        }

    }
}

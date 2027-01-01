using CsvHelper.Configuration;

/// <summary>
/// Represents the CSV mapping configuration for CronometerFoodNutritionEntryModel.
/// </summary>
public sealed class CronometerNutritionEntryCSVMapping : ClassMap<CronometerFoodNutritionEntryModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CronometerNutritionEntryCSVMapping"/> class.
    /// </summary>
    public CronometerNutritionEntryCSVMapping()
    {
        Map(m => m.Date).Name("Date");

        Map(m => m.EnergyKcal).Name("Energy (kcal)");
        Map(m => m.AlcoholG).Name("Alcohol (g)");
        Map(m => m.CaffeineMg).Name("Caffeine (mg)");
        Map(m => m.OxalateMg).Name("Oxalate (mg)");
        Map(m => m.PhytateMg).Name("Phytate (mg)");
        Map(m => m.WaterG).Name("Water (g)");

        Map(m => m.B1ThiamineMg).Name("B1 (Thiamine) (mg)");
        Map(m => m.B2RiboflavinMg).Name("B2 (Riboflavin) (mg)");
        Map(m => m.B3NiacinMg).Name("B3 (Niacin) (mg)");
        Map(m => m.B5PantothenicAcidMg).Name("B5 (Pantothenic Acid) (mg)");
        Map(m => m.B6PyridoxineMg).Name("B6 (Pyridoxine) (mg)");
        Map(m => m.B12CobalaminUg).Name("B12 (Cobalamin) (µg)");
        Map(m => m.FolateUg).Name("Folate (µg)");

        Map(m => m.VitaminAUg).Name("Vitamin A (µg)");
        Map(m => m.VitaminCMg).Name("Vitamin C (mg)");
        Map(m => m.VitaminDIU).Name("Vitamin D (IU)");
        Map(m => m.VitaminEMg).Name("Vitamin E (mg)");
        Map(m => m.VitaminKUg).Name("Vitamin K (µg)");

        Map(m => m.CalciumMg).Name("Calcium (mg)");
        Map(m => m.CopperMg).Name("Copper (mg)");
        Map(m => m.IronMg).Name("Iron (mg)");
        Map(m => m.MagnesiumMg).Name("Magnesium (mg)");
        Map(m => m.ManganeseMg).Name("Manganese (mg)");
        Map(m => m.PhosphorusMg).Name("Phosphorus (mg)");
        Map(m => m.PotassiumMg).Name("Potassium (mg)");
        Map(m => m.SeleniumUg).Name("Selenium (µg)");
        Map(m => m.SodiumMg).Name("Sodium (mg)");
        Map(m => m.ZincMg).Name("Zinc (mg)");

        Map(m => m.NetCarbsG).Name("Net Carbs (g)");
        Map(m => m.CarbsG).Name("Carbs (g)");
        Map(m => m.FiberG).Name("Fiber (g)");
        Map(m => m.InsolubleFiberG).Name("Insoluble Fiber (g)");
        Map(m => m.SolubleFiberG).Name("Soluble Fiber (g)");
        Map(m => m.StarchG).Name("Starch (g)");
        Map(m => m.SugarsG).Name("Sugars (g)");
        Map(m => m.AddedSugarsG).Name("Added Sugars (g)");

        Map(m => m.FatG).Name("Fat (g)");
        Map(m => m.CholesterolMg).Name("Cholesterol (mg)");

        Map(m => m.MonounsaturatedG).Name("Monounsaturated (g)");
        Map(m => m.PolyunsaturatedG).Name("Polyunsaturated (g)");
        Map(m => m.SaturatedG).Name("Saturated (g)");
        Map(m => m.TransFatsG).Name("Trans-Fats (g)");

        Map(m => m.Omega3G).Name("Omega-3 (g)");
        Map(m => m.ALAG).Name("ALA (g)");
        Map(m => m.DHAG).Name("DHA (g)");
        Map(m => m.EPAG).Name("EPA (g)");
        Map(m => m.Omega6G).Name("Omega-6 (g)");
        Map(m => m.AAG).Name("AA (g)");
        Map(m => m.LAG).Name("LA (g)");

        Map(m => m.CystineG).Name("Cystine (g)");
        Map(m => m.HistidineG).Name("Histidine (g)");
        Map(m => m.IsoleucineG).Name("Isoleucine (g)");
        Map(m => m.LeucineG).Name("Leucine (g)");
        Map(m => m.LysineG).Name("Lysine (g)");
        Map(m => m.MethionineG).Name("Methionine (g)");
        Map(m => m.PhenylalanineG).Name("Phenylalanine (g)");
        Map(m => m.ProteinG).Name("Protein (g)");
        Map(m => m.ThreonineG).Name("Threonine (g)");
        Map(m => m.TryptophanG).Name("Tryptophan (g)");
        Map(m => m.TyrosineG).Name("Tyrosine (g)");
        Map(m => m.ValineG).Name("Valine (g)");

        Map(m => m.Completed).Name("Completed");
    }
}
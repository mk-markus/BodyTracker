using CsvHelper.Configuration.Attributes;
using System;

/// <summary>
/// Represents a nutrition entry from Cronometer.
/// </summary>
public class CronometerFoodNutritionEntryModel
{

    /// <summary>
    /// Gets or sets the unique cronometer nutrition record identifier.
    /// </summary>
    public int? CronometerNutritionId { get; set; }

    /// <summary>
    /// Gets or sets the date associated with the nutrition entry.
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Gets or sets the date and time the entity was last updated.
    /// </summary>
    public DateTime UpdateTime { get; set; }

    /// <summary>
    /// Gets or sets the total energy in kilocalories (kcal).
    /// </summary>
    public double? EnergyKcal { get; set; }

    /// <summary>
    /// Gets or sets the alcohol content in grams (g).
    /// </summary>
    public double? AlcoholG { get; set; }

    /// <summary>
    /// Gets or sets the caffeine content in milligrams (mg).
    /// </summary>
    public double? CaffeineMg { get; set; }

    /// <summary>
    /// Gets or sets the oxalate content in milligrams (mg).
    /// </summary>
    public double? OxalateMg { get; set; }

    /// <summary>
    /// Gets or sets the phytate content in milligrams (mg).
    /// </summary>
    public double? PhytateMg { get; set; }

    /// <summary>
    /// Gets or sets the water content in grams (g).
    /// </summary>
    public double? WaterG { get; set; }

    /// <summary>
    /// Gets or sets the Vitamin B1 (Thiamine) content in milligrams (mg).
    /// </summary>
    public double? B1ThiamineMg { get; set; }

    /// <summary>
    /// Gets or sets the Vitamin B2 (Riboflavin) content in milligrams (mg).
    /// </summary>
    public double? B2RiboflavinMg { get; set; }

    /// <summary>
    /// Gets or sets the Vitamin B3 (Niacin) content in milligrams (mg).
    /// </summary>
    public double? B3NiacinMg { get; set; }

    /// <summary>
    /// Gets or sets the Vitamin B5 (Pantothenic Acid) content in milligrams (mg).
    /// </summary>
    public double? B5PantothenicAcidMg { get; set; }

    /// <summary>
    /// Gets or sets the Vitamin B6 (Pyridoxine) content in milligrams (mg).
    /// </summary>
    public double? B6PyridoxineMg { get; set; }

    /// <summary>
    /// Gets or sets the Vitamin B12 (Cobalamin) content in micrograms (µg).
    /// </summary>
    public double? B12CobalaminUg { get; set; }

    /// <summary>
    /// Gets or sets the folate content in micrograms (µg).
    /// </summary>
    public double? FolateUg { get; set; }

    /// <summary>
    /// Gets or sets the Vitamin A content in micrograms (µg).
    /// </summary>
    public double? VitaminAUg { get; set; }

    /// <summary>
    /// Gets or sets the Vitamin C content in milligrams (mg).
    /// </summary>
    public double? VitaminCMg { get; set; }

    /// <summary>
    /// Gets or sets the Vitamin D content in international units (IU).
    /// </summary>
    public double? VitaminDIU { get; set; }

    /// <summary>
    /// Gets or sets the Vitamin E content in milligrams (mg).
    /// </summary>
    public double? VitaminEMg { get; set; }

    /// <summary>
    /// Gets or sets the Vitamin K content in micrograms (µg).
    /// </summary>
    public double? VitaminKUg { get; set; }

    /// <summary>
    /// Gets or sets the calcium content in milligrams (mg).
    /// </summary>
    public double? CalciumMg { get; set; }

    /// <summary>
    /// Gets or sets the copper content in milligrams (mg).
    /// </summary>
    public double? CopperMg { get; set; }

    /// <summary>
    /// Gets or sets the iron content in milligrams (mg).
    /// </summary>
    public double? IronMg { get; set; }

    /// <summary>
    /// Gets or sets the magnesium content in milligrams (mg).
    /// </summary>
    public double? MagnesiumMg { get; set; }

    /// <summary>
    /// Gets or sets the manganese content in milligrams (mg).
    /// </summary>
    public double? ManganeseMg { get; set; }

    /// <summary>
    /// Gets or sets the phosphorus content in milligrams (mg).
    /// </summary>
    public double? PhosphorusMg { get; set; }

    /// <summary>
    /// Gets or sets the potassium content in milligrams (mg).
    /// </summary>
    public double? PotassiumMg { get; set; }

    /// <summary>
    /// Gets or sets the selenium content in micrograms (µg).
    /// </summary>
    public double? SeleniumUg { get; set; }

    /// <summary>
    /// Gets or sets the sodium content in milligrams (mg).
    /// </summary>
    public double? SodiumMg { get; set; }

    /// <summary>
    /// Gets or sets the zinc content in milligrams (mg).
    /// </summary>
    public double? ZincMg { get; set; }

    /// <summary>
    /// Gets or sets the net carbohydrates in grams (g).
    /// </summary>
    public double? NetCarbsG { get; set; }

    /// <summary>
    /// Gets or sets the total carbohydrates in grams (g).
    /// </summary>
    public double? CarbsG { get; set; }

    /// <summary>
    /// Gets or sets the dietary fiber in grams (g).
    /// </summary>
    public double? FiberG { get; set; }

    /// <summary>
    /// Gets or sets the insoluble fiber in grams (g).
    /// </summary>
    public double? InsolubleFiberG { get; set; }

    /// <summary>
    /// Gets or sets the soluble fiber in grams (g).
    /// </summary>
    public double? SolubleFiberG { get; set; }

    /// <summary>
    /// Gets or sets the starch content in grams (g).
    /// </summary>
    public double? StarchG { get; set; }

    /// <summary>
    /// Gets or sets the total sugars in grams (g).
    /// </summary>
    public double? SugarsG { get; set; }

    /// <summary>
    /// Gets or sets the added sugars in grams (g).
    /// </summary>
    public double? AddedSugarsG { get; set; }

    /// <summary>
    /// Gets or sets the total fat content in grams (g).
    /// </summary>
    public double? FatG { get; set; }

    /// <summary>
    /// Gets or sets the cholesterol content in milligrams (mg).
    /// </summary>
    public double? CholesterolMg { get; set; }

    /// <summary>
    /// Gets or sets the monounsaturated fats in grams (g).
    /// </summary>
    public double? MonounsaturatedG { get; set; }

    /// <summary>
    /// Gets or sets the polyunsaturated fats in grams (g).
    /// </summary>
    public double? PolyunsaturatedG { get; set; }

    /// <summary>
    /// Gets or sets the saturated fats in grams (g).
    /// </summary>
    public double? SaturatedG { get; set; }

    /// <summary>
    /// Gets or sets the trans fats in grams (g).
    /// </summary>
    public double? TransFatsG { get; set; }

    /// <summary>
    /// Gets or sets the total omega-3 fatty acids in grams (g).
    /// </summary>
    public double? Omega3G { get; set; }

    /// <summary>
    /// Gets or sets the alpha-linolenic acid (ALA) in grams (g).
    /// </summary>
    public double? ALAG { get; set; }

    /// <summary>
    /// Gets or sets the docosahexaenoic acid (DHA) in grams (g).
    /// </summary>
    public double? DHAG { get; set; }

    /// <summary>
    /// Gets or sets the eicosapentaenoic acid (EPA) in grams (g).
    /// </summary>
    public double? EPAG { get; set; }

    /// <summary>
    /// Gets or sets the total omega-6 fatty acids in grams (g).
    /// </summary>
    public double? Omega6G { get; set; }

    /// <summary>
    /// Gets or sets the arachidonic acid (AA) in grams (g).
    /// </summary>
    public double? AAG { get; set; }

    /// <summary>
    /// Gets or sets the linoleic acid (LA) in grams (g).
    /// </summary>
    public double? LAG { get; set; }

    /// <summary>
    /// Gets or sets the cystine content in grams (g).
    /// </summary>
    public double? CystineG { get; set; }

    /// <summary>
    /// Gets or sets the histidine content in grams (g).
    /// </summary>
    public double? HistidineG { get; set; }

    /// <summary>
    /// Gets or sets the isoleucine content in grams (g).
    /// </summary>
    public double? IsoleucineG { get; set; }

    /// <summary>
    /// Gets or sets the leucine content in grams (g).
    /// </summary>
    public double? LeucineG { get; set; }

    /// <summary>
    /// Gets or sets the lysine content in grams (g).
    /// </summary>
    public double? LysineG { get; set; }

    /// <summary>
    /// Gets or sets the methionine content in grams (g).
    /// </summary>
    public double? MethionineG { get; set; }

    /// <summary>
    /// Gets or sets the phenylalanine content in grams (g).
    /// </summary>
    public double? PhenylalanineG { get; set; }

    /// <summary>
    /// Gets or sets the total protein content in grams (g).
    /// </summary>
    public double? ProteinG { get; set; }

    /// <summary>
    /// Gets or sets the threonine content in grams (g).
    /// </summary>
    public double? ThreonineG { get; set; }

    /// <summary>
    /// Gets or sets the tryptophan content in grams (g).
    /// </summary>
    public double? TryptophanG { get; set; }

    /// <summary>
    /// Gets or sets the tyrosine content in grams (g).
    /// </summary>
    public double? TyrosineG { get; set; }

    /// <summary>
    /// Gets or sets the valine content in grams (g).
    /// </summary>
    public double? ValineG { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the entry is completed.
    /// </summary>
    public bool Completed { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier for the data.
    /// </summary>
    public string DataUuid { get; set; }
}
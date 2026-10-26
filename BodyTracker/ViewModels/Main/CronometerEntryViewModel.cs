using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BodyTracker.ViewModels
{
    /// <summary>
    /// Represents the view model for managing daily cronometer nutritional entries, energy, macronutrients, minerals, vitamins, and amino acids.
    /// </summary>
    public partial class CronometerEntryViewModel : ObservableObject
    {
        /// <summary>
        /// Gets or sets the date associated with the cronometer entry.
        /// </summary>
        [ObservableProperty] private DateTime _entryDate = DateTime.Today;

        /// <summary>
        /// Gets or sets a value indicating whether the form data is valid.
        /// </summary>
        [ObservableProperty] private bool _isFormValid = true;

        /// <summary>
        /// Gets or sets the validation message describing any form errors.
        /// </summary>
        [ObservableProperty] private string _validationMessage = string.Empty;

        // --- Allgemein & Energie ---

        /// <summary>
        /// Gets or sets the energy in kilocalories (kcal).
        /// </summary>
        [ObservableProperty] private float? energyKcal;

        /// <summary>
        /// Gets or sets the energy in kilojoules (kJ).
        /// </summary>
        [ObservableProperty] private float? energyKj;

        // --- Makronährstoffe & Ballaststoffe ---

        /// <summary>
        /// Gets or sets the protein intake in grams.
        /// </summary>
        [ObservableProperty] private float? protein;

        /// <summary>
        /// Gets or sets the carbohydrate intake in grams.
        /// </summary>
        [ObservableProperty] private float? carbohydrates;

        /// <summary>
        /// Gets or sets the net carbohydrate intake in grams.
        /// </summary>
        [ObservableProperty] private float? netCarbs;

        /// <summary>
        /// Gets or sets the total fat intake in grams.
        /// </summary>
        [ObservableProperty] private float? fatTotal;

        /// <summary>
        /// Gets or sets the dietary fiber intake in grams.
        /// </summary>
        [ObservableProperty] private float? fiber;

        /// <summary>
        /// Gets or sets the starch intake in grams.
        /// </summary>
        [ObservableProperty] private float? starch;

        /// <summary>
        /// Gets or sets the total sugars intake in grams.
        /// </summary>
        [ObservableProperty] private float? sugars;

        /// <summary>
        /// Gets or sets the added sugars intake in grams.
        /// </summary>
        [ObservableProperty] private float? addedSugars;

        // --- Fettzusammensetzung ---

        /// <summary>
        /// Gets or sets the saturated fat intake in grams.
        /// </summary>
        [ObservableProperty] private float? saturatedFat;

        /// <summary>
        /// Gets or sets the monounsaturated fat intake in grams.
        /// </summary>
        [ObservableProperty] private float? monounsaturatedFat;

        /// <summary>
        /// Gets or sets the polyunsaturated fat intake in grams.
        /// </summary>
        [ObservableProperty] private float? polyunsaturatedFat;

        /// <summary>
        /// Gets or sets the omega-3 fatty acids intake in grams.
        /// </summary>
        [ObservableProperty] private float? omega3;

        /// <summary>
        /// Gets or sets the omega-6 fatty acids intake in grams.
        /// </summary>
        [ObservableProperty] private float? omega6;

        /// <summary>
        /// Gets or sets the trans fat intake in grams.
        /// </summary>
        [ObservableProperty] private float? transFat;

        /// <summary>
        /// Gets or sets the cholesterol intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? cholesterol;

        /// <summary>
        /// Gets or sets the calcium intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? calcium;

        /// <summary>
        /// Gets or sets the iron intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? iron;

        /// <summary>
        /// Gets or sets the magnesium intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? magnesium;

        /// <summary>
        /// Gets or sets the phosphorus intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? phosphorus;

        /// <summary>
        /// Gets or sets the potassium intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? potassium;

        /// <summary>
        /// Gets or sets the sodium intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? sodium;

        /// <summary>
        /// Gets or sets the zinc intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? zinc;

        /// <summary>
        /// Gets or sets the copper intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? copper;

        /// <summary>
        /// Gets or sets the manganese intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? manganese;

        /// <summary>
        /// Gets or sets the selenium intake in micrograms.
        /// </summary>
        [ObservableProperty] private float? selenium;

        /// <summary>
        /// Gets or sets the iodine intake in micrograms.
        /// </summary>
        [ObservableProperty] private float? iodine;

        /// <summary>
        /// Gets or sets the chromium intake in micrograms.
        /// </summary>
        [ObservableProperty] private float? chromium;

        /// <summary>
        /// Gets or sets the molybdenum intake in micrograms.
        /// </summary>
        [ObservableProperty] private float? molybdenum;

        // --- Vitamine ---

        /// <summary>
        /// Gets or sets the Vitamin A intake in micrograms.
        /// </summary>
        [ObservableProperty] private float? vitaminA;

        /// <summary>
        /// Gets or sets the Vitamin C intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? vitaminC;

        /// <summary>
        /// Gets or sets the Vitamin D intake in international units or micrograms.
        /// </summary>
        [ObservableProperty] private float? vitaminD;

        /// <summary>
        /// Gets or sets the Vitamin E intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? vitaminE;

        /// <summary>
        /// Gets or sets the Vitamin K intake in micrograms.
        /// </summary>
        [ObservableProperty] private float? vitaminK;

        /// <summary>
        /// Gets or sets the Vitamin B1 (Thiamine) intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? thiamineB1;

        /// <summary>
        /// Gets or sets the Vitamin B2 (Riboflavin) intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? riboflavinB2;

        /// <summary>
        /// Gets or sets the Vitamin B3 (Niacin) intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? niacinB3;

        /// <summary>
        /// Gets or sets the Vitamin B5 (Pantothenic Acid) intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? pantothenicAcidB5;

        /// <summary>
        /// Gets or sets the Vitamin B6 (Pyridoxine) intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? pyridoxineB6;

        /// <summary>
        /// Gets or sets the Vitamin B7 (Biotin) intake in micrograms.
        /// </summary>
        [ObservableProperty] private float? biotinB7;

        /// <summary>
        /// Gets or sets the Vitamin B9 (Folate) intake in micrograms.
        /// </summary>
        [ObservableProperty] private float? folateB9;

        /// <summary>
        /// Gets or sets the Vitamin B12 (Cobalamin) intake in micrograms.
        /// </summary>
        [ObservableProperty] private float? cobalaminB12;

        // --- Sonstiges & Elektrolyte ---

        /// <summary>
        /// Gets or sets the water intake in grams or milliliters.
        /// </summary>
        [ObservableProperty] private float? water;

        /// <summary>
        /// Gets or sets the caffeine intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? caffeine;

        /// <summary>
        /// Gets or sets the alcohol intake in grams.
        /// </summary>
        [ObservableProperty] private float? alcohol;

        /// <summary>
        /// Gets or sets the choline intake in milligrams.
        /// </summary>
        [ObservableProperty] private float? choline;

        // --- Aminosäuren ---

        /// <summary>
        /// Gets or sets the cystine intake in grams.
        /// </summary>
        [ObservableProperty] private float? cystine;

        /// <summary>
        /// Gets or sets the histidine intake in grams.
        /// </summary>
        [ObservableProperty] private float? histidine;

        /// <summary>
        /// Gets or sets the isoleucine intake in grams.
        /// </summary>
        [ObservableProperty] private float? isoleucine;

        /// <summary>
        /// Gets or sets the leucine intake in grams.
        /// </summary>
        [ObservableProperty] private float? leucine;

        /// <summary>
        /// Gets or sets the lysine intake in grams.
        /// </summary>
        [ObservableProperty] private float? lysine;

        /// <summary>
        /// Gets or sets the methionine intake in grams.
        /// </summary>
        [ObservableProperty] private float? methionine;

        /// <summary>
        /// Gets or sets the phenylalanine intake in grams.
        /// </summary>
        [ObservableProperty] private float? phenylalanine;

        /// <summary>
        /// Gets or sets the threonine intake in grams.
        /// </summary>
        [ObservableProperty] private float? threonine;

        /// <summary>
        /// Gets or sets the tryptophan intake in grams.
        /// </summary>
        [ObservableProperty] private float? tryptophan;

        /// <summary>
        /// Gets or sets the tyrosine intake in grams.
        /// </summary>
        [ObservableProperty] private float? tyrosine;

        /// <summary>
        /// Gets or sets the valine intake in grams.
        /// </summary>
        [ObservableProperty] private float? valine;
    }
}
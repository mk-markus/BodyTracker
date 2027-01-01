using BodyTracker.Models;
using BodyTracker.Services;
using BodyTracker.State;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace BodyTracker.ViewModels.Main
{
    /// <summary>
    /// Represents the view model responsible for managing and visualizing
    /// all Cronometer nutrition metrics using LiveCharts.
    /// </summary>
    public partial class CronometerNutritionChartViewModel : ObservableObject, IDisposable
    {
        #region Fields

        /// <summary>
        /// A private, read-only reference to the <see cref="DatabaseService"/>.
        /// This service acts as the primary data gateway for all persistence 
        /// operations initiated by the ViewModel.
        /// </summary>
        private readonly DatabaseService databaseService;

        /// <summary>
        /// A private list that holds all Cronometer food nutrition entry models.
        /// </summary>
        private List<CronometerFoodNutritionEntryModel> data = new();

        #endregion

        #region Chart Series

        #region General

        /// <summary>
        /// Gets or sets the chart series for daily calorie intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesCalories = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily alcohol intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesAlcohol = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily caffeine intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesCaffeine = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily oxalate intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesOxalate = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily phytate intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesPhytate = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily water intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesWater = Array.Empty<ISeries>();

        #endregion

        #region Vitamins

        /// <summary>
        /// Gets or sets the chart series for daily Vitamin B1 (Thiamine) intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesVitaminB1 = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily Vitamin B2 (Riboflavin) intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesVitaminB2 = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily Vitamin B3 (Niacin) intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesVitaminB3 = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily Vitamin B5 (Pantothenic Acid) intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesVitaminB5 = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily Vitamin B6 (Pyridoxine) intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesVitaminB6 = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily Vitamin B12 (Cobalamin) intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesVitaminB12 = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily folate intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesFolate = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily Vitamin A intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesVitaminA = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily Vitamin C intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesVitaminC = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily Vitamin D intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesVitaminD = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily Vitamin E intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesVitaminE = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily Vitamin K intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesVitaminK = Array.Empty<ISeries>();
        #endregion

        #region Minerals

        /// <summary>
        /// Gets or sets the chart series for daily calcium intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesCalcium = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily copper intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesCopper = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily iron intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesIron = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily magnesium intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesMagnesium = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily manganese intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesManganese = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily phosphorus intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesPhosphorus = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily potassium (Kalium) intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesKalium = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily selenium intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesSelenium = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily sodium (Natrium) intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesNatrium = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily zinc intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesZinc = Array.Empty<ISeries>();
        #endregion

        #region Carbohydrates

        /// <summary>
        /// Gets or sets the chart series for daily net carbohydrate intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesNetCarbs = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily total carbohydrate intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesCarbs = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily dietary fiber intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesFiber = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily insoluble fiber intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesInsolubleFiber = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily soluble fiber intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesSolubleFiber = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily starch intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesStarch = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily total sugar intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesSugars = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily added sugar intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesAddedSugars = Array.Empty<ISeries>();
        #endregion

        #region Fats

        /// <summary>
        /// Gets or sets the chart series for daily total fat intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesFat = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily cholesterol intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesCholesterol = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily monounsaturated fat intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesMonounsaturated = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily polyunsaturated fat intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesPolyunsaturated = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily saturated fat intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesSaturated = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily trans fat intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesTransFats = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily total omega-3 fatty acid intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesOmega3 = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily alpha-linolenic acid (ALA) intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesALA = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily docosahexaenoic acid (DHA) intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesDHA = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily eicosapentaenoic acid (EPA) intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesEPA = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily total omega-6 fatty acid intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesOmega6 = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily arachidonic acid (AA) intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesAA = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily linoleic acid (LA) intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesLA = Array.Empty<ISeries>();

        #endregion

        #region Amino Acids

        /// <summary>
        /// Gets or sets the chart series for daily cystine intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesCystine = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily histidine intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesHistidine = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily isoleucine intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesIsoleucine = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily leucine intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesLeucine = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily lysine intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesLysine = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily methionine intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesMethionine = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily phenylalanine intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesPhenylalanine = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily protein intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesProtein = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily threonine intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesThreonine = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily tryptophan intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesTryptophan = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily tyrosine intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesTyrosine = Array.Empty<ISeries>();

        /// <summary>
        /// Gets or sets the chart series for daily valine intake.
        /// </summary>
        [ObservableProperty] private ISeries[] seriesValine = Array.Empty<ISeries>();
        #endregion

        #endregion

        #region X Axes

        #region General

        /// <summary>
        /// Gets or sets the X-axis collection for the daily calorie intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesCalories = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily alcohol intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesAlcohol = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily caffeine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesCaffeine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily oxalate intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesOxalate = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily phytate intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesPhytate = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily water intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesWater = Array.Empty<ICartesianAxis>();

        #endregion

        #region Vitamins

        /// <summary>
        /// Gets or sets the X-axis collection for the daily Vitamin B1 (Thiamine) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesVitaminB1 = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily Vitamin B2 (Riboflavin) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesVitaminB2 = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily Vitamin B3 (Niacin) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesVitaminB3 = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily Vitamin B5 (Pantothenic Acid) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesVitaminB5 = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily Vitamin B6 (Pyridoxine) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesVitaminB6 = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily Vitamin B12 (Cobalamin) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesVitaminB12 = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily folate intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesFolate = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily Vitamin A intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesVitaminA = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily Vitamin C intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesVitaminC = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily Vitamin D intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesVitaminD = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily Vitamin E intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesVitaminE = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily Vitamin K intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesVitaminK = Array.Empty<ICartesianAxis>();

        #endregion

        #region Minerals

        /// <summary>
        /// Gets or sets the X-axis collection for the daily calcium intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesCalcium = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily copper intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesCopper = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily iron intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesIron = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily magnesium intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesMagnesium = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily manganese intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesManganese = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily phosphorus intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesPhosphorus = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily potassium (Kalium) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesKalium = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily selenium intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesSelenium = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily sodium (Natrium) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesNatrium = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily zinc intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesZinc = Array.Empty<ICartesianAxis>();

        // Carbohydrates

        /// <summary>
        /// Gets or sets the X-axis collection for the daily net carbohydrate intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesNetCarbs = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily total carbohydrate intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesCarbs = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily dietary fiber intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesFiber = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily insoluble fiber intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesInsolubleFiber = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily soluble fiber intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesSolubleFiber = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily starch intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesStarch = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily total sugar intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesSugars = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily added sugar intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesAddedSugars = Array.Empty<ICartesianAxis>();

        #endregion

        #region Fats

        /// <summary>
        /// Gets or sets the X-axis collection for the daily total fat intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesFat = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily cholesterol intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesCholesterol = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily monounsaturated fat intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesMonounsaturated = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily polyunsaturated fat intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesPolyunsaturated = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily saturated fat intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesSaturated = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily trans fat intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesTransFats = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily total omega-3 fatty acid intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesOmega3 = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily alpha-linolenic acid (ALA) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesALA = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily docosahexaenoic acid (DHA) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesDHA = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily eicosapentaenoic acid (EPA) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesEPA = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily total omega-6 fatty acid intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesOmega6 = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily arachidonic acid (AA) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesAA = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily linoleic acid (LA) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesLA = Array.Empty<ICartesianAxis>();

        #endregion

        #region Amino Acids

        /// <summary>
        /// Gets or sets the X-axis collection for the daily cystine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesCystine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily histidine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesHistidine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily isoleucine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesIsoleucine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily leucine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesLeucine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily lysine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesLysine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily methionine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesMethionine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily phenylalanine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesPhenylalanine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily protein intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesProtein = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily threonine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesThreonine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily tryptophan intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesTryptophan = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily tyrosine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesTyrosine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the X-axis collection for the daily valine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] xAxesValine = Array.Empty<ICartesianAxis>();

        #endregion

        #endregion

        #region Y Axes

        #region General

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily calorie intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesCalories = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily alcohol intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesAlcohol = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily caffeine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesCaffeine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily oxalate intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesOxalate = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily phytate intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesPhytate = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily water intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesWater = Array.Empty<ICartesianAxis>();

        #endregion

        #region Vitamins

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily Vitamin B1 (Thiamine) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesVitaminB1 = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily Vitamin B2 (Riboflavin) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesVitaminB2 = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily Vitamin B3 (Niacin) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesVitaminB3 = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily Vitamin B5 (Pantothenic Acid) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesVitaminB5 = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily Vitamin B6 (Pyridoxine) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesVitaminB6 = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily Vitamin B12 (Cobalamin) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesVitaminB12 = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily folate intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesFolate = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily Vitamin A intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesVitaminA = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily Vitamin C intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesVitaminC = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily Vitamin D intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesVitaminD = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily Vitamin E intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesVitaminE = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily Vitamin K intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesVitaminK = Array.Empty<ICartesianAxis>();

        #endregion

        #region Minerals

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily calcium intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesCalcium = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily copper intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesCopper = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily iron intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesIron = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily magnesium intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesMagnesium = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily manganese intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesManganese = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily phosphorus intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesPhosphorus = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily potassium (Kalium) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesKalium = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily selenium intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesSelenium = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily sodium (Natrium) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesNatrium = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily zinc intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesZinc = Array.Empty<ICartesianAxis>();

        #endregion

        #region Carbohydrates

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily net carbohydrate intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesNetCarbs = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily total carbohydrate intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesCarbs = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily dietary fiber intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesFiber = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily insoluble fiber intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesInsolubleFiber = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily soluble fiber intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesSolubleFiber = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily starch intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesStarch = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily total sugar intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesSugars = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily added sugar intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesAddedSugars = Array.Empty<ICartesianAxis>();

        #endregion

        #region Fats

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily total fat intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesFat = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily cholesterol intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesCholesterol = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily monounsaturated fat intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesMonounsaturated = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily polyunsaturated fat intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesPolyunsaturated = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily saturated fat intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesSaturated = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily trans fat intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesTransFats = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily total omega-3 fatty acid intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesOmega3 = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily alpha-linolenic acid (ALA) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesALA = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily docosahexaenoic acid (DHA) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesDHA = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily eicosapentaenoic acid (EPA) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesEPA = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily total omega-6 fatty acid intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesOmega6 = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily arachidonic acid (AA) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesAA = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily linoleic acid (LA) intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesLA = Array.Empty<ICartesianAxis>();

        #endregion

        #region Amino Acids

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily cystine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesCystine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily histidine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesHistidine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily isoleucine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesIsoleucine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily leucine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesLeucine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily lysine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesLysine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily methionine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesMethionine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily phenylalanine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesPhenylalanine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily protein intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesProtein = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily threonine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesThreonine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily tryptophan intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesTryptophan = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily tyrosine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesTyrosine = Array.Empty<ICartesianAxis>();

        /// <summary>
        /// Gets or sets the Y-axis collection for the daily valine intake chart.
        /// </summary>
        [ObservableProperty] private ICartesianAxis[] yAxesValine = Array.Empty<ICartesianAxis>();

        #endregion

        #endregion

        #region Visibility

        #region General

        /// <summary>
        /// Gets or sets a value indicating whether the calorie intake series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showCalories = true;

        /// <summary>
        /// Gets or sets a value indicating whether the calorie intake trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showCaloriesTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the alcohol intake series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showAlcohol = true;

        /// <summary>
        /// Gets or sets a value indicating whether the alcohol intake trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showAlcoholTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the caffeine intake series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showCaffeine = true;

        /// <summary>
        /// Gets or sets a value indicating whether the caffeine intake trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showCaffeineTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the oxalate intake series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showOxalate = true;

        /// <summary>
        /// Gets or sets a value indicating whether the oxalate intake trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showOxalateTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the phytate intake series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showPhytate = true;

        /// <summary>
        /// Gets or sets a value indicating whether the phytate intake trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showPhytateTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the water intake series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showWater = true;

        /// <summary>
        /// Gets or sets a value indicating whether the water intake trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showWaterTrend = false;

        #endregion

        #region Vitamins

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin B1 (Thiamine) series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminB1 = true;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin B1 (Thiamine) trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminB1Trend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin B2 (Riboflavin) series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminB2 = true;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin B2 (Riboflavin) trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminB2Trend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin B3 (Niacin) series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminB3 = true;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin B3 (Niacin) trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminB3Trend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin B5 (Pantothenic Acid) series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminB5 = true;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin B5 (Pantothenic Acid) trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminB5Trend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin B6 (Pyridoxine) series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminB6 = true;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin B6 (Pyridoxine) trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminB6Trend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin B12 (Cobalamin) series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminB12 = true;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin B12 (Cobalamin) trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminB12Trend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the folate series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showFolate = true;

        /// <summary>
        /// Gets or sets a value indicating whether the folate trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showFolateTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin A series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminA = true;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin A trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminATrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin C series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminC = true;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin C trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminCTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin D series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminD = true;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin D trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminDTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin E series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminE = true;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin E trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminETrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin K series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminK = true;

        /// <summary>
        /// Gets or sets a value indicating whether the Vitamin K trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showVitaminKTrend = false;

        #endregion

        #region Minerals

        /// <summary>
        /// Gets or sets a value indicating whether the calcium series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showCalcium = true;

        /// <summary>
        /// Gets or sets a value indicating whether the calcium trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showCalciumTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the copper series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showCopper = true;

        /// <summary>
        /// Gets or sets a value indicating whether the copper trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showCopperTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the iron series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showIron = true;

        /// <summary>
        /// Gets or sets a value indicating whether the iron trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showIronTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the magnesium series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showMagnesium = true;

        /// <summary>
        /// Gets or sets a value indicating whether the magnesium trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showMagnesiumTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the manganese series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showManganese = true;

        /// <summary>
        /// Gets or sets a value indicating whether the manganese trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showManganeseTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the phosphorus series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showPhosphorus = true;

        /// <summary>
        /// Gets or sets a value indicating whether the phosphorus trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showPhosphorusTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the potassium (Kalium) series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showKalium = true;

        /// <summary>
        /// Gets or sets a value indicating whether the potassium (Kalium) trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showKaliumTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the selenium series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showSelenium = true;

        /// <summary>
        /// Gets or sets a value indicating whether the selenium trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showSeleniumTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the sodium (Natrium) series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showNatrium = true;

        /// <summary>
        /// Gets or sets a value indicating whether the sodium (Natrium) trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showNatriumTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the zinc series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showZinc = true;

        /// <summary>
        /// Gets or sets a value indicating whether the zinc trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showZincTrend = false;

        #endregion

        #region Carbohydrates

        /// <summary>
        /// Gets or sets a value indicating whether the net carbohydrates series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showNetCarbs = true;

        /// <summary>
        /// Gets or sets a value indicating whether the net carbohydrates trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showNetCarbsTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the total carbohydrates series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showCarbs = true;

        /// <summary>
        /// Gets or sets a value indicating whether the total carbohydrates trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showCarbsTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the dietary fiber series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showFiber = true;

        /// <summary>
        /// Gets or sets a value indicating whether the dietary fiber trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showFiberTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the insoluble fiber series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showInsolubleFiber = true;

        /// <summary>
        /// Gets or sets a value indicating whether the insoluble fiber trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showInsolubleFiberTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the soluble fiber series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showSolubleFiber = true;

        /// <summary>
        /// Gets or sets a value indicating whether the soluble fiber trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showSolubleFiberTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the starch series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showStarch = true;

        /// <summary>
        /// Gets or sets a value indicating whether the starch trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showStarchTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the total sugars series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showSugars = true;

        /// <summary>
        /// Gets or sets a value indicating whether the total sugars trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showSugarsTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the added sugars series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showAddedSugars = true;

        /// <summary>
        /// Gets or sets a value indicating whether the added sugars trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showAddedSugarsTrend = false;

        #endregion

        #region Fats

        /// <summary>
        /// Gets or sets a value indicating whether the total fat series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showFat = true;

        /// <summary>
        /// Gets or sets a value indicating whether the total fat trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showFatTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the cholesterol series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showCholesterol = true;

        /// <summary>
        /// Gets or sets a value indicating whether the cholesterol trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showCholesterolTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the monounsaturated fat series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showMonounsaturated = true;

        /// <summary>
        /// Gets or sets a value indicating whether the monounsaturated fat trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showMonounsaturatedTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the polyunsaturated fat series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showPolyunsaturated = true;

        /// <summary>
        /// Gets or sets a value indicating whether the polyunsaturated fat trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showPolyunsaturatedTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the saturated fat series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showSaturated = true;

        /// <summary>
        /// Gets or sets a value indicating whether the saturated fat trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showSaturatedTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the trans fats series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showTransFats = true;

        /// <summary>
        /// Gets or sets a value indicating whether the trans fats trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showTransFatsTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the total omega-3 fatty acids series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showOmega3 = true;

        /// <summary>
        /// Gets or sets a value indicating whether the total omega-3 fatty acids trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showOmega3Trend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the alpha-linolenic acid (ALA) series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showALA = true;

        /// <summary>
        /// Gets or sets a value indicating whether the alpha-linolenic acid (ALA) trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showALATrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the docosahexaenoic acid (DHA) series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showDHA = true;

        /// <summary>
        /// Gets or sets a value indicating whether the docosahexaenoic acid (DHA) trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showDHATrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the eicosapentaenoic acid (EPA) series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showEPA = true;

        /// <summary>
        /// Gets or sets a value indicating whether the eicosapentaenoic acid (EPA) trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showEPATrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the total omega-6 fatty acids series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showOmega6 = true;

        /// <summary>
        /// Gets or sets a value indicating whether the total omega-6 fatty acids trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showOmega6Trend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the arachidonic acid (AA) series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showAA = true;

        /// <summary>
        /// Gets or sets a value indicating whether the arachidonic acid (AA) trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showAATrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the linoleic acid (LA) series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showLA = true;

        /// <summary>
        /// Gets or sets a value indicating whether the linoleic acid (LA) trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showLATrend = false;

        #endregion

        #region Amino Acids

        /// <summary>
        /// Gets or sets a value indicating whether the cystine series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showCystine = true;

        /// <summary>
        /// Gets or sets a value indicating whether the cystine trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showCystineTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the histidine series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showHistidine = true;

        /// <summary>
        /// Gets or sets a value indicating whether the histidine trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showHistidineTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the isoleucine series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showIsoleucine = true;

        /// <summary>
        /// Gets or sets a value indicating whether the isoleucine trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showIsoleucineTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the leucine series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showLeucine = true;

        /// <summary>
        /// Gets or sets a value indicating whether the leucine trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showLeucineTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the lysine series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showLysine = true;

        /// <summary>
        /// Gets or sets a value indicating whether the lysine trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showLysineTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the methionine series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showMethionine = true;

        /// <summary>
        /// Gets or sets a value indicating whether the methionine trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showMethionineTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the phenylalanine series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showPhenylalanine = true;

        /// <summary>
        /// Gets or sets a value indicating whether the phenylalanine trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showPhenylalanineTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the protein series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showProtein = true;

        /// <summary>
        /// Gets or sets a value indicating whether the protein trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showProteinTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the threonine series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showThreonine = true;

        /// <summary>
        /// Gets or sets a value indicating whether the threonine trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showThreonineTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the tryptophan series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showTryptophan = true;

        /// <summary>
        /// Gets or sets a value indicating whether the tryptophan trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showTryptophanTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the tyrosine series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showTyrosine = true;

        /// <summary>
        /// Gets or sets a value indicating whether the tyrosine trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showTyrosineTrend = false;

        /// <summary>
        /// Gets or sets a value indicating whether the valine series is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showValine = true;

        /// <summary>
        /// Gets or sets a value indicating whether the valine trend line is visible in the chart.
        /// </summary>
        [ObservableProperty] private bool showValineTrend = false;

        #endregion

        #endregion

        #region Date Filtering

        /// <summary>
        /// Gets or sets the start date of the filtering window for chart data.
        /// </summary>
        [ObservableProperty]
        private DateTime startDate;

        /// <summary>
        /// Gets or sets the end date of the filtering window for chart data.
        /// </summary>
        [ObservableProperty]
        private DateTime endDate;

        /// <summary>The earliest recorded measurement date available in the dataset.</summary>
        public DateTime minMeasurementsDate;

        /// <summary>The latest recorded measurement date available in the dataset.</summary>
        public DateTime maxMeasurementsDate;

        #endregion

        #region Commands

        /// <summary>Gets the command to refresh chart data from the database.</summary>
        public IAsyncRelayCommand CommandRefreshAsync { get; }

        /// <summary>Gets the command to reload and recompute all chart views.</summary>
        public IAsyncRelayCommand CommandReloadChartsAsync { get; }

        /// <summary>Gets the command to set the date filter to the current year.</summary>
        public IRelayCommand CommandSetActualYear { get; }

        /// <summary>Gets the command to set the date filter to the current month.</summary>
        public IRelayCommand CommandSetActualMonth { get; }

        /// <summary>Gets the command to set the date filter to the current calendar week.</summary>
        public IRelayCommand CommandSetActualWeek { get; }

        /// <summary>Gets the command to expand the date filter to show all available data records.</summary>
        public IRelayCommand CommandShowAllData { get; }

        #endregion

        /// <summary>
        /// Gets or sets the fraction parameter used for Local Regression (LOESS) smoothing curves.
        /// </summary>
        [ObservableProperty] private double loessFraction = 0.5;

        /// <summary>
        /// Specifies the thickness of the stroke.
        /// </summary>
        private static int strokeThickness = 2;

        /// <summary>
        /// Specifies the size of the geometry.
        /// </summary>
        private static int geometrySize = 0;

        /// <summary>
        /// Specifies whether the trend line legend is visible.
        /// </summary>
        private static bool isTrendLineLegendVisible = false;

        /// <summary>
        /// Specifies whether this is the first time the chart is being loaded.
        /// </summary>
        private bool firstLoad = true;

        /// <summary>
        /// Specifies whether chart reloads are temporarily suppressed.
        /// </summary>
        private bool suppressReload;

        /// <summary>
        /// Specifies the semaphore used to synchronize chart reload operations.
        /// </summary>
        private readonly SemaphoreSlim reloadLock = new(1, 1);


        #region Properties

        /// <summary>
        /// Specifies the general informational or error message.
        /// </summary>
        private string generalInfoMessage = "";

        /// <summary>
        /// Specifies the general informational or error message, dispatching notifications via <see cref="WeakReferenceMessenger"/>.
        /// </summary>
        public string GeneralInfoMessage
        {
            get => generalInfoMessage;
            set
            {
                generalInfoMessage = value;

                WeakReferenceMessenger.Default.Send(
                    new DatabaseErrorMessage(generalInfoMessage));
            }
        }

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the Cronometer nutrition chart view model.
        /// </summary>
        public CronometerNutritionChartViewModel(DatabaseService db)
        {
            databaseService = db;

            CommandReloadChartsAsync = new AsyncRelayCommand(ReloadChartAsync);

            CommandSetActualYear = new RelayCommand(SetActualYear);

            CommandSetActualMonth = new RelayCommand(SetActualMonth);

            CommandSetActualWeek = new RelayCommand(SetActualWeek);

            CommandShowAllData = new RelayCommand(ShowAllData);

            CommandRefreshAsync = new AsyncRelayCommand(RefreshChartDataAsync);

            _ = RefreshChartDataAsync();
        }

        #endregion

        #region Database

        /// <summary>
        /// Retrieves Cronometer nutrition records from the database.
        /// </summary>
        private async Task RefreshChartDataAsync()
        {
            try
            {
                data = await databaseService.GetCronometerFoodInfoSqlAsync(AppState.SelectedPersonId);

                await ReloadChartAsync();
            }
            catch (Exception ex)
            {
                GeneralInfoMessage = ex.Message;
            }
        }

        #endregion

        #region Property Changes

        /// <summary>
        /// Called when the start date property changes to trigger a chart reload unless suppressed.
        /// </summary>
        /// <param name="value">The new start date value.</param>
        partial void OnStartDateChanged(DateTime value)
        {
            if (suppressReload) return;
            _ = ReloadChartAsync();
        }

        /// <summary>
        /// Called when the end date property changes to trigger a chart reload unless suppressed.
        /// </summary>
        /// <param name="value">The new end date value.</param>
        partial void OnEndDateChanged(DateTime value)
        {
            if (suppressReload) return;
            _ = ReloadChartAsync();
        }

        #endregion

        #region Chart Creation

        /// <summary>
        /// Asynchronously reloads all Cronometer nutrition charts
        /// using the current date range and visibility settings.
        /// </summary>
        /// <returns>
        /// A task representing the asynchronous chart reload operation.
        /// </returns>
        public async Task ReloadChartAsync()
        {
            if (!await reloadLock.WaitAsync(0))
                return;

            try
            {
                if (data == null || data.Count == 0)
                {
                    ClearAllCharts();
                    return;
                }

                minMeasurementsDate = data.Min(x => x.Date.Date);
                maxMeasurementsDate = data.Max(x => x.Date.Date);

                if (firstLoad)
                {
                    suppressReload = true;

                    StartDate = DateTime.Today.AddMonths(-3);
                    EndDate = DateTime.Today;

                    suppressReload = false;
                    firstLoad = false;
                }

                var source = data
                    .Where(x =>
                        x.Date.Date >= StartDate.Date &&
                        x.Date.Date <= EndDate.Date)
                    .OrderBy(x => x.Date)
                    .ToList();

                // Generate every chart using the shared template.
                var results = await Task.Run(() =>
                {
                    return chartDefinitions
                        .Select(definition =>
                        {
                            bool showValues = GetVisibility(
                                "Show" + definition.Name,
                                true);

                            bool showTrend = GetVisibility(
                                "Show" + definition.Name + "Trend",
                                false);

                            var result =
                                ChartTemplateService.CreateCronometerNutritionChart(
                                    StartDate,
                                    EndDate,
                                    source,
                                    definition.Name,
                                    definition.Unit,
                                    definition.Color,
                                    definition.ValueSelector,
                                    isTrendLineLegendVisible,
                                    strokeThickness,
                                    geometrySize,
                                    LoessFraction,
                                    showValues,
                                    showTrend);

                            return (definition.Name, Result: result);
                        })
                        .ToList();
                });

                // Update the observable chart properties.
                foreach (var item in results)
                {
                    SetChartProperty(
                        "Series" + item.Name,
                        item.Result.Series);

                    SetChartProperty(
                        "XAxes" + item.Name,
                        item.Result.XAxis);

                    SetChartProperty(
                        "YAxes" + item.Name,
                        item.Result.YAxis);
                }
            }
            catch (Exception ex)
            {
                GeneralInfoMessage =
                    $"Error refreshing Cronometer nutrition charts: {ex.Message}";
            }
            finally
            {
                reloadLock.Release();
            }
        }

        /// <summary>
        /// Gets the current visibility setting of a chart property.
        /// </summary>
        /// <param name="propertyName">The name of the visibility property.</param>
        /// <param name="defaultValue">The fallback value.</param>
        /// <returns>The current visibility setting.</returns>
        private bool GetVisibility(
            string propertyName,
            bool defaultValue)
        {
            var property = GetType().GetProperty(propertyName);

            if (property == null)
                return defaultValue;

            return property.GetValue(this) is bool value
                ? value
                : defaultValue;
        }

        /// <summary>
        /// Updates a chart property using its generated property name.
        /// </summary>
        /// <param name="propertyName">The property name.</param>
        /// <param name="value">The value to assign.</param>
        private void SetChartProperty(
            string propertyName,
            object value)
        {
            var property = GetType().GetProperty(propertyName);

            if (property == null)
            {
                throw new InvalidOperationException(
                    $"Chart property '{propertyName}' was not found.");
            }

            property.SetValue(this, value);
        }

        /// <summary>
        /// Clears all chart series when no nutrition data is available.
        /// </summary>
        private void ClearAllCharts()
        {
            foreach (var definition in chartDefinitions)
            {
                SetChartProperty(
                    "Series" + definition.Name,
                    Array.Empty<ISeries>());

                SetChartProperty(
                    "XAxes" + definition.Name,
                    Array.Empty<ICartesianAxis>());

                SetChartProperty(
                    "YAxes" + definition.Name,
                    Array.Empty<ICartesianAxis>());
            }
        }

        #endregion

        #region Cronometer Chart Definitions

        private sealed record CronometerChartDefinition(
            string Name,
            string Unit,
            SKColor Color,
            Func<CronometerFoodNutritionEntryModel, double?> ValueSelector);

        private static readonly IReadOnlyList<CronometerChartDefinition>
            chartDefinitions = new List<CronometerChartDefinition>
            {
                // General
                new("Calories", "kcal", SKColors.OrangeRed, x => x.EnergyKcal),
                new("Alcohol", "g", SKColors.SlateBlue, x => x.AlcoholG),
                new("Caffeine", "mg", SKColors.SaddleBrown, x => x.CaffeineMg),
                new("Oxalate", "mg", SKColors.DarkOliveGreen, x => x.OxalateMg),
                new("Phytate", "mg", SKColors.Olive, x => x.PhytateMg),
                new("Water", "g", SKColors.DodgerBlue, x => x.WaterG),

                // Vitamins
                new("VitaminB1", "mg", SKColors.Goldenrod, x => x.B1ThiamineMg),
                new("VitaminB2", "mg", SKColors.Gold, x => x.B2RiboflavinMg),
                new("VitaminB3", "mg", SKColors.DarkOrange, x => x.B3NiacinMg),
                new("VitaminB5", "mg", SKColors.Coral, x => x.B5PantothenicAcidMg),
                new("VitaminB6", "mg", SKColors.IndianRed, x => x.B6PyridoxineMg),
                new("VitaminB12", "µg", SKColors.Crimson, x => x.B12CobalaminUg),
                new("Folate", "µg", SKColors.MediumVioletRed, x => x.FolateUg),
                new("VitaminA", "µg", SKColors.DarkOrange, x => x.VitaminAUg),
                new("VitaminC", "mg", SKColors.Gold, x => x.VitaminCMg),
                new("VitaminD", "IU", SKColors.Orange, x => x.VitaminDIU),
                new("VitaminE", "mg", SKColors.YellowGreen, x => x.VitaminEMg),
                new("VitaminK", "µg", SKColors.ForestGreen, x => x.VitaminKUg),

                // Minerals
                new("Calcium", "mg", SKColors.SteelBlue, x => x.CalciumMg),
                new("Copper", "mg", SKColors.Peru, x => x.CopperMg),
                new("Iron", "mg", SKColors.SaddleBrown, x => x.IronMg),
                new("Magnesium", "mg", SKColors.MediumSeaGreen, x => x.MagnesiumMg),
                new("Manganese", "mg", SKColors.DarkKhaki, x => x.ManganeseMg),
                new("Phosphorus", "mg", SKColors.RoyalBlue, x => x.PhosphorusMg),
                new("Kalium", "mg", SKColors.Teal, x => x.PotassiumMg),
                new("Selenium", "µg", SKColors.DarkCyan, x => x.SeleniumUg),
                new("Natrium", "mg", SKColors.MediumPurple, x => x.SodiumMg),
                new("Zinc", "mg", SKColors.DarkSlateBlue, x => x.ZincMg),

                // Carbohydrates
                new("NetCarbs", "g", SKColors.DarkGoldenrod, x => x.NetCarbsG),
                new("Carbs", "g", SKColors.Goldenrod, x => x.CarbsG),
                new("Fiber", "g", SKColors.ForestGreen, x => x.FiberG),
                new("InsolubleFiber", "g", SKColors.DarkGreen, x => x.InsolubleFiberG),
                new("SolubleFiber", "g", SKColors.SeaGreen, x => x.SolubleFiberG),
                new("Starch", "g", SKColors.DarkOrange, x => x.StarchG),
                new("Sugars", "g", SKColors.HotPink, x => x.SugarsG),
                new("AddedSugars", "g", SKColors.DeepPink, x => x.AddedSugarsG),

                // Fats
                new("Fat", "g", SKColors.ForestGreen, x => x.FatG),
                new("Cholesterol", "mg", SKColors.DarkRed, x => x.CholesterolMg),
                new("Monounsaturated", "g", SKColors.OliveDrab, x => x.MonounsaturatedG),
                new("Polyunsaturated", "g", SKColors.MediumSeaGreen, x => x.PolyunsaturatedG),
                new("Saturated", "g", SKColors.IndianRed, x => x.SaturatedG),
                new("TransFats", "g", SKColors.Firebrick, x => x.TransFatsG),
                new("Omega3", "g", SKColors.DodgerBlue, x => x.Omega3G),
                new("ALA", "g", SKColors.CornflowerBlue, x => x.ALAG),
                new("DHA", "g", SKColors.RoyalBlue, x => x.DHAG),
                new("EPA", "g", SKColors.SteelBlue, x => x.EPAG),
                new("Omega6", "g", SKColors.OrangeRed, x => x.Omega6G),
                new("AA", "g", SKColors.Orange, x => x.AAG),
                new("LA", "g", SKColors.DarkOrange, x => x.LAG),

                // Amino Acids
                new("Cystine", "g", SKColors.MediumPurple, x => x.CystineG),
                new("Histidine", "g", SKColors.SlateBlue, x => x.HistidineG),
                new("Isoleucine", "g", SKColors.DodgerBlue, x => x.IsoleucineG),
                new("Leucine", "g", SKColors.RoyalBlue, x => x.LeucineG),
                new("Lysine", "g", SKColors.DarkCyan, x => x.LysineG),
                new("Methionine", "g", SKColors.Teal, x => x.MethionineG),
                new("Phenylalanine", "g", SKColors.DarkOrchid, x => x.PhenylalanineG),
                new("Protein", "g", SKColors.Crimson, x => x.ProteinG),
                new("Threonine", "g", SKColors.MediumVioletRed, x => x.ThreonineG),
                new("Tryptophan", "g", SKColors.DarkMagenta, x => x.TryptophanG),
                new("Tyrosine", "g", SKColors.Indigo, x => x.TyrosineG),
                new("Valine", "g", SKColors.MediumSlateBlue, x => x.ValineG)
            };

        #endregion

        #region Date Filters

        /// <summary>
        /// Sets the date filter range to cover the current calendar year.
        /// </summary>
        private void SetActualYear()
        {
            StartDate = new DateTime(DateTime.Today.Year, 1, 1);
            EndDate = DateTime.Today;
        }

        /// <summary>
        /// Sets the date filter range to cover the current calendar month.
        /// </summary>
        private void SetActualMonth()
        {
            StartDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            EndDate = DateTime.Today;
        }

        /// <summary>
        /// Sets the date filter range to cover the current calendar week starting from Monday.
        /// </summary>
        private void SetActualWeek()
        {
            var today = DateTime.Today;
            int diff = (int)today.DayOfWeek - (int)DayOfWeek.Monday;
            if (diff < 0) diff += 7;

            StartDate = today.AddDays(-diff);
            EndDate = StartDate.AddDays(6);
        }

        /// <summary>
        /// Expands the date filter range to encompass all available measurement records.
        /// </summary>
        private void ShowAllData()
        {
            StartDate = minMeasurementsDate;
            EndDate = maxMeasurementsDate;
        }

        #endregion

        #region Disposal Pattern

        private bool disposed = false;

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposed)
                return;

            disposed = true;

            if (disposing)
            {
                Debug.WriteLine(
                    $"{GetType().Name} Disposing managed resources");

                WeakReferenceMessenger.Default.UnregisterAll(this);

                // Dispose databaseService only if this view model owns it.
            }
        }

        #endregion
    }
}
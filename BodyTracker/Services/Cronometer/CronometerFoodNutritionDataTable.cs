using System;
using System.Collections.Generic;
using System.Data;

namespace BodyTracker.Services.Cronometer
{
    public static class CronometerFoodNutritionDataTable
    {
        /// <summary>
        /// Creates and populates a <see cref="DataTable"/> containing Cronometer
        /// nutrition records for a specific person.
        /// </summary>
        /// <param name="personId">The unique identifier of the person.</param>
        /// <param name="nutritionEntries">The collection of Cronometer nutrition records.</param>
        /// <returns>A populated <see cref="DataTable"/> ready for database operations or bulk inserts.</returns>
        public static DataTable CreateCronometerNutritionDataTable(
            int personId,
            IEnumerable<CronometerFoodNutritionEntryModel> nutritionEntries)
        {
            var table = new DataTable();

            // Exact parameter names and order as defined in GetCronometerNutritionInsertSql().
            // The auto-increment primary key is intentionally excluded.

            // General
            table.Columns.Add("PersonId", typeof(int));
            table.Columns.Add("EntryDate", typeof(DateTime));
            table.Columns.Add("UpdateDate", typeof(DateTime));
            table.Columns.Add("EnergyKcal", typeof(double));
            table.Columns.Add("AlcoholG", typeof(double));
            table.Columns.Add("CaffeineMg", typeof(double));
            table.Columns.Add("OxalateMg", typeof(double));
            table.Columns.Add("PhytateMg", typeof(double));
            table.Columns.Add("WaterG", typeof(double));

            // Vitamins
            table.Columns.Add("B1ThiamineMg", typeof(double));
            table.Columns.Add("B2RiboflavinMg", typeof(double));
            table.Columns.Add("B3NiacinMg", typeof(double));
            table.Columns.Add("B5PantothenicAcidMg", typeof(double));
            table.Columns.Add("B6PyridoxineMg", typeof(double));
            table.Columns.Add("B12CobalaminUg", typeof(double));
            table.Columns.Add("FolateUg", typeof(double));
            table.Columns.Add("VitaminAUg", typeof(double));
            table.Columns.Add("VitaminCMg", typeof(double));
            table.Columns.Add("VitaminDIU", typeof(double));
            table.Columns.Add("VitaminEMg", typeof(double));
            table.Columns.Add("VitaminKUg", typeof(double));

            // Minerals
            table.Columns.Add("CalciumMg", typeof(double));
            table.Columns.Add("CopperMg", typeof(double));
            table.Columns.Add("IronMg", typeof(double));
            table.Columns.Add("MagnesiumMg", typeof(double));
            table.Columns.Add("ManganeseMg", typeof(double));
            table.Columns.Add("PhosphorusMg", typeof(double));
            table.Columns.Add("PotassiumMg", typeof(double));
            table.Columns.Add("SeleniumUg", typeof(double));
            table.Columns.Add("SodiumMg", typeof(double));
            table.Columns.Add("ZincMg", typeof(double));

            // Carbohydrates
            table.Columns.Add("NetCarbsG", typeof(double));
            table.Columns.Add("CarbsG", typeof(double));
            table.Columns.Add("FiberG", typeof(double));
            table.Columns.Add("InsolubleFiberG", typeof(double));
            table.Columns.Add("SolubleFiberG", typeof(double));
            table.Columns.Add("StarchG", typeof(double));
            table.Columns.Add("SugarsG", typeof(double));
            table.Columns.Add("AddedSugarsG", typeof(double));

            // Fats
            table.Columns.Add("FatG", typeof(double));
            table.Columns.Add("CholesterolMg", typeof(double));
            table.Columns.Add("MonounsaturatedG", typeof(double));
            table.Columns.Add("PolyunsaturatedG", typeof(double));
            table.Columns.Add("SaturatedG", typeof(double));
            table.Columns.Add("TransFatsG", typeof(double));
            table.Columns.Add("Omega3G", typeof(double));
            table.Columns.Add("ALAG", typeof(double));
            table.Columns.Add("DHAG", typeof(double));
            table.Columns.Add("EPAG", typeof(double));
            table.Columns.Add("Omega6G", typeof(double));
            table.Columns.Add("AAG", typeof(double));
            table.Columns.Add("LAG", typeof(double));

            // Amino Acids
            table.Columns.Add("CystineG", typeof(double));
            table.Columns.Add("HistidineG", typeof(double));
            table.Columns.Add("IsoleucineG", typeof(double));
            table.Columns.Add("LeucineG", typeof(double));
            table.Columns.Add("LysineG", typeof(double));
            table.Columns.Add("MethionineG", typeof(double));
            table.Columns.Add("PhenylalanineG", typeof(double));
            table.Columns.Add("ProteinG", typeof(double));
            table.Columns.Add("ThreonineG", typeof(double));
            table.Columns.Add("TryptophanG", typeof(double));
            table.Columns.Add("TyrosineG", typeof(double));
            table.Columns.Add("ValineG", typeof(double));

            // Status
            table.Columns.Add("Completed", typeof(bool));
            table.Columns.Add("DataUuid", typeof(string));

            foreach (var item in nutritionEntries)
            {
                var row = table.NewRow();

                // General
                row["PersonId"] = personId;
                row["EntryDate"] = item.Date.Date;
                row["UpdateDate"] = DateTime.UtcNow;
                row["EnergyKcal"] = (object?)item.EnergyKcal ?? DBNull.Value;
                row["AlcoholG"] = (object?)item.AlcoholG ?? DBNull.Value;
                row["CaffeineMg"] = (object?)item.CaffeineMg ?? DBNull.Value;
                row["OxalateMg"] = (object?)item.OxalateMg ?? DBNull.Value;
                row["PhytateMg"] = (object?)item.PhytateMg ?? DBNull.Value;
                row["WaterG"] = (object?)item.WaterG ?? DBNull.Value;

                // Vitamins
                row["B1ThiamineMg"] = (object?)item.B1ThiamineMg ?? DBNull.Value;
                row["B2RiboflavinMg"] = (object?)item.B2RiboflavinMg ?? DBNull.Value;
                row["B3NiacinMg"] = (object?)item.B3NiacinMg ?? DBNull.Value;
                row["B5PantothenicAcidMg"] = (object?)item.B5PantothenicAcidMg ?? DBNull.Value;
                row["B6PyridoxineMg"] = (object?)item.B6PyridoxineMg ?? DBNull.Value;
                row["B12CobalaminUg"] = (object?)item.B12CobalaminUg ?? DBNull.Value;
                row["FolateUg"] = (object?)item.FolateUg ?? DBNull.Value;
                row["VitaminAUg"] = (object?)item.VitaminAUg ?? DBNull.Value;
                row["VitaminCMg"] = (object?)item.VitaminCMg ?? DBNull.Value;
                row["VitaminDIU"] = (object?)item.VitaminDIU ?? DBNull.Value;
                row["VitaminEMg"] = (object?)item.VitaminEMg ?? DBNull.Value;
                row["VitaminKUg"] = (object?)item.VitaminKUg ?? DBNull.Value;

                // Minerals
                row["CalciumMg"] = (object?)item.CalciumMg ?? DBNull.Value;
                row["CopperMg"] = (object?)item.CopperMg ?? DBNull.Value;
                row["IronMg"] = (object?)item.IronMg ?? DBNull.Value;
                row["MagnesiumMg"] = (object?)item.MagnesiumMg ?? DBNull.Value;
                row["ManganeseMg"] = (object?)item.ManganeseMg ?? DBNull.Value;
                row["PhosphorusMg"] = (object?)item.PhosphorusMg ?? DBNull.Value;
                row["PotassiumMg"] = (object?)item.PotassiumMg ?? DBNull.Value;
                row["SeleniumUg"] = (object?)item.SeleniumUg ?? DBNull.Value;
                row["SodiumMg"] = (object?)item.SodiumMg ?? DBNull.Value;
                row["ZincMg"] = (object?)item.ZincMg ?? DBNull.Value;

                // Carbohydrates
                row["NetCarbsG"] = (object?)item.NetCarbsG ?? DBNull.Value;
                row["CarbsG"] = (object?)item.CarbsG ?? DBNull.Value;
                row["FiberG"] = (object?)item.FiberG ?? DBNull.Value;
                row["InsolubleFiberG"] = (object?)item.InsolubleFiberG ?? DBNull.Value;
                row["SolubleFiberG"] = (object?)item.SolubleFiberG ?? DBNull.Value;
                row["StarchG"] = (object?)item.StarchG ?? DBNull.Value;
                row["SugarsG"] = (object?)item.SugarsG ?? DBNull.Value;
                row["AddedSugarsG"] = (object?)item.AddedSugarsG ?? DBNull.Value;

                // Fats
                row["FatG"] = (object?)item.FatG ?? DBNull.Value;
                row["CholesterolMg"] = (object?)item.CholesterolMg ?? DBNull.Value;
                row["MonounsaturatedG"] = (object?)item.MonounsaturatedG ?? DBNull.Value;
                row["PolyunsaturatedG"] = (object?)item.PolyunsaturatedG ?? DBNull.Value;
                row["SaturatedG"] = (object?)item.SaturatedG ?? DBNull.Value;
                row["TransFatsG"] = (object?)item.TransFatsG ?? DBNull.Value;
                row["Omega3G"] = (object?)item.Omega3G ?? DBNull.Value;
                row["ALAG"] = (object?)item.ALAG ?? DBNull.Value;
                row["DHAG"] = (object?)item.DHAG ?? DBNull.Value;
                row["EPAG"] = (object?)item.EPAG ?? DBNull.Value;
                row["Omega6G"] = (object?)item.Omega6G ?? DBNull.Value;
                row["AAG"] = (object?)item.AAG ?? DBNull.Value;
                row["LAG"] = (object?)item.LAG ?? DBNull.Value;

                // Amino Acids
                row["CystineG"] = (object?)item.CystineG ?? DBNull.Value;
                row["HistidineG"] = (object?)item.HistidineG ?? DBNull.Value;
                row["IsoleucineG"] = (object?)item.IsoleucineG ?? DBNull.Value;
                row["LeucineG"] = (object?)item.LeucineG ?? DBNull.Value;
                row["LysineG"] = (object?)item.LysineG ?? DBNull.Value;
                row["MethionineG"] = (object?)item.MethionineG ?? DBNull.Value;
                row["PhenylalanineG"] = (object?)item.PhenylalanineG ?? DBNull.Value;
                row["ProteinG"] = (object?)item.ProteinG ?? DBNull.Value;
                row["ThreonineG"] = (object?)item.ThreonineG ?? DBNull.Value;
                row["TryptophanG"] = (object?)item.TryptophanG ?? DBNull.Value;
                row["TyrosineG"] = (object?)item.TyrosineG ?? DBNull.Value;
                row["ValineG"] = (object?)item.ValineG ?? DBNull.Value;

                // Status
                row["Completed"] = item.Completed;
                row["DataUuid"] = item.DataUuid;

                table.Rows.Add(row);
            }

            return table;
        }

    }
}
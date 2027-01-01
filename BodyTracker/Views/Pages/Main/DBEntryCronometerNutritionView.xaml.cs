using BodyTracker.Services;
using BodyTracker.ViewModels.Main;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BodyTracker.Views.Pages.Main
{
    /// <summary>
    /// Interaktionslogik für DBEntryCronometerNutritionView.xaml
    /// </summary>
    public partial class DBEntryCronometerNutritionView : Page
    {
        /// <summary>
        /// A private, read-only reference to the <see cref="DatabaseService"/>.
        /// This service acts as the primary data gateway for all persistence 
        /// operations initiated by the ViewModel.
        /// </summary>
        private readonly DatabaseService databaseService;

        /// <summary>
        /// A private, read-only reference to the <see cref="DBEntryCronometerNutritionViewModel"/> 
        /// that serves as the data context and handles the business logic for food intake entries.
        /// </summary>
        private readonly DBEntryCronometerNutritionViewModel dBEntryCronometerNutritionViewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="DBEntryCronometerNutritionView"/> class 
        /// using the specified database service for data persistence.
        /// </summary>
        /// <param name="db">The database service instance used to initialize data operations.</param>
        public DBEntryCronometerNutritionView(DatabaseService db)
        {
            InitializeComponent();

            databaseService = db;

            dBEntryCronometerNutritionViewModel = new DBEntryCronometerNutritionViewModel(databaseService);

            DataContext = dBEntryCronometerNutritionViewModel;

            Unloaded += (s, e) => dBEntryCronometerNutritionViewModel.Dispose();
        }
    }
}

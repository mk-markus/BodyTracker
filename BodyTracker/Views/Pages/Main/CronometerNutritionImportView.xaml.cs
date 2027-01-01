using BodyTracker.Services;
using BodyTracker.ViewModels;
using System.Windows.Controls;

namespace BodyTracker.Views.Pages
{
    /// <summary>
    /// Interaktionslogik für CronometerEntryView.xaml
    /// </summary>
    public partial class CronometerEntryImportView : Page
    {

        /// <summary>
        /// A private, read-only reference to the <see cref="DatabaseService"/>.
        /// Serves as the primary Data Access Layer (DAL) for retrieving and persisting 
        /// body bodyMeasurement records and user profiles.
        /// </summary>
        private readonly DatabaseService databaseService;

        /// <summary>
        /// A private, read-only reference to the <see cref="CronometerEntryImportViewModel"/>.
        /// Serves as the ViewModel for managing the state and operations related to Cronometer entry imports.
        /// </summary>
        private CronometerEntryImportViewModel cronometerFoodImportVM;

        /// <summary>
        /// Initializes a new instance of the <see cref="CronometerEntryImportView"/> class.
        /// </summary>
        /// <param name="db">The database service instance used for data access operations.</param>
        public CronometerEntryImportView(DatabaseService db)
        {
            InitializeComponent();
            databaseService = db;

            cronometerFoodImportVM = new CronometerEntryImportViewModel(databaseService);

            DataContext = cronometerFoodImportVM;

            Unloaded += (s, e) => cronometerFoodImportVM.Dispose();
        }
    }
}

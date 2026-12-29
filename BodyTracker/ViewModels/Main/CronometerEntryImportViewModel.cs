using BodyTracker.Models;
using BodyTracker.Resources.Languages;
using BodyTracker.Services;
using BodyTracker.Services.Cronometer;
using BodyTracker.Services.WorkoutLog;
using BodyTracker.State;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using static System.Net.Mime.MediaTypeNames;

namespace BodyTracker.ViewModels
{
    /// <summary>
    /// Represents the view model for managing daily cronometer nutritional entries, energy, macronutrients, minerals, vitamins, and amino acids.
    /// </summary>
    public partial class CronometerEntryImportViewModel : ObservableObject
    {

        /// <summary>
        /// A private, read-only reference to the <see cref="DatabaseService"/>.
        /// This service acts as the primary data gateway for all persistence 
        /// operations initiated by the ViewModel.
        /// </summary>
        /// <remarks>
        /// Marked as <c>readonly</c> to ensure that the service reference remains 
        /// immutable throughout the lifetime of the ViewModel instance, preventing 
        /// accidental reassignment and ensuring architectural stability.
        /// </remarks>
        private readonly DatabaseService databaseService;

        /// <summary>
        /// Gets or sets the collection of <see cref="CronometerFoodNutritionEntryModel"/> objects currently loaded in the view.
        /// </summary>
        [ObservableProperty] private ObservableCollection<CronometerFoodNutritionEntryModel> cronometerNutritionEntryDatas = new();

        /// <summary>
        /// Service responsible for loading, managing, and persisting general application settings configurations.
        /// </summary>
        private AppSettingsService appSettingsService = new AppSettingsService();

        /// <summary>
        /// Gets the command that triggers the file auto-load mechanism.
        /// </summary>
        public IAsyncRelayCommand CommandRefresh { get; }

        /// <summary>
        /// Gets the command that triggers the download from the heva app server.
        /// </summary>
        public IAsyncRelayCommand CommandDownload { get; }

        /// <summary>
        /// Gets the command that triggers the file selection dialog.
        /// </summary>
        public IAsyncRelayCommand CommandOpen { get; }

        /// <summary>
        /// Gets the command that initiates the process of persisting the loaded data into the database.
        /// </summary>
        public IAsyncRelayCommand CommandInsert { get; }


        /// <summary>
        /// Indicates whether an asynchronous data operation is currently in progress.
        /// Used to toggle UI loading states.
        /// </summary>
        [ObservableProperty] private bool isLoading;

        /// <summary>
        /// Represents the current completion percentage of an active data import or processing task.
        /// </summary>
        [ObservableProperty] private double progressValue;

        /// <summary>
        /// A descriptive status message detailing the current progress or state of an ongoing operation.
        /// </summary>
        [ObservableProperty] private string progressText = string.Empty;

        /// <summary>
        /// Gets or sets the observable string representing elapsed time durations or execution progress metrics.
        /// </summary>
        [ObservableProperty] private string timeElapse = string.Empty;

        /// <summary>
        /// A private string specifying the keyword or pattern used to filter file names during the search.
        /// </summary>
        private string searchTerm = "dailysummary";

        /// <summary>
        /// A private string representing the resolved target file path found during the search process.
        /// </summary>
        private string filePath = string.Empty;

        /// <summary>
        /// A private string representing the output path where downloaded files will be saved.
        /// </summary>
        private string outputPath = "P:\\Documents\\BodyTracker_Interface";


        /// <summary>
        /// Backing field for the general error message string.
        /// </summary>
        private string generalInfoMessage = "";

        /// <summary>
        /// Gets or sets the general error message, sending a database error message via the messenger when the value changes.
        /// </summary>
        public string GeneralInfoMessage
        {
            get => generalInfoMessage;
            set
            {
                generalInfoMessage = value;
                WeakReferenceMessenger.Default.Send(new DatabaseErrorMessage(generalInfoMessage));
            }
        }


        public CronometerEntryImportViewModel(DatabaseService databaseService)
        {
            this.databaseService = databaseService;

            CommandRefresh = new AsyncRelayCommand(RefreshAsync);
            CommandDownload = new AsyncRelayCommand(DownloadFromCronometerAsync);
            CommandOpen = new AsyncRelayCommand(OpenAsync);
            CommandInsert = new AsyncRelayCommand(InsertAsync);
        }

        /// <summary>
        /// Asynchronously opens a file dialog allowing the user to select a export file, 
        /// then parses and imports the data entries while updating progress indicators.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        private async Task OpenAsync()
        {
            try
            {
                var settings = appSettingsService.LoadConfigurationFile();

                var dlg = new OpenFileDialog
                {
                    Filter = $"Specific Files (*{searchTerm}.csv)|*{searchTerm}.csv",
                    InitialDirectory = settings.DefaultImportFolder

                };


                if (dlg.ShowDialog() != true)
                    return;

                filePath = dlg.FileName;

                IsLoading = true;
                ProgressValue = 0;

                var progress = new Progress<double>(value =>
                {
                    ProgressValue = value;
                    ProgressText = $"{UiStrings.Status_FileImport_Progress} {value:F0}%"; ;
                });

                var list = await CronometerDataCSVExtractor.ParseFoodIntakeAsync(
                    dlg.FileName,
                    progress,
                    new Progress<string>(text => ProgressText = text));

                CronometerNutritionEntryDatas = new ObservableCollection<CronometerFoodNutritionEntryModel>(list);

                ProgressText = $"{UiStrings.Status_FileImport_Count} {list.Count}";
            }
            catch (Exception ex)
            {
                GeneralInfoMessage = $"Error - use the correct file: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Asynchronously auto load a CSV export file, then parses and imports the data entries while updating progress indicators.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        private async Task RefreshAsync()
        {
            //try
            //{

            //    var settings = appSettingsService.LoadConfigurationFile();

            //    var path = await Task.Run(() =>
            //    {
            //        if (!Directory.Exists(settings.DefaultImportFolder))
            //        {
            //            throw new Exception($"The folder '{settings.DefaultImportFolder}' could not be reached.");
            //        }
            //        return Directory.GetFiles(settings.DefaultImportFolder, $"*{searchTerm}*");
            //    });

            //    if (!path.Any())
            //    {
            //        GeneralInfoMessage = UiStrings.Info_FileImport_NoFilesFound;
            //        return;
            //    }

            //    if (path.Count() > 1)
            //    {
            //        GeneralInfoMessage = UiStrings.Info_FileImport_MultipleFound;
            //        _ = OpenAsync();
            //        return;
            //    }
            //    else filePath = path[0];


            //    IsLoading = true;
            //    ProgressValue = 0;

            //    var progress = new Progress<double>(value =>
            //    {
            //        ProgressValue = value;
            //        ProgressText = $"{UiStrings.Status_FileImport_Progress} {value:F0}%"; ;
            //    });

            //    var list = await SamsungDataCsvExtractor.ParseFoodIntakeAsync(
            //        filePath,
            //        progress,
            //        new Progress<string>(text => ProgressText = text));

            //    FoodIntakeDatas = new ObservableCollection<SamsungFoodIntakeModel>(list);

            //    ProgressText = $"{UiStrings.Status_FileImport_Count} {list.Count}";
            //}
            //catch (Exception ex)
            //{
            //    GeneralInfoMessage = $"Error - use the correct file: {ex.Message}";
            //}
            //finally
            //{
            //    IsLoading = false;
            //}
        }

        /// <summary>
        /// Initiates the asynchronous upload of the current <see cref="FoodIntakeDatas"/> collection 
        /// to the database via the <see cref="DatabaseService"/>.
        /// </summary>
        /// <returns>A task representing the asynchronous database insertion operation.</returns>
        private async Task InsertAsync()
        {
            if (CronometerNutritionEntryDatas == null || CronometerNutritionEntryDatas.Count == 0)
            {
                GeneralInfoMessage = UiStrings.Status_Database_NoUploadingDatas; ;
                return;
            }

            Stopwatch watch = Stopwatch.StartNew();

            using var cts = new CancellationTokenSource();

            var dispatcher = new DispatcherTimer();

            dispatcher.Interval = TimeSpan.FromSeconds(1);

            dispatcher.Tick += (s, e) => TimeElapse = $"{UiStrings.Status_Database_TimeElapsed} {watch.Elapsed.ToString(@"mm\:ss")}";

            dispatcher.Start();

            try
            {
                var pid = AppState.SelectedPersonId;

                IsLoading = true;
                ProgressValue = 0;

                var progress = new Progress<(double value, string Text)>(value =>
                {
                    ProgressValue = value.value;
                    ProgressText = $"{value.Text} {value.value:F0}%";
                });

                await databaseService.UpsertCronometerFoodInfoSqlAsync(pid, CronometerNutritionEntryDatas, progress);

                ProgressText = $"Uploaded {CronometerNutritionEntryDatas.Count} Datas)";
            }
            catch (Exception ex)
            {
                GeneralInfoMessage = $"Error during upload: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
                dispatcher.Stop();
                watch.Stop();
                TimeElapse = $"{UiStrings.Status_Database_TotalUploadTime} {watch.Elapsed.ToString(@"mm\:ss")}";
            }
        }

        /// <summary>
        /// Asynchronously downloads workout logs directly from the online Hevy API, processes and flattens the records, 
        /// and updates the UI data bindings and progress indicators.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        private async Task DownloadFromCronometerAsync()
        {
            Stopwatch watch = Stopwatch.StartNew();

            using var cts = new CancellationTokenSource();

            var dispatcher = new DispatcherTimer();

            dispatcher.Interval = TimeSpan.FromSeconds(1);

            dispatcher.Tick += (s, e) => TimeElapse = $"{UiStrings.Status_Database_TimeElapsed} {watch.Elapsed.ToString(@"mm\:ss")}";

            dispatcher.Start();

            try
            {
                IsLoading = true;
                ProgressValue = 0;

                var progress = new Progress<double>(value =>
                {
                    ProgressValue = value;
                    ProgressText = $"{UiStrings.Status_FileImport_Progress} {value:F0}%";
                });

                var cronometer = new CronometerAPI(user: "user",
                                        password: "Password",
                                        outputPath: outputPath);

                var result = await cronometer.StartDownload();

               if (result != null && result.StatusCode == 200)
                {
                    CommandOpen.Execute(null);
                }

               else throw new Exception($"Download failed with status code: {result?.StatusCode}. Message: {result?.StatusMessage}");


            }
            catch (Exception ex)
            {

                if (ex.InnerException != null) GeneralInfoMessage = $"{ex.Source} | {ex.InnerException.Message}";
                else GeneralInfoMessage = $"{ex.TargetSite?.Name} | {ex.Message}";

            }
            finally
            {
                IsLoading = false;
                dispatcher.Stop();
                watch.Stop();
                TimeElapse = $"{UiStrings.Status_Database_TotalUploadTime} {watch.Elapsed.ToString(@"mm\:ss")}";
            }
        }

        #region Disposal Pattern

        /// <summary>
        /// Tracks whether the object has been disposed to prevent double disposal.
        /// </summary>
        private bool disposed = false;

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources, suppressing finalization.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Protected implementation of the Dispose pattern, releasing managed resources such as the database service and unregistering messenger listeners when disposing is true.
        /// </summary>
        /// <param name="disposing">A value indicating whether managed resources should be released.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (disposed) return;

            if (disposing)
            {
                Debug.WriteLine($"{this.GetType().Name} Disposing managed resources {GetHashCode()}");

                try
                {
                    databaseService?.Dispose();
                    WeakReferenceMessenger.Default.UnregisterAll(this);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"{this.GetType().Name} Disposal Error: {ex.Message}");
                }
            }

            disposed = true;
        }

        #endregion



    }
}
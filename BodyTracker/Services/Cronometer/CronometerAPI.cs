using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace BodyTracker.Services.Cronometer
{
    /// <summary>
    /// Provides automation capabilities via Playwright to log into Cronometer, navigate user account settings, and download daily nutrition export reports.
    /// </summary>
    public class CronometerAPI
    {
        /// <summary>
        /// The target URL for the Cronometer website.
        /// </summary>
        private string _url = "https://cronometer.com/";

        /// <summary>
        /// The user email used for authentication.
        /// </summary>
        private string _user;

        /// <summary>
        /// The password used for authentication.
        /// </summary>
        private string _password;

        /// <summary>
        /// The active Playwright browser instance.
        /// </summary>
        private IBrowser? _browser;

        /// <summary>
        /// The browser context used for isolation.
        /// </summary>
        private IBrowserContext? _context;

        /// <summary>
        /// The current browser page instance.
        /// </summary>
        private IPage? _page;

        /// <summary>
        /// The main Playwright driver instance.
        /// </summary>
        private IPlaywright? _playwright;

        /// <summary>
        /// The default timeout for operations in milliseconds.
        /// </summary>
        private const int _timeOutInMilliseconds = 60000;

        /// <summary>
        /// The destination directory path for downloaded files.
        /// </summary>
        private string _outputPath;

        /// <summary>
        /// The filename of the downloaded export file.
        /// </summary>
        private string? _fileName;

        /// <summary>
        /// Gets the filename of the downloaded export file.
        /// </summary>
        public string FileName
        {
            get { return _fileName ?? string.Empty; }
            private set { _fileName = value; }
        }

        /// <summary>
        /// Stores any page error captured during browser automation.
        /// </summary>
        private string? _pageError;

        /// <summary>
        /// Gets any page error captured during browser automation.
        /// </summary>
        public string PageError
        {
            get { return _pageError ?? string.Empty; }
            private set { _pageError = value; }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CronometerAPI"/> class with specified user credentials and destination output path.
        /// </summary>
        /// <param name="user">The user email for login.</param>
        /// <param name="password">The user password for login.</param>
        /// <param name="outputPath">The output directory path for saving downloads.</param>
        public CronometerAPI(string user, string password, string outputPath)
        {
            _user = user;
            _password = password;
            _outputPath = outputPath;
        }

        /// <summary>
        /// Initiates the browser automation process to download the nutrition report.
        /// </summary>
        /// <returns>A <see cref="DownloadResult"/> representing the outcome of the download process.</returns>
        public async Task<DownloadResult> StartDownload()
        {
            return await InitionalizeAsync();
        }

        /// <summary>
        /// Initializes Playwright, launches the Chromium browser, configures event handlers, and triggers the navigation workflow.
        /// </summary>
        /// <returns>A <see cref="DownloadResult"/> containing execution status details.</returns>
        private async Task<DownloadResult> InitionalizeAsync()
        {
            try
            {
                _playwright = await Playwright.CreateAsync();

                _browser = await _playwright.Chromium.LaunchAsync(
                    new BrowserTypeLaunchOptions
                    {
                        Headless = false,
                        Channel = "chrome"
                    });

                _context = await _browser.NewContextAsync();

                _page = await _context.NewPageAsync();

                _page.Download += GetDownloadFileNameHandler;

                _page.PageError += _pageErrorHandler;

                return await NavigateToUrlAsync();
            }
            catch (PlaywrightException pex)
            {
                return new DownloadResult
                (
                    StatusCode: 503,
                    StatusText: "Service Unavailable",
                    StatusMessage: pex.Message
                );
            }
            catch (TimeoutException tex)
            {
                return new DownloadResult
                (
                    StatusCode: 408,
                    StatusText: "Request Timeout",
                    StatusMessage: tex.Message
                );
            }
            catch (Exception ex)
            {
                return new DownloadResult
                (
                    StatusCode: 500,
                    StatusText: "Internal Server Error",
                    StatusMessage: ex.Message
                );
            }
            finally
            {
                await Dipose();
            }
        }

        /// <summary>
        /// Navigates to the Cronometer platform, handles cookie consent, performs login, and executes the data export download.
        /// </summary>
        /// <returns>A <see cref="DownloadResult"/> indicating the success or failure of the navigation and file export.</returns>
        private async Task<DownloadResult> NavigateToUrlAsync()
        {
            if (_page != null)
            {
                var result = await _page.GotoAsync(_url);

                if (result?.Status >= 400) return new DownloadResult
                (
                    StatusCode: result.Status,
                    StatusText: result.StatusText,
                    StatusMessage: $"Failed to navigate to {_url}. Status: {result.Status}, StatusText: {result.StatusText}"
                );

                var acceptCookies = _page.GetByRole(
                    AriaRole.Button,
                    new()
                    {
                        NameRegex = new Regex("Alle zulassen|Accept all", RegexOptions.IgnoreCase)
                    });

                if (await acceptCookies.IsVisibleAsync())
                {
                    await acceptCookies.ClickAsync();
                }

                await _page.GetByRole(
                    AriaRole.Link,
                    new() { Name = "Log In" }).ClickAsync();

                await _page.GetByRole(
                    AriaRole.Textbox,
                    new() { Name = "Email" }).FillAsync(_user);

                await _page.GetByRole(
                    AriaRole.Textbox,
                    new() { Name = "Password" }).FillAsync(_password);

                await _page.GetByRole(
                    AriaRole.Textbox,
                    new() { Name = "Password" }).PressAsync("Enter");

                await _page.GetByRole(
                    AriaRole.Button,
                    new() { Name = " More" }).WaitForAsync();

                await _page.GetByRole(
                    AriaRole.Button,
                    new() { Name = " More" }).ClickAsync();

                await _page.GetByRole(
                    AriaRole.Link,
                    new() { Name = "Your Account" }).ClickAsync();

                await _page.GetByRole(
                    AriaRole.Button,
                    new() { Name = "Export Data" }).ClickAsync();

                var exportDataClicked = new TaskCompletionSource<bool>();

                await _page.GetByRole(
                    AriaRole.Button,
                    new() { Name = "Export Daily Nutrition" }
                ).EvaluateAsync(
                    @"element => {
                        element.addEventListener('click', () => {
                            window.dispatchEvent(new Event('export-daily-nutrition-clicked'));
                        }, { once: true });
                    }");

                await _page.ExposeFunctionAsync(
                    "notifyExportDataClicked",
                    () =>
                    {
                        exportDataClicked.TrySetResult(true);
                        return Task.CompletedTask;
                    });

                await _page.EvaluateAsync(
                    @"window.addEventListener('export-daily-nutrition-clicked', () => {
                        window.notifyExportDataClicked();
                    });");

                await exportDataClicked.Task.WaitAsync(
                    TimeSpan.FromMilliseconds(_timeOutInMilliseconds));

                var download = await _page.WaitForDownloadAsync(
                    new PageWaitForDownloadOptions
                    {
                        Timeout = _timeOutInMilliseconds
                    });


                if (download == null) throw new Exception("Download failed");

                if (!Directory.Exists(_outputPath)) return new DownloadResult
                (
                    StatusCode: 404,
                    StatusText: "Not Found",
                    StatusMessage: $"Output path '{_outputPath}' does not exist."
                );

                if (string.IsNullOrEmpty(FileName)) return new DownloadResult
                (
                    StatusCode: 400,
                    StatusText: "Bad Request",
                    StatusMessage: $"Filename is empty."
                );

                string downloadedFilePath = Path.Combine(_outputPath, download.SuggestedFilename);

                await download.SaveAsAsync(downloadedFilePath);

                return new DownloadResult
                (
                    StatusCode: 200,
                    StatusText: "OK",
                    StatusMessage: $"File downloaded successfully to '{downloadedFilePath}'."
                );
            }

            return new DownloadResult
            (
                StatusCode: 500,
                StatusText: "Internal Server Error",
                StatusMessage: "Page is not initialized."
            );
        }

        /// <summary>
        /// Event handler that captures and assigns the suggested filename when a download starts.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="download">The download operation object containing file details.</param>
        private void GetDownloadFileNameHandler(object? sender, IDownload download)
        {
            FileName = download.SuggestedFilename;
        }

        /// <summary>
        /// Event handler that captures unhandled page errors during runtime.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="error">The error message reported by the page.</param>
        private void _pageErrorHandler(object? sender, string error)
        {
            _pageError = error;
        }

        /// <summary>
        /// Disposes of all active browser automation resources, including pages, contexts, browsers, and the Playwright instance.
        /// </summary>
        private async Task Dipose()
        {
            if (_page != null)
            {
                await _page.DisposeAsync();
            }
            if (_context != null)
            {
                await _context.DisposeAsync();
            }
            if (_browser != null)
            {
                await _browser.DisposeAsync();
            }
            if (_playwright != null)
            {
                _playwright.Dispose();
            }
        }
    }
}
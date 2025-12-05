using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using EstateXpert.Presentation.Forms;

namespace EstateXpert.Presentation.Utilities
{
    /// <summary>
    /// Provides comprehensive global exception handling for the application with logging, 
    /// user-friendly error dialogs, and performance monitoring.
    /// </summary>
    public static class GlobalExceptionHandler
    {
        private static readonly string LogDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "EstateXpert",
            "Logs"
        );
        
        private static readonly string LogFilePath = Path.Combine(
            LogDirectory,
            $"ErrorLog_{DateTime.Now:yyyyMMdd}.txt"
        );

        // Rate limiting to prevent exception spam
        private static readonly Dictionary<string, DateTime> _exceptionHistory = new Dictionary<string, DateTime>();
        private static readonly object _lockObject = new object();
        private const int RateLimitSeconds = 5; // Don't show same exception more than once per 5 seconds
        
        // Exception severity levels
        public enum ExceptionSeverity
        {
            Low,        // Non-critical, can be ignored
            Medium,     // Should be logged but user may not need to see
            High,       // User should be notified
            Critical    // Application may need to close
        }

        /// <summary>
        /// Initializes global exception handlers for the application.
        /// </summary>
        public static void Initialize()
        {
            // Ensure log directory exists
            if (!Directory.Exists(LogDirectory))
            {
                Directory.CreateDirectory(LogDirectory);
            }

            // Handle UI thread exceptions
            System.Windows.Forms.Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            System.Windows.Forms.Application.ThreadException += OnThreadException;

            // Handle non-UI thread exceptions
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            // Handle Task exceptions (async operations)
            TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

            // Clean up old exception history periodically (fire and forget)
            _ = Task.Run(async () =>
            {
                try
                {
                    while (true)
                    {
                        await Task.Delay(TimeSpan.FromMinutes(1));
                        CleanupExceptionHistory();
                    }
                }
                catch
                {
                    // Silently fail - this is a background maintenance task
                }
            });
        }

        /// <summary>
        /// Handles unobserved task exceptions from async operations.
        /// </summary>
        private static void OnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            e.SetObserved(); // Mark as observed to prevent application crash
            HandleException(e.Exception, "Unobserved Task Exception", isCritical: false);
        }

        /// <summary>
        /// Cleans up old entries from exception history to prevent memory leaks.
        /// </summary>
        private static void CleanupExceptionHistory()
        {
            lock (_lockObject)
            {
                var cutoff = DateTime.Now.AddSeconds(-RateLimitSeconds * 2);
                var keysToRemove = _exceptionHistory
                    .Where(kvp => kvp.Value < cutoff)
                    .Select(kvp => kvp.Key)
                    .ToList();

                foreach (var key in keysToRemove)
                {
                    _exceptionHistory.Remove(key);
                }
            }
        }

        /// <summary>
        /// Handles exceptions on the UI thread.
        /// </summary>
        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            HandleException(e.Exception, "UI Thread Exception", isCritical: false);
        }

        /// <summary>
        /// Handles exceptions on non-UI threads.
        /// </summary>
        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                HandleException(ex, "Unhandled Exception", isCritical: e.IsTerminating);
            }
        }

        /// <summary>
        /// Handles an exception by logging it and showing an error dialog.
        /// </summary>
        /// <param name="exception">The exception to handle.</param>
        /// <param name="context">The context where the exception occurred.</param>
        /// <param name="isCritical">Whether this is a critical exception that will terminate the application.</param>
        public static void HandleException(Exception exception, string context = "Application Error", bool isCritical = false)
        {
            if (exception == null) return;

            try
            {
                // Determine severity if not explicitly set
                var severity = DetermineSeverity(exception, isCritical);

                // Rate limiting - prevent showing same exception repeatedly
                if (!ShouldShowException(exception, context, severity))
                {
                    // Still log it, but don't show dialog
                    LogException(exception, context, isCritical, severity);
                    return;
                }

                // Log the exception
                LogException(exception, context, isCritical, severity);

                // Only show dialog for medium, high, or critical exceptions
                if (severity >= ExceptionSeverity.Medium)
                {
                    // Show error dialog on UI thread
                    if (System.Windows.Forms.Application.MessageLoop)
                    {
                        ShowErrorDialog(exception, context, isCritical);
                    }
                    else
                    {
                        // If we're not on the UI thread, invoke on the UI thread using a form
                        var form = Form.ActiveForm;
                        if (form != null && !form.IsDisposed)
                        {
                            form.BeginInvoke(new Action(() => ShowErrorDialog(exception, context, isCritical)));
                        }
                        else
                        {
                            // Try to find any open form
                            foreach (Form openForm in System.Windows.Forms.Application.OpenForms)
                            {
                                if (!openForm.IsDisposed)
                                {
                                    openForm.BeginInvoke(new Action(() => ShowErrorDialog(exception, context, isCritical)));
                                    return;
                                }
                            }
                            // Fallback to synchronous display if no form is available
                            ShowErrorDialog(exception, context, isCritical);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // If exception handling itself fails, try to log to a fallback location
                try
                {
                    var fallbackPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), 
                        $"EstateXpert_Error_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
                    File.WriteAllText(fallbackPath, $"Exception in exception handler:\n{ex}\n\nOriginal exception:\n{exception}");
                }
                catch
                {
                    // Last resort - show message box
                    MessageBox.Show(
                        $"A critical error occurred and could not be logged properly.\n\nOriginal Error: {exception.Message}\n\nHandler Error: {ex.Message}",
                        "Critical Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        /// <summary>
        /// Determines the severity of an exception based on its type and context.
        /// </summary>
        private static ExceptionSeverity DetermineSeverity(Exception exception, bool isCritical)
        {
            if (isCritical) return ExceptionSeverity.Critical;

            // Determine severity based on exception type
            // Use if-else to handle inheritance properly (TaskCanceledException inherits from OperationCanceledException)
            if (exception is NullReferenceException)
                return ExceptionSeverity.High;
            if (exception is ArgumentNullException)
                return ExceptionSeverity.Medium;
            if (exception is ArgumentException)
                return ExceptionSeverity.Medium;
            if (exception is InvalidOperationException)
                return ExceptionSeverity.Medium;
            if (exception is UnauthorizedAccessException)
                return ExceptionSeverity.High;
            if (exception is System.IO.IOException)
                return ExceptionSeverity.Medium;
            if (exception is System.IO.FileNotFoundException)
                return ExceptionSeverity.Low;
            if (exception is OutOfMemoryException)
                return ExceptionSeverity.Critical;
            if (exception is StackOverflowException)
                return ExceptionSeverity.Critical;
            if (exception is ThreadAbortException)
                return ExceptionSeverity.Low;
            if (exception is TaskCanceledException)
                return ExceptionSeverity.Low;
            if (exception is OperationCanceledException)
                return ExceptionSeverity.Low;

            return ExceptionSeverity.Medium;
        }

        /// <summary>
        /// Checks if an exception should be shown to the user (rate limiting).
        /// </summary>
        private static bool ShouldShowException(Exception exception, string context, ExceptionSeverity severity)
        {
            // Always show critical exceptions
            if (severity == ExceptionSeverity.Critical) return true;

            // Low severity exceptions are only logged, not shown
            if (severity == ExceptionSeverity.Low) return false;

            lock (_lockObject)
            {
                var exceptionKey = $"{exception.GetType().Name}:{context}";
                var now = DateTime.Now;

                if (_exceptionHistory.TryGetValue(exceptionKey, out var lastOccurrence))
                {
                    // If same exception occurred recently, don't show again
                    if ((now - lastOccurrence).TotalSeconds < RateLimitSeconds)
                    {
                        return false;
                    }
                }

                // Update history
                _exceptionHistory[exceptionKey] = now;
                return true;
            }
        }

        /// <summary>
        /// Logs an exception to a file.
        /// </summary>
        private static void LogException(Exception exception, string context, bool isCritical, ExceptionSeverity severity = ExceptionSeverity.Medium)
        {
            try
            {
                var logEntry = new StringBuilder();
                logEntry.AppendLine(new string('=', 80));
                logEntry.AppendLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
                logEntry.AppendLine($"Context: {context}");
                logEntry.AppendLine($"Severity: {severity}");
                logEntry.AppendLine($"Critical: {isCritical}");
                logEntry.AppendLine($"Exception Type: {exception.GetType().FullName}");
                logEntry.AppendLine($"Message: {exception.Message}");
                logEntry.AppendLine($"Source: {exception.Source ?? "Unknown"}");
                
                if (exception.TargetSite != null)
                {
                    logEntry.AppendLine($"Target Site: {exception.TargetSite}");
                }

                logEntry.AppendLine("\nStack Trace:");
                logEntry.AppendLine(exception.StackTrace ?? "No stack trace available");

                if (exception.InnerException != null)
                {
                    logEntry.AppendLine("\n--- Inner Exception ---");
                    logEntry.AppendLine($"Type: {exception.InnerException.GetType().FullName}");
                    logEntry.AppendLine($"Message: {exception.InnerException.Message}");
                    logEntry.AppendLine($"Stack Trace: {exception.InnerException.StackTrace ?? "No stack trace available"}");
                }

                // Add system information
                logEntry.AppendLine("\n--- System Information ---");
                logEntry.AppendLine($"OS Version: {Environment.OSVersion}");
                logEntry.AppendLine($"CLR Version: {Environment.Version}");
                logEntry.AppendLine($"Machine Name: {Environment.MachineName}");
                logEntry.AppendLine($"User Name: {Environment.UserName}");
                logEntry.AppendLine($"Working Directory: {Environment.CurrentDirectory}");
                logEntry.AppendLine($"Memory: {GC.GetTotalMemory(false) / 1024 / 1024} MB");
                logEntry.AppendLine(new string('=', 80));
                logEntry.AppendLine();

                // Append to log file
                File.AppendAllText(LogFilePath, logEntry.ToString(), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                // If logging fails, try to write to desktop as fallback
                try
                {
                    var fallbackPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                        $"EstateXpert_Error_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
                    File.WriteAllText(fallbackPath, $"Logging failed: {ex}\n\nOriginal exception:\n{exception}");
                }
                catch
                {
                    // Silently fail if we can't log
                }
            }
        }

        /// <summary>
        /// Shows an error dialog to the user.
        /// </summary>
        private static void ShowErrorDialog(Exception exception, string context, bool isCritical)
        {
            try
            {
                // Use the ErrorDetailsDialog if available, otherwise fall back to MessageBox
                var errorDialog = new ErrorDetailsDialog(exception, context, isCritical, LogFilePath);
                errorDialog.ShowDialog();
            }
            catch
            {
                // Fallback to simple MessageBox if custom dialog fails
                var message = isCritical
                    ? $"A critical error occurred and the application will close.\n\nError: {exception.Message}"
                    : $"An error occurred: {exception.Message}\n\nDetails have been logged to:\n{LogFilePath}";

                MessageBox.Show(
                    message,
                    isCritical ? "Critical Error" : "Application Error",
                    MessageBoxButtons.OK,
                    isCritical ? MessageBoxIcon.Stop : MessageBoxIcon.Error
                );
            }
        }

        /// <summary>
        /// Gets the path to the log file.
        /// </summary>
        public static string GetLogFilePath()
        {
            return LogFilePath;
        }

        /// <summary>
        /// Opens the log directory in Windows Explorer.
        /// </summary>
        public static void OpenLogDirectory()
        {
            try
            {
                if (Directory.Exists(LogDirectory))
                {
                    Process.Start("explorer.exe", LogDirectory);
                }
                else
                {
                    MessageBox.Show("Log directory does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open log directory: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Logs an exception silently without showing a dialog to the user.
        /// Useful for non-critical exceptions that should be logged but not interrupt the user.
        /// </summary>
        public static void LogExceptionSilently(Exception exception, string context = "Application Error")
        {
            if (exception == null) return;

            try
            {
                var severity = DetermineSeverity(exception, false);
                LogException(exception, context, false, severity);
            }
            catch
            {
                // Silently fail if logging fails
            }
        }

        /// <summary>
        /// Cleans up old log files, keeping only the most recent ones.
        /// </summary>
        /// <param name="daysToKeep">Number of days of logs to keep. Default is 30.</param>
        public static void CleanupOldLogs(int daysToKeep = 30)
        {
            try
            {
                if (!Directory.Exists(LogDirectory)) return;

                var cutoffDate = DateTime.Now.AddDays(-daysToKeep);
                var logFiles = Directory.GetFiles(LogDirectory, "ErrorLog_*.txt");

                foreach (var logFile in logFiles)
                {
                    try
                    {
                        var fileInfo = new FileInfo(logFile);
                        if (fileInfo.LastWriteTime < cutoffDate)
                        {
                            File.Delete(logFile);
                        }
                    }
                    catch
                    {
                        // Continue with next file if deletion fails
                    }
                }
            }
            catch
            {
                // Silently fail if cleanup fails
            }
        }

        /// <summary>
        /// Gets the total number of exceptions logged today.
        /// </summary>
        public static int GetTodayExceptionCount()
        {
            try
            {
                if (!File.Exists(LogFilePath)) return 0;

                var content = File.ReadAllText(LogFilePath);
                return content.Split(new string[] { new string('=', 80) }, StringSplitOptions.None).Length - 1;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Handles exceptions with a custom severity level.
        /// </summary>
        public static void HandleException(Exception exception, string context, ExceptionSeverity severity)
        {
            bool isCritical = severity == ExceptionSeverity.Critical;
            HandleException(exception, context, isCritical);
        }
    }
}


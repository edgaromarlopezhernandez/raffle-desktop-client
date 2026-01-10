using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Raffle.Services
{
    public class BackendManager : IDisposable
    {
        private Process _javaProcess;
        private readonly string _jrePath;
        private readonly string _jarPath;
        /// <summary>
        /// Initializes a new instance of the <see cref="BackendManager"/> class.
        /// </summary>
        public BackendManager()
        {
            string appPath = AppDomain.CurrentDomain.BaseDirectory;
            // Set the paths for the JRE and JAR file relative to the output directory
            _jrePath = Path.Combine(appPath, @"Util\Backend\jre\OpenJDK25U-jre_x64_windows_hotspot_25.0.1_8\jdk-25.0.1+8-jre\bin\java.exe");
            _jarPath = Path.Combine(appPath, @"Util\Backend\jre\OpenJDK25U-jre_x64_windows_hotspot_25.0.1_8\jdk-25.0.1+8-jre\bin\raffle-backend-service.jar");
        }
        /// <summary>
        /// Starts the backend service using the bundled JRE and JAR file.
        /// </summary>
        public void StartBackend()
        {
            try
            {
                // Validate paths
                ValidatePaths();
                _javaProcess = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = _jrePath,
                        Arguments = $"-jar \"{_jarPath}\" --server.port=8777",
                        WorkingDirectory = Path.GetDirectoryName(_jrePath), // Run from java's bin directory
                        UseShellExecute = false, // Required to hide window
                        CreateNoWindow = true,   // Hide the console window
                        RedirectStandardOutput = true, // Redirect output
                        RedirectStandardError = true   // Redirect errors
                    }
                };
                // Optional: Log the output for debugging
                _javaProcess.OutputDataReceived += (sender, args) => Console.WriteLine($"[Backend Output]: {args.Data}");
                _javaProcess.ErrorDataReceived += (sender, args) => Console.WriteLine($"[Backend Error]: {args.Data}");
                _javaProcess.Start();
                _javaProcess.BeginOutputReadLine();
                _javaProcess.BeginErrorReadLine();
                // Verify the process is running
                if (_javaProcess == null || _javaProcess.HasExited)
                {
                    // Give it a moment to see if it exited immediately
                    Task.Delay(500).Wait();
                    if (_javaProcess.HasExited)
                    {
                        throw new InvalidOperationException("The backend process failed to start or exited prematurely.");
                    }
                }
                Console.WriteLine("Backend started successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to start the backend: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Stops the backend service if it is running.
        /// </summary>
        public void StopBackend()
        {
            try
            {
                if (_javaProcess != null && !_javaProcess.HasExited)
                {
                    Process.Start("taskkill", $"/F /T /PID {_javaProcess.Id}").WaitForExit();
                    _javaProcess.Dispose();
                    _javaProcess = null;
                    Console.WriteLine("Backend stopped successfully.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to stop the backend: {ex.Message}");
            }
        }
        /// <summary>
        /// Validates the paths for the JRE and JAR file.
        /// </summary>
        private void ValidatePaths()
        {
            if (!File.Exists(_jrePath))
            {
                throw new FileNotFoundException("The bundled JRE was not found.", _jrePath);
            }
            if (!File.Exists(_jarPath))
            {
                throw new FileNotFoundException("The backend JAR file was not found.", _jarPath);
            }
        }
        /// <summary>
        /// Disposes of the backend process resources.
        /// </summary>
        public void Dispose()
        {
            StopBackend();
        }
        /// <summary>
        /// Checks if the backend is healthy by calling the health check endpoint.
        /// </summary>
        public async Task<bool> IsBackendHealthy()
        {
            try
            {
                using var httpClient = new HttpClient();
                var response = await httpClient.GetAsync("http://localhost:8777/actuator/health/liveness");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
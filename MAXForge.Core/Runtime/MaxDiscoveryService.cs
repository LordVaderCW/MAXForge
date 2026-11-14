using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;

namespace MaxForge.Runtime
{
    public sealed class DiscoveryRun
    {
        internal DiscoveryRun(DiscoveryReport report, string directory)
        {
            Report = report; ArtifactDirectory = directory;
        }
        public DiscoveryReport Report { get; private set; }
        public string ArtifactDirectory { get; private set; }
    }

    /// <summary>Explicit, isolated batch discovery. Never runs when a project is opened.</summary>
    public sealed class MaxDiscoveryService
    {
        public DiscoveryReport ImportInspection(string payloadPath, string reportId, MaxInstallation installation, DiscoveryRequest request)
        {
            if (installation == null) throw new ArgumentNullException("installation");
            if (request == null) throw new ArgumentNullException("request");
            request.Validate();
            return DiscoveryPayloadReader.Read(payloadPath, reportId, installation, request);
        }

        public Task<DiscoveryRun> Start(MaxInstallation installation, DiscoveryRequest request,
            string artifactRoot, CancellationToken cancellation)
        {
            if (installation == null) throw new ArgumentNullException("installation");
            if (request == null) throw new ArgumentNullException("request");
            request.Validate();
            string root = Path.GetFullPath(artifactRoot);
            // Copy caller-owned mutable settings before dispatching work.
            DiscoveryRequest snapshot = new DiscoveryRequest { TimeoutSeconds = request.TimeoutSeconds,
                ExpectedPluginConfiguration = request.ExpectedPluginConfiguration };
            foreach (DiscoveryQuery query in request.Queries)
                snapshot.Queries.Add(new DiscoveryQuery { Id = query.Id, Operation = query.Operation, Target = query.Target });
            return Task.Factory.StartNew(delegate { return Run(installation, snapshot, root, cancellation); },
                CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        }

        private static DiscoveryRun Run(MaxInstallation installation, DiscoveryRequest request, string root, CancellationToken cancellation)
        {
            string id = Guid.NewGuid().ToString("N");
            string directory = Path.Combine(root, id);
            DiscoveryReport report = new DiscoveryReport { Id = id, ExecutablePath = installation.ExecutablePath };
            try
            {
                cancellation.ThrowIfCancellationRequested();
                if (String.IsNullOrEmpty(installation.BatchExecutablePath) || !File.Exists(installation.BatchExecutablePath))
                {
                    report.Outcome = DiscoveryOutcome.Unavailable;
                    report.Diagnostics.Add("This installation has no standalone 3dsmaxbatch.exe. Exported inspection scripts can be run manually; legacy batch invocation is not assumed.");
                    return Finish(report, null);
                }
                Directory.CreateDirectory(directory);
                string script = Path.Combine(directory, "inspect.ms");
                string payload = Path.Combine(directory, "payload.xml");
                File.WriteAllText(script, DiscoveryScript.Create(request, id, payload), new UTF8Encoding(true));
                string arguments = IsolatedBatchProcess.QuoteArgument(script) +
                    " -listenerlog " + IsolatedBatchProcess.QuoteArgument(Path.Combine(directory, "listener.log")) +
                    " -log " + IsolatedBatchProcess.QuoteArgument(Path.Combine(directory, "max.log"));
                File.WriteAllText(Path.Combine(directory, "launch.txt"),
                    installation.BatchExecutablePath + Environment.NewLine + arguments, new UTF8Encoding(false));
                Stopwatch clock = Stopwatch.StartNew();
                int exitCode;
                using (IsolatedBatchProcess process = new IsolatedBatchProcess(installation.BatchExecutablePath, arguments,
                    Path.GetDirectoryName(installation.ExecutablePath)))
                {
                    while (!process.Wait(100))
                    {
                        cancellation.ThrowIfCancellationRequested();
                        if (clock.Elapsed.TotalSeconds >= request.TimeoutSeconds)
                            throw new TimeoutException("Discovery exceeded its configured timeout. The owned batch job was terminated.");
                        if (File.Exists(payload) && new FileInfo(payload).Length > 64L * 1024 * 1024)
                            throw new InvalidDataException("Discovery output exceeded the 64 MiB capture limit.");
                    }
                    exitCode = process.ExitCode;
                }
                if (File.Exists(payload)) report = DiscoveryPayloadReader.Read(payload, id, installation, request);
                else
                {
                    report.Outcome = DiscoveryOutcome.Failed;
                    report.Diagnostics.Add("The runtime did not produce a discovery report; inspect the retained logs.");
                }
                if (exitCode != 0)
                {
                    report.Outcome = DiscoveryOutcome.Failed;
                    report.Diagnostics.Add("3ds Max Batch exit code: " + exitCode.ToString(CultureInfo.InvariantCulture));
                }
            }
            catch (OperationCanceledException) { report.Outcome = DiscoveryOutcome.Cancelled; report.Diagnostics.Add("Discovery cancelled; the owned batch job was terminated."); }
            catch (TimeoutException error) { report.Outcome = DiscoveryOutcome.Failed; report.Diagnostics.Add(error.Message); }
            catch (Win32Exception error) { report.Outcome = DiscoveryOutcome.Failed; report.Diagnostics.Add("Unable to run the isolated discovery job: " + error.Message); }
            catch (IOException error) { report.Outcome = DiscoveryOutcome.Failed; report.Diagnostics.Add(error.Message); }
            catch (UnauthorizedAccessException error) { report.Outcome = DiscoveryOutcome.Failed; report.Diagnostics.Add(error.Message); }
            catch (XmlException error) { report.Outcome = DiscoveryOutcome.Failed; report.Diagnostics.Add("Invalid discovery payload: " + error.Message); }
            return Finish(report, Directory.Exists(directory) ? directory : null);
        }

        private static DiscoveryRun Finish(DiscoveryReport report, string directory)
        {
            if (String.IsNullOrEmpty(report.CompletedUtc)) report.CompletedUtc = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
            report.Validate();
            if (directory != null)
            {
                try { DiscoveryReportStorage.Save(report, Path.Combine(directory, "report.xml")); }
                catch (IOException error) { report.Diagnostics.Add("Unable to save the structured report: " + error.Message); }
                catch (UnauthorizedAccessException error) { report.Diagnostics.Add("Unable to save the structured report: " + error.Message); }
            }
            return new DiscoveryRun(report, directory);
        }
    }
}

using System;
using System.IO;
using SharpCompress.Common;
using SharpCompress.Writers;
using SharpCompress.Writers.Zip;
using SharpCompress.Writers.Tar;
using SharpCompress.Writers.GZip;

namespace ProgressTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Testing Archive Write Progress Reporting\n");

            // Test ZIP Writer Progress
            TestZipProgress();

            // Test TAR Writer Progress
            TestTarProgress();

            // Test GZip Writer Progress
            TestGZipProgress();
        }

        static void TestZipProgress()
        {
            Console.WriteLine("=== Testing ZIP Writer Progress ===");

            using (var stream = new MemoryStream())
            using (var writer = new ZipWriter(stream, new ZipWriterOptions(CompressionType.Deflate)))
            {
                // Subscribe to events
                writer.EntryWriteBegin += (sender, e) =>
                {
                    Console.WriteLine($"[ZIP] Starting to write: {e.EntryName} (size: {e.Size} bytes)");
                };

                writer.EntryWriteProgress += (sender, e) =>
                {
                    var p = e.WriterProgress;
                    Console.WriteLine($"[ZIP] Progress: {p.EntryName} - {p.BytesWritten}/{p.TotalEntrySize} bytes ({p.PercentageWritten}%)");
                };

                writer.EntryWriteEnd += (sender, e) =>
                {
                    Console.WriteLine($"[ZIP] Completed: {e.EntryName} - {e.BytesWritten} bytes written\n");
                };

                // Create a test file to write
                var testData = new byte[100000]; // 100KB
                new Random().NextBytes(testData);

                using (var sourceStream = new MemoryStream(testData))
                {
                    writer.Write("test-file.bin", sourceStream, DateTime.Now);
                }
            }
            Console.WriteLine();
        }

        static void TestTarProgress()
        {
            Console.WriteLine("=== Testing TAR Writer Progress ===");

            using (var stream = new MemoryStream())
            using (var writer = new TarWriter(stream, new TarWriterOptions(CompressionType.None)))
            {
                // Subscribe to events
                writer.EntryWriteBegin += (sender, e) =>
                {
                    Console.WriteLine($"[TAR] Starting to write: {e.EntryName} (size: {e.Size} bytes)");
                };

                writer.EntryWriteProgress += (sender, e) =>
                {
                    var p = e.WriterProgress;
                    Console.WriteLine($"[TAR] Progress: {p.EntryName} - {p.BytesWritten}/{p.TotalEntrySize} bytes ({p.PercentageWritten}%)");
                };

                writer.EntryWriteEnd += (sender, e) =>
                {
                    Console.WriteLine($"[TAR] Completed: {e.EntryName} - {e.BytesWritten} bytes written\n");
                };

                // Create a test file to write
                var testData = new byte[100000]; // 100KB
                new Random().NextBytes(testData);

                using (var sourceStream = new MemoryStream(testData))
                {
                    writer.Write("test-file.bin", sourceStream, DateTime.Now);
                }
            }
            Console.WriteLine();
        }

        static void TestGZipProgress()
        {
            Console.WriteLine("=== Testing GZip Writer Progress ===");

            using (var stream = new MemoryStream())
            using (var writer = new GZipWriter(stream, new GZipWriterOptions()))
            {
                // Subscribe to events
                writer.EntryWriteBegin += (sender, e) =>
                {
                    Console.WriteLine($"[GZIP] Starting to write: {e.EntryName} (size: {e.Size} bytes)");
                };

                writer.EntryWriteProgress += (sender, e) =>
                {
                    var p = e.WriterProgress;
                    Console.WriteLine($"[GZIP] Progress: {p.EntryName} - {p.BytesWritten}/{p.TotalEntrySize} bytes ({p.PercentageWritten}%)");
                };

                writer.EntryWriteEnd += (sender, e) =>
                {
                    Console.WriteLine($"[GZIP] Completed: {e.EntryName} - {e.BytesWritten} bytes written\n");
                };

                // Create a test file to write
                var testData = new byte[100000]; // 100KB
                new Random().NextBytes(testData);

                using (var sourceStream = new MemoryStream(testData))
                {
                    writer.Write("test-file.bin", sourceStream, DateTime.Now);
                }
            }
            Console.WriteLine();
        }
    }
}

using System;
using System.IO;
using SharpCompress.Common;
using SharpCompress.Compressors;
using SharpCompress.Compressors.Deflate;
using SharpCompress.IO;

namespace SharpCompress.Writers.GZip;

public sealed class GZipWriter : AbstractWriter
{
    private bool _wroteToStream;

    public GZipWriter(Stream destination, GZipWriterOptions? options = null)
        : base(ArchiveType.GZip, options ?? new GZipWriterOptions())
    {
        if (WriterOptions.LeaveStreamOpen)
        {
            destination = SharpCompressStream.Create(destination, leaveOpen: true);
        }
        InitializeStream(
            new GZipStream(
                destination,
                CompressionMode.Compress,
                (CompressionLevel)(options?.CompressionLevel ?? (int)CompressionLevel.Default),
                WriterOptions.ArchiveEncoding.GetEncoding()
            )
        );
    }

    protected override void Dispose(bool isDisposing)
    {
        if (isDisposing)
        {
            //dispose here to finish the GZip, GZip won't close the underlying stream
            OutputStream.Dispose();
        }
        base.Dispose(isDisposing);
    }

    public override void Write(string filename, Stream source, DateTime? modificationTime)
    {
        if (_wroteToStream)
        {
            throw new ArgumentException("Can only write a single stream to a GZip file.");
        }

        var sourceSize = source.CanSeek ? source.Length - source.Position : -1;
        OnEntryWriteBegin(filename, sourceSize);

        var stream = (GZipStream)OutputStream;
        stream.FileName = filename;
        stream.LastModified = modificationTime;

        var progressReportingInterval = 8192; // Report every 8KB
        var bytesRead = 0L;
        var iterations = 0;

        var buffer = new byte[8192];
        int read;
        while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
        {
            stream.Write(buffer, 0, read);
            bytesRead += read;
            iterations++;

            if (bytesRead % progressReportingInterval < buffer.Length)
            {
                var progress = new WriterProgress(filename, bytesRead, sourceSize, iterations);
                OnEntryWriteProgress(progress);
            }
        }

        // Final progress report
        var finalProgress = new WriterProgress(filename, bytesRead, sourceSize, iterations);
        OnEntryWriteProgress(finalProgress);
        OnEntryWriteEnd(filename, bytesRead, 0); // Compressed size not available until dispose

        _wroteToStream = true;
    }

    public override void WriteDirectory(string directoryName, DateTime? modificationTime) =>
        throw new NotSupportedException("GZip archives do not support directory entries.");
}

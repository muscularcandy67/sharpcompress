using System;

namespace SharpCompress.Writers;

public class WriterProgress
{
    public string EntryName { get; }
    public long BytesWritten { get; }
    public long TotalEntrySize { get; }
    public int Iterations { get; }

    public int PercentageWritten => (int)Math.Round(PercentageWrittenExact);
    public double PercentageWrittenExact =>
        TotalEntrySize > 0 ? (double)BytesWritten / TotalEntrySize * 100 : 0;

    public WriterProgress(string entryName, long bytesWritten, long totalEntrySize, int iterations)
    {
        EntryName = entryName;
        BytesWritten = bytesWritten;
        TotalEntrySize = totalEntrySize;
        Iterations = iterations;
    }
}

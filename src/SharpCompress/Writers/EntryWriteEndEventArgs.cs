using System;

namespace SharpCompress.Writers;

public sealed class EntryWriteEndEventArgs : EventArgs
{
    public EntryWriteEndEventArgs(string entryName, long bytesWritten, long compressedSize)
    {
        EntryName = entryName;
        BytesWritten = bytesWritten;
        CompressedSize = compressedSize;
    }

    /// <summary>
    /// Name of the entry that was written
    /// </summary>
    public string EntryName { get; }

    /// <summary>
    /// Total uncompressed bytes written for this entry
    /// </summary>
    public long BytesWritten { get; }

    /// <summary>
    /// Compressed size of the written entry
    /// </summary>
    public long CompressedSize { get; }
}

using System;

namespace SharpCompress.Writers;

public sealed class EntryWriteBeginEventArgs : EventArgs
{
    public EntryWriteBeginEventArgs(string entryName, long size)
    {
        EntryName = entryName;
        Size = size;
    }

    /// <summary>
    /// Name of the entry being written
    /// </summary>
    public string EntryName { get; }

    /// <summary>
    /// Uncompressed size of the entry being written
    /// </summary>
    public long Size { get; }
}

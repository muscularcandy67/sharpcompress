using System;

namespace SharpCompress.Writers;

public sealed class EntryWriteProgressEventArgs : EventArgs
{
    public EntryWriteProgressEventArgs(WriterProgress writerProgress)
    {
        WriterProgress = writerProgress;
    }

    /// <summary>
    /// Progress information for the current entry being written
    /// </summary>
    public WriterProgress WriterProgress { get; }
}

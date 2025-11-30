# Archive Write Progress Reporting Implementation

This document describes the implementation of progress reporting for archive writing/saving operations in SharpCompress.

## Overview

Archive saving progress reporting has been implemented to complement the existing extraction progress reporting functionality. This allows consumers to monitor the progress of writing entries to archives in real-time.

## Architecture

The implementation follows the same design patterns used for extraction progress reporting:

### Core Components

1. **WriterProgress** (`src/SharpCompress/Writers/WriterProgress.cs`)
   - Similar to `ReaderProgress` for extraction
   - Properties:
     - `EntryName`: Name of the entry being written
     - `BytesWritten`: Number of bytes written so far
     - `TotalEntrySize`: Total size of the entry (if known)
     - `Iterations`: Number of write iterations
     - `PercentageWritten`: Percentage completed (0-100)
     - `PercentageWrittenExact`: Exact percentage as double

2. **Event Args Classes**
   - `EntryWriteBeginEventArgs` - Fired when an entry write begins
   - `EntryWriteProgressEventArgs` - Fired during writing to report progress
   - `EntryWriteEndEventArgs` - Fired when an entry write completes

3. **AbstractWriter Events** (`src/SharpCompress/Writers/AbstractWriter.cs`)
   - `EntryWriteBegin` - Event raised when writing of an entry begins
   - `EntryWriteProgress` - Event raised during writing to report progress
   - `EntryWriteEnd` - Event raised when writing of an entry completes
   - Protected methods to fire these events:
     - `OnEntryWriteBegin(string entryName, long size)`
     - `OnEntryWriteProgress(WriterProgress progress)`
     - `OnEntryWriteEnd(string entryName, long bytesWritten, long compressedSize)`

4. **WritingStream** (`src/SharpCompress/IO/WritingStream.cs`)
   - Stream wrapper for tracking bytes written (similar to `ListeningStream` for extraction)
   - Currently created but not actively used in this implementation
   - Available for future enhancements

## Implementation Details

### ZipWriter (`src/SharpCompress/Writers/Zip/ZipWriter.cs`)

- Modified `Write()` method to:
  - Fire `EntryWriteBegin` before writing
  - Track bytes read from source stream
  - Fire `EntryWriteProgress` every 8KB
  - Fire final progress and `EntryWriteEnd` after completion
- Modified `WriteDirectory()` to fire begin/end events

### TarWriter (`src/SharpCompress/Writers/Tar/TarWriter.cs`)

- Replaced `TransferTo()` calls with custom `TransferToWithProgress()` and `TransferToWithProgressAsync()`
- Progress reporting every ~32KB
- Both sync and async implementations
- Modified `WriteDirectory()` to fire begin/end events

### GZipWriter (`src/SharpCompress/Writers/GZip/GZipWriter.cs`)

- Modified `Write()` method to track progress
- Reports progress every 8KB
- Note: GZip only supports single-file archives

## Usage Example

```csharp
using System;
using System.IO;
using SharpCompress.Writers.Zip;
using SharpCompress.Common;

// Create a ZIP writer
using (var stream = File.OpenWrite("archive.zip"))
using (var writer = new ZipWriter(stream, new ZipWriterOptions(CompressionType.Deflate)))
{
    // Subscribe to progress events
    writer.EntryWriteBegin += (sender, e) =>
    {
        Console.WriteLine($"Starting: {e.EntryName} ({e.Size} bytes)");
    };

    writer.EntryWriteProgress += (sender, e) =>
    {
        var progress = e.WriterProgress;
        Console.WriteLine($"Progress: {progress.EntryName} - {progress.PercentageWritten}% complete");
    };

    writer.EntryWriteEnd += (sender, e) =>
    {
        Console.WriteLine($"Completed: {e.EntryName} ({e.BytesWritten} bytes written)");
    };

    // Write files
    using (var fileStream = File.OpenRead("input.txt"))
    {
        writer.Write("input.txt", fileStream, DateTime.Now);
    }

    writer.WriteDirectory("folder", DateTime.Now);
}
```

## Progress Reporting Frequency

- **ZipWriter**: Every 8KB of source data read
- **TarWriter**: Every ~32KB of source data read
- **GZipWriter**: Every 8KB of source data read
- All writers also fire a final progress event at 100% completion

## Compatibility

- The implementation is backward compatible
- If no event handlers are subscribed, there's minimal overhead
- Works with all existing writer options and configurations
- Supports both synchronous and asynchronous write operations

## Known Limitations

1. **Compressed Size**: In some cases (ZIP, GZip), the final compressed size may not be available until the stream is disposed, so `EntryWriteEnd.CompressedSize` may be 0 or approximate.

2. **Non-Seekable Streams**: For non-seekable source streams, `TotalEntrySize` in `WriterProgress` will be -1, and percentage calculations will return 0.

3. **7Zip and RAR**: These formats don't have writer implementations in SharpCompress, so progress reporting is not applicable.

## Files Modified

- `src/SharpCompress/Writers/AbstractWriter.cs` - Added events and event firing methods
- `src/SharpCompress/Writers/Zip/ZipWriter.cs` - Added progress tracking to Write() methods
- `src/SharpCompress/Writers/Tar/TarWriter.cs` - Added progress tracking with custom transfer methods
- `src/SharpCompress/Writers/GZip/GZipWriter.cs` - Added progress tracking to Write() method

## Files Created

- `src/SharpCompress/Writers/WriterProgress.cs` - Progress data class
- `src/SharpCompress/Writers/EntryWriteBeginEventArgs.cs` - Event args for write begin
- `src/SharpCompress/Writers/EntryWriteProgressEventArgs.cs` - Event args for progress updates
- `src/SharpCompress/Writers/EntryWriteEndEventArgs.cs` - Event args for write completion
- `src/SharpCompress/IO/WritingStream.cs` - Stream wrapper for future enhancements
- `test_progress_example.cs` - Example usage demonstrating the feature
- `WRITE_PROGRESS_IMPLEMENTATION.md` - This documentation

## Testing

A test example is provided in `test_progress_example.cs` that demonstrates:
- ZIP writer progress reporting
- TAR writer progress reporting
- GZip writer progress reporting

The example creates 100KB test files and shows all progress events being fired.

## Future Enhancements

Potential improvements for future versions:

1. Add compressed byte tracking using `WritingStream` wrapper
2. Add aggregate progress for multi-file operations
3. Support for cancellation tokens in progress callbacks
4. Throttling options to control progress reporting frequency
5. Add progress reporting to `IWritableArchive.SaveTo()` methods

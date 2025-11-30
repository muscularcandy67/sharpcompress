using System;
using System.IO;
using SharpCompress.Writers;

namespace SharpCompress.IO;

/// <summary>
/// Stream wrapper that tracks bytes written and reports progress
/// </summary>
internal class WritingStream : Stream
{
    private readonly Stream _innerStream;
    private readonly Action<long> _onBytesWritten;
    private long _totalBytesWritten;

    public WritingStream(Stream innerStream, Action<long> onBytesWritten)
    {
        _innerStream = innerStream ?? throw new ArgumentNullException(nameof(innerStream));
        _onBytesWritten = onBytesWritten ?? throw new ArgumentNullException(nameof(onBytesWritten));
        _totalBytesWritten = 0;
    }

    public long TotalBytesWritten => _totalBytesWritten;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _innerStream.Dispose();
        }
        base.Dispose(disposing);
    }

    public override bool CanRead => _innerStream.CanRead;
    public override bool CanSeek => _innerStream.CanSeek;
    public override bool CanWrite => _innerStream.CanWrite;
    public override long Length => _innerStream.Length;

    public override long Position
    {
        get => _innerStream.Position;
        set => _innerStream.Position = value;
    }

    public override void Flush() => _innerStream.Flush();

    public override int Read(byte[] buffer, int offset, int count) =>
        _innerStream.Read(buffer, offset, count);

    public override long Seek(long offset, SeekOrigin origin) =>
        _innerStream.Seek(offset, origin);

    public override void SetLength(long value) =>
        _innerStream.SetLength(value);

    public override void Write(byte[] buffer, int offset, int count)
    {
        _innerStream.Write(buffer, offset, count);
        _totalBytesWritten += count;
        _onBytesWritten(_totalBytesWritten);
    }

    public override void WriteByte(byte value)
    {
        _innerStream.WriteByte(value);
        _totalBytesWritten++;
        _onBytesWritten(_totalBytesWritten);
    }
}

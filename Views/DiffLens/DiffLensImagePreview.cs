// Code authored by Dean Edis (DeanTheCoder).
// Anyone is free to copy, modify, use, compile, or distribute this software,
// either in source code form or as a compiled binary, for any purpose.
//
// If you modify the code, please retain this copyright header,
// and consider contributing back to the repository or letting us know
// about your modifications. Your contributions are valued!
//
// THE SOFTWARE IS PROVIDED AS IS, WITHOUT WARRANTY OF ANY KIND.

using System;
using System.IO;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using BitMiracle.LibTiff.Classic;
using ReviewG33k.Services.DiffLens;

namespace ReviewG33k.Views.DiffLens;

/// <summary>
/// Decodes both sides once so repeated clicks only change which bitmap is drawn.
/// </summary>
internal sealed class DiffLensImagePreview(DiffLensImage image) : IDisposable
{
    public Bitmap Old { get; } = Decode(image.Old);
    public Bitmap New { get; } = Decode(image.New);

    private static Bitmap Decode(byte[] bytes)
    {
        if (bytes == null)
            return null;
        try
        {
            using var stream = new MemoryStream(bytes, writable: false);
            if (bytes is [137, 80, 78, 71, ..])
                return new Bitmap(stream);

            using var tiff = Tiff.ClientOpen("preview", "r", stream, new TiffStream());
            if (tiff == null)
                return null;
            var width = tiff.GetField(TiffTag.IMAGEWIDTH)[0].ToInt();
            var height = tiff.GetField(TiffTag.IMAGELENGTH)[0].ToInt();
            var pixels = new int[checked(width * height)];
            if (!tiff.ReadRGBAImageOriented(width, height, pixels, Orientation.TOPLEFT))
                return null;

            var handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
            try
            {
                return new Bitmap(PixelFormat.Rgba8888, AlphaFormat.Premul, handle.AddrOfPinnedObject(),
                    new PixelSize(width, height), new Vector(96, 96), width * 4);
            }
            finally
            {
                handle.Free();
            }
        }
        catch (Exception)
        {
            // A corrupt or unsupported side must not prevent viewing the other version.
            return null;
        }
    }

    public void Dispose()
    {
        Old?.Dispose();
        New?.Dispose();
    }
}

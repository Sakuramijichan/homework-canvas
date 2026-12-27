using System;
using System.IO;
using SkiaSharp;

namespace HomeworkCanvas.Rendering;

public static class ImageLoader
{
    public static (int Width, int Height) GetDimensions(string path)
    {
        using var codec = SKCodec.Create(path);
        if (codec == null)
        {
            return (0, 0);
        }

        var info = codec.Info;
        var origin = codec.EncodedOrigin;
        var swap = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop
            or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
        return swap ? (info.Height, info.Width) : (info.Width, info.Height);
    }

    public static SKBitmap Load(string path, int maxDimension = 3200)
    {
        using var codec = SKCodec.Create(path) ?? throw new InvalidDataException("无法读取图片：" + path);
        var info = codec.Info;
        var longest = Math.Max(info.Width, info.Height);
        var scale = longest > maxDimension ? maxDimension / (float)longest : 1f;
        var target = codec.GetScaledDimensions(scale);
        var imageInfo = new SKImageInfo(
            Math.Max(1, target.Width),
            Math.Max(1, target.Height),
            SKColorType.Bgra8888,
            SKAlphaType.Premul);

        var bitmap = new SKBitmap(imageInfo);
        var result = codec.GetPixels(imageInfo, bitmap.GetPixels());
        if (result != SKCodecResult.Success && result != SKCodecResult.IncompleteInput)
        {
            bitmap.Dispose();
            throw new InvalidDataException("图片解码失败：" + path);
        }

        var origin = codec.EncodedOrigin;
        if (origin == SKEncodedOrigin.TopLeft)
        {
            return bitmap;
        }

        var oriented = ApplyOrientation(bitmap, origin);
        bitmap.Dispose();
        return oriented;
    }

    private static SKBitmap ApplyOrientation(SKBitmap source, SKEncodedOrigin origin)
    {
        var swap = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop
            or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
        var width = source.Width;
        var height = source.Height;
        var targetWidth = swap ? height : width;
        var targetHeight = swap ? width : height;

        var target = new SKBitmap(new SKImageInfo(targetWidth, targetHeight, source.ColorType, source.AlphaType));
        using var canvas = new SKCanvas(target);
        canvas.Clear(SKColors.Transparent);

        var matrix = origin switch
        {
            SKEncodedOrigin.TopRight => new SKMatrix(-1, 0, width, 0, 1, 0, 0, 0, 1),
            SKEncodedOrigin.BottomRight => new SKMatrix(-1, 0, width, 0, -1, height, 0, 0, 1),
            SKEncodedOrigin.BottomLeft => new SKMatrix(1, 0, 0, 0, -1, height, 0, 0, 1),
            SKEncodedOrigin.LeftTop => new SKMatrix(0, 1, 0, 1, 0, 0, 0, 0, 1),
            SKEncodedOrigin.RightTop => new SKMatrix(0, -1, height, 1, 0, 0, 0, 0, 1),
            SKEncodedOrigin.RightBottom => new SKMatrix(0, -1, height, -1, 0, width, 0, 0, 1),
            SKEncodedOrigin.LeftBottom => new SKMatrix(0, 1, 0, -1, 0, width, 0, 0, 1),
            _ => SKMatrix.Identity,
        };

        canvas.SetMatrix(matrix);
        using var paint = new SKPaint { IsAntialias = true, FilterQuality = SKFilterQuality.High };
        canvas.DrawBitmap(source, 0, 0, paint);
        canvas.Flush();
        return target;
    }
}

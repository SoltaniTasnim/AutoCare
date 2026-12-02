using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace AutoCare.UI.Services
{
    public static class PhotosReception
    {
        public static byte[] Preparer(string fichier)
        {
            var info = new FileInfo(fichier);
            if (info.Length > 12 * 1024 * 1024)
                throw new ArgumentException("Choisissez une photo de 12 Mo maximum.");
            using (var flux = File.OpenRead(fichier))
            using (var source = Image.FromStream(flux, true, true))
            {
                if ((long)source.Width * source.Height > 24000000)
                    throw new ArgumentException("Image trop grande : 24 millions de pixels maximum.");
                if (source.RawFormat.Guid != ImageFormat.Jpeg.Guid && source.RawFormat.Guid != ImageFormat.Png.Guid)
                    throw new ArgumentException("Choisissez une image JPEG ou PNG.");
                if (Array.IndexOf(source.PropertyIdList, 0x112) >= 0)
                {
                    int orientation = source.GetPropertyItem(0x112).Value[0];
                    RotateFlipType[] rotations =
                    {
                        RotateFlipType.RotateNoneFlipNone,
                        RotateFlipType.RotateNoneFlipNone,
                        RotateFlipType.RotateNoneFlipX,
                        RotateFlipType.Rotate180FlipNone,
                        RotateFlipType.Rotate180FlipX,
                        RotateFlipType.Rotate90FlipX,
                        RotateFlipType.Rotate90FlipNone,
                        RotateFlipType.Rotate270FlipX,
                        RotateFlipType.Rotate270FlipNone
                    };
                    if (orientation > 0 && orientation < rotations.Length)
                        source.RotateFlip(rotations[orientation]);
                }

                double facteur = Math.Min(1.0, 1600.0 / Math.Max(source.Width, source.Height));
                using (var copie = new Bitmap(Math.Max(1, (int)(source.Width * facteur)), Math.Max(1, (int)(source.Height * facteur))))
                using (var dessin = Graphics.FromImage(copie))
                using (var sortie = new MemoryStream())
                {
                    dessin.Clear(Color.White);
                    dessin.DrawImage(source, 0, 0, copie.Width, copie.Height);
                    copie.Save(sortie, ImageFormat.Png);
                    if (sortie.Length > 4194304)
                        throw new ArgumentException("L’image préparée dépasse 4 Mo. Choisissez une photo plus petite.");
                    return sortie.ToArray();
                }
            }
        }
    }
}

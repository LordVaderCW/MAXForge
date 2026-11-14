using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using MAXForge.Core;
using MaxForge.Language;

namespace MAXForge.Designer
{
    public partial class MAXForgeDesignerControl
    {
        private ProjectPackageAsset previewImageAsset;
        private ProjectPackageAsset previewMaskAsset;

        internal void SetPreviewAssets(ProjectPackageAsset image, ProjectPackageAsset mask)
        {
            previewImageAsset = image;
            previewMaskAsset = mask;
            RefreshPreview();
        }

        private Control CreateImagePreview()
        {
            if (previewImageAsset == null) return null;
            Bitmap bitmap = null;
            try
            {
                int count = 1, index = 1;
                bool invert = false;
                bool expectsMask = false;
                if (!String.IsNullOrWhiteSpace(definition.Images))
                {
                    SyntaxTree tree = MaxScriptParser.Parse(new SourceText(definition.Images, null));
                    SyntaxNode array = tree.Root.Children.Count == 1 ? tree.Root.Children[0] : null;
                    int slot = definition.Enabled ? 3 : 5;
                    if (String.Equals(definition.ControlType, "checkbutton", StringComparison.OrdinalIgnoreCase) && PreviewBoolean(definition, "checked", false)) slot++;
                    if (array == null || array.Kind != SyntaxKind.ArrayExpression || array.Children.Count < 7 ||
                        !Int32.TryParse(array.Children[2].Text, out count) || !Int32.TryParse(array.Children[slot].Text, out index) || count < 1 || index < 1 || index > count)
                        throw new ArgumentException("Image strip count or state index is computed or invalid.");
                    if (array.Children.Count > 7 && !Boolean.TryParse(array.Children[7].Text, out invert))
                        throw new ArgumentException("Image mask inversion is computed.");
                    expectsMask = !String.Equals(array.Children[1].Text, "undefined", StringComparison.OrdinalIgnoreCase);
                }
                using (MemoryStream stream = new MemoryStream(previewImageAsset.GetBytes(), false))
                using (Image decoded = Image.FromStream(stream, false, true))
                {
                    int width = decoded.Width / count;
                    if ((long)decoded.Width * decoded.Height > 16000000 || width < 1 || decoded.Width % count != 0 || (long)width * decoded.Height > 1000000)
                        throw new ArgumentException("Image dimensions exceed preview limits or do not match the strip count.");
                    bitmap = new Bitmap(width, decoded.Height, PixelFormat.Format32bppArgb);
                    using (Graphics graphics = Graphics.FromImage(bitmap))
                        graphics.DrawImage(decoded, new Rectangle(0, 0, width, decoded.Height),
                            new Rectangle((index - 1) * width, 0, width, decoded.Height), GraphicsUnit.Pixel);
                    if (previewMaskAsset != null)
                        using (MemoryStream maskStream = new MemoryStream(previewMaskAsset.GetBytes(), false))
                        using (Image maskImage = Image.FromStream(maskStream, false, true))
                        {
                            if (maskImage.Size != decoded.Size) throw new ArgumentException("Image and mask dimensions differ.");
                            using (Bitmap mask = new Bitmap(maskImage))
                                for (int y = 0; y < bitmap.Height; y++)
                                    for (int x = 0; x < bitmap.Width; x++)
                                    {
                                        Color coverage = mask.GetPixel((index - 1) * width + x, y);
                                        int alpha = (coverage.R + coverage.G + coverage.B) / 3;
                                        if (!invert) alpha = 255 - alpha;
                                        Color pixel = bitmap.GetPixel(x, y);
                                        bitmap.SetPixel(x, y, Color.FromArgb(pixel.A * alpha / 255, pixel));
                                    }
                        }
                }
                PictureBox picture = new PictureBox { Image = bitmap, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Transparent };
                picture.Disposed += delegate { if (picture.Image != null) { picture.Image.Dispose(); picture.Image = null; } };
                definition.ImagePreviewStatus = expectsMask && previewMaskAsset == null ?
                    "Image shown; mask unresolved or ambiguous" : "Packaged image preview (static)";
                bitmap = null; // Ownership transfers to the preview control.
                return picture;
            }
            catch (ArgumentException error) { definition.ImagePreviewStatus = "Preview unavailable: " + error.Message; }
            catch (OutOfMemoryException) { definition.ImagePreviewStatus = "Preview unavailable: invalid or oversized image data."; }
            finally { if (bitmap != null) bitmap.Dispose(); }
            return null;
        }
    }
}

using System.Drawing;
using System.Reflection;

namespace SanktPetersburg.Core.Images
{
    static class ImagesFactory
    {
        private static readonly Assembly CurrentAssembly;

        static ImagesFactory()
        {
            CurrentAssembly = Assembly.GetExecutingAssembly();
        }

        internal static Image CreateImage(string imageName)
        {
            var imagePath = string.Format("SanktPetersburg.Core.Images.{0}.jpg", imageName);
            return Image.FromStream(CurrentAssembly.GetManifestResourceStream(imagePath));
        }
    }
}

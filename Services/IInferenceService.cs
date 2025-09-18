using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
namespace OnnxInferMaui.Services
{

    public interface IInferenceService
    {
        Task<byte[]> ProcessImage(byte[] imageBytes);
    }
}

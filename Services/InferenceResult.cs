using Compunet.YoloSharp;
using SixLabors.ImageSharp; // <-- !!! 关键：添加这个 using !!!

namespace OnnxInferMaui.Services
{
    public class InferenceResult
    {
        // --- 您已有的属性 ---
        public byte[] ProcessedImage { get; set; }
        public int DetectedCount { get; set; }

        // --- !!! 关键：修改此属性的类型 !!! ---
        // 从 List<RectangleF> (System.Drawing)
        // 改为 List<Rectangle> (SixLabors.ImageSharp)
        public List<Rectangle> BoxCoordinates { get; set; }
    }
}
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
// using OnnxInferMaui.Models; // 如果您在 Models 文件夹中创建了 InferenceResult

namespace OnnxInferMaui.Services
{
    public interface IInferenceService
    {
        /// <summary>
        /// 修改点：
        /// 1. 返回值从 Task<byte[]> 更改为 Task<InferenceResult>
        /// 2. 方法名重命名为 ProcessImageAsync (推荐的异步命名规范)
        /// </summary>
        Task<InferenceResult> ProcessImageAsync(byte[] imageBytes);
    }
}
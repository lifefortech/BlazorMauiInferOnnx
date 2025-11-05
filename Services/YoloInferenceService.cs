using Compunet.YoloSharp;
using Compunet.YoloSharp.Plotting;
using Microsoft.Maui.Storage;
using OnnxInferMaui.Services;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using Image = SixLabors.ImageSharp.Image;

namespace OnnxInferMaui.Services
{
    public class YoloInferenceService : IInferenceService // 确保实现了 IInferenceService
    {
        private YoloPredictor? _predictor;
        private bool _isInitialized = false;
        private static readonly SemaphoreSlim _initializationSemaphore = new SemaphoreSlim(1, 1);

        public YoloInferenceService()
        {
        }

        private async Task EnsureInitializedAsync()
        {
            if (_isInitialized) return;
            await _initializationSemaphore.WaitAsync();
            try
            {
                if (_isInitialized) return;

                var modelName = "solution.onnx";
                var targetModelPath = Path.Combine(FileSystem.AppDataDirectory, modelName);

                if (!File.Exists(targetModelPath))
                {
                    using var stream = await FileSystem.OpenAppPackageFileAsync(modelName);
                    using var memoryStream = new MemoryStream();
                    await stream.CopyToAsync(memoryStream);
                    await File.WriteAllBytesAsync(targetModelPath, memoryStream.ToArray());
                }
                _predictor = new YoloPredictor(targetModelPath);
                _isInitialized = true;
            }
            finally
            {
                _initializationSemaphore.Release();
            }
        }

        // ==================================================================
        // ===               !!! 关键更改在此 !!!                       ===
        // ==================================================================

        // 1. 更改方法签名以匹配接口 (返回 Task<InferenceResult>，重命名为 ProcessImageAsync)
        public async Task<InferenceResult> ProcessImageAsync(byte[] imageBytes)
        {
            await EnsureInitializedAsync();
            if (_predictor == null)
            {
                throw new InvalidOperationException("YOLO predictor is not initialized.");
            }

            using var image = Image.Load<Rgba32>(imageBytes);

            // 1. 运行检测
            var detectionResult = await _predictor.DetectAsync(image);

            // 2. --- 关键修改：提取坐标和数量 ---
            // (您已经有了 'DetectedCount' 的逻辑)
            int detectedCount = detectionResult.Count;
            // --- !!! 添加这一行来提取坐标 !!! ---
            List<Rectangle> coordinates = detectionResult
                                                .Select(box => box.Bounds)
                                                .ToList();

            // 3. 绘制图像
            using var plotted = await detectionResult.PlotImageAsync(image);
            byte[] finalImageBytes;
            using (var memoryStream = new MemoryStream())
            {
                await plotted.SaveAsPngAsync(memoryStream);
                finalImageBytes = memoryStream.ToArray();
            }

            // 4. --- 关键修改：返回包含坐标的完整结果 ---
            var inferenceResult = new InferenceResult
            {
                ProcessedImage = finalImageBytes,
                DetectedCount = detectedCount,  // (您已有的)
                BoxCoordinates = coordinates  // <-- 填充新属性
            };

            return inferenceResult;
        }
    }
}
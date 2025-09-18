// 文件: Services/YoloInferenceService.cs

using Compunet.YoloSharp;
using Compunet.YoloSharp.Plotting;
using Microsoft.Maui.Storage;
using OnnxInferMaui.Services;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using Image = SixLabors.ImageSharp.Image;

namespace OnnxInferMaui.Services // 确保命名空间正确
{
    public class YoloInferenceService : IInferenceService
    {
        private YoloPredictor? _predictor;
        private bool _isInitialized = false;

        // 使用 SemaphoreSlim 来确保 InitializeAsync 方法在多线程环境下只执行一次
        private static readonly SemaphoreSlim _initializationSemaphore = new SemaphoreSlim(1, 1);

        public YoloInferenceService()
        {
            // 构造函数现在完全是空的，不执行任何耗时或异步操作
        }

        // 核心逻辑: 在执行任何操作前，先确保服务已初始化
        private async Task EnsureInitializedAsync()
        {
            // 如果已经初始化，则直接返回
            if (_isInitialized)
            {
                return;
            }

            // 等待获取信号量，确保只有一个线程可以进入初始化代码块
            await _initializationSemaphore.WaitAsync();

            try
            {
                // 再次检查，防止在等待信号量期间其他线程已经完成了初始化
                if (_isInitialized)
                {
                    return;
                }

                var modelName = "yolov8s.onnx";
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
                // 释放信号量，允许其他可能在等待的线程继续
                _initializationSemaphore.Release();
            }
        }

        public async Task<byte[]> ProcessImage(byte[] imageBytes)
        {
            // 在执行实际处理前，调用我们的初始化守卫方法
            await EnsureInitializedAsync();

            if (_predictor == null)
            {
                throw new InvalidOperationException("YOLO predictor is not initialized.");
            }

            using var image = Image.Load<Rgba32>(imageBytes);
            var result = await _predictor.DetectAsync(image);
            using var plotted = await result.PlotImageAsync(image);
            using var memoryStream = new MemoryStream();
            await plotted.SaveAsPngAsync(memoryStream);
            return memoryStream.ToArray();
        }
    }
}
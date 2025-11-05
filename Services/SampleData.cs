namespace OnnxInferMaui.Services
{
    /// <summary>
    /// 用于在 Home 页和 Fitting 页之间传递的
    /// 包含所有颜色、浓度和 ROI 图像的数据记录
    /// </summary>
    public record SampleData(
        byte[] RoiImageBytes, // <-- 裁剪出的ROI图像
        int R,
        int G,
        int B,
        float H,
        float S,
        float V,
        float Concentration
    );
}
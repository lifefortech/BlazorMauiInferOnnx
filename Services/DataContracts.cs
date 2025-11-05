namespace OnnxInferMaui.Services
{
    // =================================================================
    // === 1. 定义“真实数据”合同 (包含用户输入的浓度) ===
    // 这是从 Home -> Fitting 传递的数据
    // =================================================================
    public record SampleData(
        byte[] RoiImageBytes,
        int R, int G, int B,
        float H, float S, float V,
        float ActualConcentration // <-- 真实浓度
    );

    // =================================================================
    // === 2. 定义“绘图数据”合同 (用于散点图) ===
    // 这是从 Fitting -> Plot 传递的数据
    // =================================================================
    public record DataPoint(float X, float Y);
}
using System.Collections.Generic;

// --- 1. 定义新的数据合同 (RawSample) ---
// 这是从 Home -> Fitting 传递的原始数据，不含浓度
public record RawSample(
    byte[] RoiImageBytes,
    int R, int G, int B,
    float H, float S, float V
);

// (这是用于 Plotting 页的数据，保持不变)
public record DataPoint(float X, float Y);

public class PlottingStateService
{
    // --- 2. 修改此属性以使用 RawSample ---
    public List<RawSample> CurrentSamples { get; set; } = new List<RawSample>();

    // --- (用于 Fitting -> Plot 的数据，保持不变) ---
    public List<DataPoint> ScatterPoints { get; set; } = new List<DataPoint>();
    public float Slope { get; set; }
    public float Intercept { get; set; }
    public double RSquared { get; set; }
    public string MethodName { get; set; }
    public string Equation { get; set; }
}
using System.Collections.Generic;

namespace OnnxInferMaui.Services
{
    // --- !!! 关键：删除此文件中所有的 'record SampleData(...)' 定义 !!! ---
    // --- !!! 关键：删除此文件中所有的 'record DataPoint(...)' 定义 !!! ---

    // =================================================================
    // === 共享服务类 ===
    // (此类现在*使用*在 DataContracts.cs 中定义的类)
    // =================================================================
    public class PlottingStateService
    {
        // 用于 Home -> Fitting (使用共享的 SampleData)
        public List<SampleData> CurrentSamples { get; set; } = new List<SampleData>();

        // 用于 Fitting -> Plot (使用共享的 DataPoint)
        public List<DataPoint> ScatterPoints { get; set; } = new List<DataPoint>();
        public float Slope { get; set; }
        public float Intercept { get; set; }
        public double RSquared { get; set; }
        public string MethodName { get; set; }
        public string Equation { get; set; }
    }
}
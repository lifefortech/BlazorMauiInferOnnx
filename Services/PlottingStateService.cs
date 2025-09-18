namespace OnnxInferMaui.Services // 确保是您的项目命名空间
{
    // 用于存储 (X, Y) 坐标的记录类型
    public record DataPoint(float X, float Y);

    // 单例服务，用于在页面间共享状态
    public class PlottingStateService
    {
        // 存储转换后的散点 (X,Y)
        public List<DataPoint>? ScatterPoints { get; set; }

        // 存储拟合参数
        public float Slope { get; set; }
        public float Intercept { get; set; }
        public double RSquared { get; set; }

        // (可选) 存储一些元数据
        public string MethodName { get; set; } = string.Empty;
        public string Equation { get; set; } = string.Empty;
    }
}
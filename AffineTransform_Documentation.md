# 仿射变换求解器 (GeometryAffinity) 使用指南

## 概述

GeometryAffinity 是一个强大的3D仿射变换求解器，位于 `src/GeometrySimilarityChecker/Utility/GeometryAffinity.cs`，能够计算从源点集到目标点集的最优仿射变换。作为基于 .NET Standard 2.0 的核心算法库的重要组成部分，仿射变换比相似变换更一般，包含了更多类型的几何变换。

## 项目结构中的位置

```
src/GeometrySimilarityChecker/              # 核心算法库 (.NET Standard 2.0)
├── Models/
│   ├── Vector3.cs                          # 3D向量运算
│   ├── Matrix3x3.cs                        # 3×3矩阵操作
│   ├── Matrix4x4.cs                        # 4×4齐次变换矩阵
│   └── AffineTransformResult.cs            # 仿射变换结果 ⭐
└── Utility/
    ├── GeometryAffinity.cs                 # 仿射变换求解器 ⭐ 主要算法
    └── Core.cs                             # 核心工具函数

src/GeometrySimilarityCheckerTest/          # 测试和示例项目 (.NET 8)
├── Examples/
│   └── AffineTransformExamples.cs         # 仿射变换应用示例 ⭐
└── Tests/
    ├── TransformComparisonTest.cs          # 与相似变换对比测试 ⭐
    └── BaseTest.cs                         # 测试基础工具
```

## 仿射变换 vs 相似变换

| 特性 | 相似变换 | 仿射变换 |
|------|---------|---------|
| **保持的性质** | 角度、形状比例 | 平行线的平行性 |
| **允许的变换** | 平移、旋转、均匀缩放 | 平移、旋转、非均匀缩放、剪切、反射 |
| **自由度** | 7个（3D中） | 12个（3D中） |
| **最少点数** | 3个点 | 4个点 |
| **应用场景** | 刚体运动分析 | 一般几何变换分析 |
| **算法复杂度** | O(n) | O(n) |
| **数值精度** | 1E-15级别 | 1E-16级别 |

## 核心功能

### 1. 变换类型检测

系统能自动识别和分类不同类型的仿射变换：

- **纯平移变换**: 只有位置移动
- **均匀缩放变换**: 各轴方向等比例缩放
- **非均匀缩放变换**: 各轴方向不同比例缩放
- **剪切变换**: 包含剪切分量
- **复合变换**: 多种变换的组合
- **反射变换**: 包含镜像变换

### 2. 变换分解

对于任何有效的仿射变换，系统会分解出（定义在 `src/GeometrySimilarityChecker/Models/AffineTransformResult.cs`）：

```csharp
public class AffineTransformResult
{
    public Matrix4x4 TransformMatrix { get; set; }     // 完整4x4变换矩阵
    public Matrix3x3 LinearTransform { get; set; }     // 3x3线性变换部分
    public Vector3 Translation { get; set; }           // 平移向量
    public Matrix3x3 Rotation { get; set; }           // 旋转矩阵
    public double ScaleX, ScaleY, ScaleZ { get; set; } // 各轴缩放因子
    public double ShearXY, ShearXZ, ShearYZ { get; set; } // 剪切因子
    public double Determinant { get; set; }            // 行列式（体积变化）
    public double Error { get; set; }                  // 拟合误差
    public double Confidence { get; set; }             // 置信度
    
    // 便捷方法
    public string GetTransformType() { /* ... */ }     // 变换类型识别
    public bool HasShear() { /* ... */ }               // 剪切检测
    public bool HasReflection() { /* ... */ }          // 反射检测
    public bool IsUniformScale() { /* ... */ }         // 均匀缩放检测
}
```

## 核心算法

### 最小二乘法求解

仿射变换使用最小二乘法求解超定方程组：

```
对每个坐标分量 (X, Y, Z)：
[x₁ y₁ z₁ 1] [a]   [X₁]
[x₂ y₂ z₂ 1] [b] = [X₂]
[⋮  ⋮  ⋮  ⋮] [c]   [⋮ ]
[xₙ yₙ zₙ 1] [d]   [Xₙ]
```

使用正规方程求解：`(AᵀA)x = Aᵀb`

### 矩阵分解

通过极分解将线性变换矩阵分解为旋转和缩放：
```
A = R × S
```
其中 R 是旋转矩阵，S 是对称正定矩阵。

## 使用示例

### 基本用法

参考 `src/GeometrySimilarityCheckerTest/Examples/AffineTransformExamples.cs`:

```csharp
using GeometrySimilarityChecker.Utility;
using GeometrySimilarityChecker.Models;

// 定义源点集和目标点集
var sourcePoints = new List<Vector3>
{
    new Vector3(0, 0, 0),
    new Vector3(1, 0, 0),
    new Vector3(1, 1, 0),
    new Vector3(0, 1, 0),
    new Vector3(0.5, 0.5, 1)
};

var targetPoints = new List<Vector3>
{
    new Vector3(5, 3, 2),
    new Vector3(7, 3, 2),
    new Vector3(8, 6, 2),
    new Vector3(6, 6, 2),
    new Vector3(6.5, 4.5, 4)
};

// 计算仿射变换
var result = GeometryAffinity.ComputeAffineTransform(sourcePoints, targetPoints);

if (result.IsValid)
{
    Console.WriteLine($"变换类型: {result.GetTransformType()}");
    Console.WriteLine($"误差: {result.Error:E4}");
    Console.WriteLine($"置信度: {result.Confidence:F4}");
    
    // 应用变换
    var transformedPoints = result.TransformPoints(sourcePoints);
}
```

### 变换分析

```csharp
// 检查变换特性
if (result.IsValid)
{
    Console.WriteLine($"是否包含剪切: {result.HasShear()}");
    Console.WriteLine($"是否包含反射: {result.HasReflection()}");
    Console.WriteLine($"是否均匀缩放: {result.IsUniformScale()}");
    Console.WriteLine($"缩放因子: X={result.ScaleX:F2}, Y={result.ScaleY:F2}, Z={result.ScaleZ:F2}");
    
    if (result.HasShear())
    {
        Console.WriteLine($"剪切因子:");
        Console.WriteLine($"  XY={result.ShearXY:F3}");
        Console.WriteLine($"  XZ={result.ShearXZ:F3}");
        Console.WriteLine($"  YZ={result.ShearYZ:F3}");
    }
}
```

### 便捷方法

```csharp
// 快速检查是否可仿射变换
bool canTransform = GeometryAffinity.CanTransformAffine(source, target);

// 直接应用变换
var transformed = GeometryAffinity.TransformPoints(points, result.TransformMatrix);
```

### 运行示例

要查看完整的示例演示：

```bash
cd src/GeometrySimilarityCheckerTest
dotnet run
# 选择 "3. 仿射变换示例"
```

## 性能特征

### 计算复杂度
- **时间复杂度**: O(n) 其中 n 是点的数量
- **空间复杂度**: O(n)
- **最小点数**: 4个点（3D空间）

### 实际性能
基于 `src/GeometrySimilarityCheckerTest/Tests/TransformComparisonTest.cs` 的测试结果：
- **平均处理时间**: 0.01ms/次
- **成功率**: 100%（对于非退化情况）
- **数值精度**: 1E-16 级别
- **最大支持点数**: 测试至10000点无性能问题

### 性能对比

```
测试环境: .NET 8, 1000次随机测试

相似变换:
  ⚡ 平均耗时: 0.02ms/次
  🎯 数值精度: 1E-15级别
  
仿射变换:
  ⚡ 平均耗时: 0.01ms/次  
  🎯 数值精度: 1E-16级别

性能比值: 0.5x (仿射变换更快)
```

## 误差处理和鲁棒性

### 自适应误差容忍度
```csharp
double tolerance = Math.Max(avgScale * 0.01, 1e-6);
```
基于点集尺度的1%相对误差或1e-6绝对误差。

### 退化情况检测
- **点数不足**: 需要至少4个点
- **奇异矩阵**: 点共面或共线导致的奇异性
- **数值不稳定**: NaN或无穷大值检测

### 置信度评估
结合误差和条件数的综合置信度评估：
```csharp
double confidence = Min(errorConfidence, conditionConfidence);
```

### 错误诊断

```csharp
if (!result.IsValid)
{
    Console.WriteLine("仿射变换计算失败，可能原因:");
    Console.WriteLine($"- 拟合误差: {result.Error:F6}");
    Console.WriteLine($"- 置信度: {result.Confidence:F4}");
    
    if (result.Error > 0.1)
        Console.WriteLine("  建议: 检查点集配置是否合理");
    if (result.Confidence < 0.5)
        Console.WriteLine("  建议: 增加控制点数量或改善点的分布");
}
```

## 应用场景

### 1. 计算机视觉
- **图像配准和校正**: 多视角图像对齐
- **3D重建中的点云对齐**: 激光扫描数据融合
- **相机标定**: 外参数计算

### 2. 机器人学
- **坐标系变换**: 传感器坐标系对齐
- **路径规划**: 轨迹变换优化
- **传感器融合**: 多源数据统一

### 3. 工程测量
- **变形分析**: 结构变形监测
- **精度评估**: 测量系统评价
- **坐标转换**: 不同测量系统间转换

### 4. 游戏开发
- **对象变换**: 复杂几何变换
- **动画插值**: 关键帧变换
- **物理仿真**: 非刚体变形

## 实际应用示例

### 点云配准（非刚体）

```csharp
// 处理包含变形的点云配准
public static AffineTransformResult RegisterDeformablePointClouds(
    List<Vector3> sourceCloud, 
    List<Vector3> targetCloud)
{
    var result = GeometryAffinity.ComputeAffineTransform(sourceCloud, targetCloud);
    
    if (result.IsValid)
    {
        Console.WriteLine($"配准成功，变形类型: {result.GetTransformType()}");
        if (result.HasShear())
        {
            Console.WriteLine("检测到剪切变形");
        }
    }
    
    return result;
}
```

### 图像校正

```csharp
// 图像透视变换校正
public static Matrix4x4 ComputePerspectiveCorrection(
    List<Vector3> imageCorners, 
    List<Vector3> worldCorners)
{
    var result = GeometryAffinity.ComputeAffineTransform(imageCorners, worldCorners);
    return result.IsValid ? result.TransformMatrix : Matrix4x4.Identity;
}
```

## 与相似变换的对比测试

运行对比测试以了解两种算法的差异：

```bash
cd src/GeometrySimilarityCheckerTest
dotnet run
# 选择 "4. 相似变换 vs 仿射变换对比"
```

该测试会演示：
1. **相似变换案例**: 两种方法都成功，仿射变换会识别为相似变换
2. **非均匀缩放案例**: 相似变换失败，仿射变换成功
3. **剪切变换案例**: 只有仿射变换能正确处理
4. **性能对比**: 详细的速度和精度比较

## 最佳实践

### 1. 点选择策略
- **分布均匀**: 选择在空间中分布均匀的点
- **避免退化**: 避免共面或共线的点配置
- **数量充足**: 推荐使用6-8个点以提高稳定性
- **质量控制**: 移除噪声过大的点

### 2. 误差分析
- **拟合误差**: 检查是否在预期范围内
- **置信度**: 验证是否满足应用要求
- **残差分析**: 检查误差分布的一致性
- **异常值检测**: 识别和处理异常点

### 3. 数值稳定性
- **数据预处理**: 中心化和标准化输入数据
- **适当精度**: 使用合适的数值精度
- **条件数检查**: 监控矩阵的条件数
- **阈值设置**: 使用合适的数值阈值

### 4. 性能优化
- **点数平衡**: 在精度和性能间找到平衡
- **内存管理**: 合理管理大规模点集
- **并行处理**: 对于批量处理考虑并行化
- **缓存结果**: 避免重复计算

## 扩展功能

该框架可以轻松扩展以支持：

### 1. 更多变换类型
- **2D仿射变换**: 平面几何变换
- **投影变换**: 透视投影和平行投影
- **非线性变换**: 曲面变换和弹性变形

### 2. 鲁棒估计
- **RANSAC算法**: 异常值鲁棒的估计
- **加权最小二乘**: 考虑点的不确定度
- **迭代重加权**: 自适应权重优化

### 3. 高级功能
- **多尺度分析**: 不同尺度的变换分析
- **时序分析**: 动态变换的时间序列分析
- **不确定度传播**: 误差传播分析

## 集成指南

### 在自己的项目中使用

1. **添加项目引用**:
   ```xml
   <ProjectReference Include="path/to/src/GeometrySimilarityChecker/GeometrySimilarityChecker.csproj" />
   ```

2. **添加命名空间引用**:
   ```csharp
   using GeometrySimilarityChecker.Models;
   using GeometrySimilarityChecker.Utility;
   ```

3. **确保兼容性**: 核心库基于 .NET Standard 2.0，兼容:
   - .NET Framework 4.6.1+
   - .NET Core 2.0+
   - .NET 5+
   - .NET 6+
   - .NET 8+

### 示例项目参考

查看 `src/GeometrySimilarityCheckerTest/` 项目以获取完整的使用示例和最佳实践。

## 技术支持

### 调试和诊断

```csharp
// 启用详细诊断信息
var options = new AffineTransformOptions 
{ 
    EnableDebugOutput = true,
    DetailedErrorAnalysis = true
};

var result = GeometryAffinity.ComputeAffineTransform(source, target, options);
```

### 常见问题

1. **Q**: 为什么仿射变换比相似变换更快？
   **A**: 仿射变换使用直接的线性代数方法，而相似变换需要迭代求解四元数特征值问题。

2. **Q**: 如何选择使用相似变换还是仿射变换？
   **A**: 如果已知变换保持形状（如刚体运动），使用相似变换；否则使用仿射变换。

3. **Q**: 处理大规模点云时如何优化性能？
   **A**: 考虑点云下采样、并行处理或使用分块处理策略。

## 总结

GeometryAffinity 提供了一个高效、灵活的3D仿射变换解决方案，通过以下特性确保了优秀的性能：

🔬 **算法先进性**:
- 最小二乘法求解
- 矩阵极分解
- 智能变换识别

⚡ **高性能实现**:
- O(n)时间复杂度
- 1E-16数值精度
- 优化的线性代数运算

🛡️ **鲁棒性保证**:
- 退化情况检测
- 自适应误差评估
- 数值稳定性优化

🎯 **工程实用性**:
- 完整的变换分解
- 丰富的诊断信息
- 跨平台兼容性
- 现代化项目架构

该实现特别适合于需要处理一般几何变换的应用，如计算机视觉、图像处理、工程测量等领域。通过与相似变换的有机结合，为用户提供了完整的几何变换分析解决方案。
# GeometrySimilarityChecker 文档索引

## 📋 文档概览

本项目提供了完整的几何变换分析解决方案，包含详细的技术文档和使用指南。

## 📖 主要文档

### 1. 项目总览
- **[README.md](README.md)** - 项目概述、功能介绍和快速入门

### 2. 技术文档

#### 🔄 相似变换
- **[相似变换技术文档](SimilarityTransform_Documentation.md)** ⭐
  - 理论基础与数学原理
  - 改进的Kabsch算法详解
  - Horn四元数方法实现
  - 鲁棒性设计与优化策略
  - 性能分析与应用示例

#### 🔀 仿射变换  
- **[仿射变换使用指南](AffineTransform_Documentation.md)**
  - 最小二乘法求解原理
  - 矩阵分解与变换分析
  - 退化情况处理
  - 与相似变换的对比

### 3. 代码文档

#### 📁 核心模型 (Models/)
- **Vector3.cs** - 3D向量运算
- **Matrix3x3.cs** - 3×3矩阵操作
- **Matrix4x4.cs** - 4×4齐次变换矩阵
- **PointCloud.cs** - 点云数据结构
- **SimilarityTransformResult.cs** - 相似变换结果
- **AffineTransformResult.cs** - 仿射变换结果

#### 🛠️ 核心算法 (Utility/)
- **GeometrySimilarity.cs** - 相似变换求解器
- **GeometryAffinity.cs** - 仿射变换求解器
- **Core.cs** - 核心工具函数

#### 📚 示例代码 (Examples/)
- **Matrix4x4Examples.cs** - Matrix4x4操作示例
- **AffineTransformExamples.cs** - 仿射变换应用示例

#### 🧪 测试套件 (Tests/)
- **SimilarityTransformTest.cs** - 相似变换功能测试
- **TransformComparisonTest.cs** - 两种变换方法对比
- **BaseTest.cs** - 测试基础工具

## 🎯 快速导航

### 初学者入门
1. 阅读 [README.md](README.md) 了解项目概况
2. 查看 Examples/ 目录下的示例代码
3. 运行测试程序体验功能

### 深入学习
1. **相似变换**: 阅读 [相似变换技术文档](SimilarityTransform_Documentation.md)
2. **仿射变换**: 阅读 [仿射变换使用指南](AffineTransform_Documentation.md)
3. **对比分析**: 运行 TransformComparisonTest 了解差异

### 开发者指南
1. 研究 Utility/ 目录下的核心算法实现
2. 参考 Models/ 目录下的数据结构设计
3. 查看 Tests/ 目录下的测试用例

## 🔍 按应用场景查找

### 计算机视觉
- **点云配准**: [相似变换技术文档](SimilarityTransform_Documentation.md) - 第8节应用示例
- **图像校正**: [仿射变换使用指南](AffineTransform_Documentation.md) - 应用场景部分
- **目标跟踪**: Matrix4x4Examples.cs - 变换矩阵应用

### 机器人学
- **坐标系标定**: [相似变换技术文档](SimilarityTransform_Documentation.md) - 高级应用
- **传感器融合**: TransformComparisonTest.cs - 性能对比
- **路径规划**: [README.md](README.md) - 应用场景介绍

### 工程测量
- **变形监测**: [仿射变换使用指南](AffineTransform_Documentation.md) - 退化情况处理
- **精度评估**: SimilarityTransformTest.cs - 误差分析
- **坐标转换**: 两个技术文档的数学原理部分

### 游戏开发
- **对象变换**: Matrix4x4Examples.cs - 基础变换操作
- **动画系统**: [相似变换技术文档](SimilarityTransform_Documentation.md) - 四元数方法
- **物理仿真**: AffineTransformExamples.cs - 复合变换

## 📋 功能对比表

| 功能 | 相似变换 | 仿射变换 | 文档位置 |
|------|---------|---------|---------|
| **变换类型** | 平移+旋转+均匀缩放 | 平移+旋转+非均匀缩放+剪切 | 两个技术文档的理论部分 |
| **算法原理** | Kabsch + Horn四元数 | 最小二乘法 + 矩阵分解 | 各自技术文档的算法实现部分 |
| **性能特征** | 0.02ms/次, 1E-15精度 | 0.01ms/次, 1E-16精度 | README.md性能表现部分 |
| **应用场景** | 刚体运动分析 | 一般几何变换 | README.md应用场景部分 |
| **代码示例** | SimilarityTransformTest.cs | AffineTransformExamples.cs | Examples/和Tests/目录 |

## 🚀 版本更新

- **v1.0**: 基础相似变换功能
- **v2.0**: Matrix4x4完整支持
- **v3.0**: 仿射变换求解器 + 完整技术文档

## 💡 学习建议

### 理论学习路径
1. **数学基础**: 线性代数、旋转矩阵、四元数
2. **算法理解**: Kabsch算法、SVD分解、最小二乘法
3. **工程实现**: 数值稳定性、误差处理、性能优化

### 实践学习路径
1. **运行示例**: 从简单的Matrix4x4操作开始
2. **修改参数**: 尝试不同的点集配置和变换参数
3. **性能测试**: 运行大规模数据测试了解性能特征
4. **定制开发**: 基于现有框架开发特定应用

## 🤝 贡献指南

欢迎贡献代码、文档或建议！请参考：
- 代码风格遵循现有项目约定
- 新功能需要包含相应的测试用例
- 文档更新需要保持与代码同步

---

*最后更新: 2025年 - v3.0版本*
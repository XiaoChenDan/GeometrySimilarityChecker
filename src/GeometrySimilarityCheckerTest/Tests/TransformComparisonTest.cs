using GeometrySimilarityChecker.Models;
using GeometrySimilarityChecker.Utility;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GeometrySimilarityChecker.Tests
{
    /// <summary>
    /// 相似变换与仿射变换对比测试
    /// </summary>
    public static class TransformComparisonTest
    {
        /// <summary>
        /// 运行对比测试
        /// </summary>
        public static void RunComparison()
        {
            Console.WriteLine("=== 相似变换 vs 仿射变换对比测试 ===");
            Console.WriteLine();

            // 测试1: 相似变换案例（两种方法都应该成功）
            TestSimilarityCase();

            // 测试2: 非均匀缩放案例（只有仿射变换应该成功）
            TestNonUniformScalingCase();

            // 测试3: 剪切变换案例（只有仿射变换应该成功）
            TestShearCase();

            // 测试4: 性能对比
            PerformanceComparison();
        }

        /// <summary>
        /// 测试相似变换案例
        /// </summary>
        private static void TestSimilarityCase()
        {
            Console.WriteLine("测试1: 相似变换案例（均匀缩放 + 旋转 + 平移）");
            Console.WriteLine("两种方法都应该成功，仿射变换会识别为相似变换");
            Console.WriteLine();

            // 创建源点集
            var source = new List<Vector3>
            {
                new Vector3(0, 0, 0),
                new Vector3(1, 0, 0),
                new Vector3(1, 1, 0),
                new Vector3(0, 1, 0),
                new Vector3(0.5, 0.5, 1)
            };

            // 应用相似变换：2倍缩放 + 绕Z轴90度旋转 + 平移(5,3,2)
            var target = source.Select(p =>
            {
                var scaled = p * 2.0; // 均匀缩放
                var rotated = new Vector3(-scaled.Y, scaled.X, scaled.Z); // 90度旋转
                return rotated + new Vector3(5, 3, 2); // 平移
            }).ToList();

            // 相似变换测试
            var similarityResult = GeometrySimilarity.ComputeSimilarityTransform(source, target);
            Console.WriteLine("相似变换结果:");
            Console.WriteLine($"  成功: {similarityResult.IsSimilar}");
            if (similarityResult.IsSimilar)
            {
                Console.WriteLine($"  缩放: {similarityResult.Scale:F4}");
                Console.WriteLine($"  误差: {similarityResult.Error:E4}");
                Console.WriteLine($"  置信度: {similarityResult.Confidence:F4}");
            }

            // 仿射变换测试
            var affineResult = GeometryAffinity.ComputeAffineTransform(source, target);
            Console.WriteLine("仿射变换结果:");
            Console.WriteLine($"  成功: {affineResult.IsValid}");
            if (affineResult.IsValid)
            {
                Console.WriteLine($"  类型: {affineResult.GetTransformType()}");
                Console.WriteLine($"  缩放: ({affineResult.ScaleX:F2}, {affineResult.ScaleY:F2}, {affineResult.ScaleZ:F2})");
                Console.WriteLine($"  误差: {affineResult.Error:E4}");
                Console.WriteLine($"  置信度: {affineResult.Confidence:F4}");
                Console.WriteLine($"  均匀缩放: {affineResult.IsUniformScale()}");
            }
            Console.WriteLine();
        }

        /// <summary>
        /// 测试非均匀缩放案例
        /// </summary>
        private static void TestNonUniformScalingCase()
        {
            Console.WriteLine("测试2: 非均匀缩放案例");
            Console.WriteLine("相似变换应该失败，仿射变换应该成功");
            Console.WriteLine();

            var source = new List<Vector3>
            {
                new Vector3(0, 0, 0),
                new Vector3(1, 0, 0),
                new Vector3(1, 1, 0),
                new Vector3(0, 1, 0),
                new Vector3(0.5, 0.5, 1)
            };

            // 应用非均匀缩放
            var target = source.Select(p => new Vector3(p.X * 2, p.Y * 3, p.Z * 1.5) + new Vector3(1, 1, 1)).ToList();

            // 相似变换测试
            var similarityResult = GeometrySimilarity.ComputeSimilarityTransform(source, target);
            Console.WriteLine("相似变换结果:");
            Console.WriteLine($"  成功: {similarityResult.IsSimilar}");
            if (similarityResult.IsSimilar)
            {
                Console.WriteLine($"  误差: {similarityResult.Error:E4}");
            }

            // 仿射变换测试
            var affineResult = GeometryAffinity.ComputeAffineTransform(source, target);
            Console.WriteLine("仿射变换结果:");
            Console.WriteLine($"  成功: {affineResult.IsValid}");
            if (affineResult.IsValid)
            {
                Console.WriteLine($"  类型: {affineResult.GetTransformType()}");
                Console.WriteLine($"  缩放: ({affineResult.ScaleX:F2}, {affineResult.ScaleY:F2}, {affineResult.ScaleZ:F2})");
                Console.WriteLine($"  误差: {affineResult.Error:E4}");
                Console.WriteLine($"  均匀缩放: {affineResult.IsUniformScale()}");
            }
            Console.WriteLine();
        }

        /// <summary>
        /// 测试剪切变换案例
        /// </summary>
        private static void TestShearCase()
        {
            Console.WriteLine("测试3: 剪切变换案例");
            Console.WriteLine("相似变换应该失败，仿射变换应该成功");
            Console.WriteLine();

            var source = new List<Vector3>
            {
                new Vector3(0, 0, 0),
                new Vector3(1, 0, 0),
                new Vector3(1, 1, 0),
                new Vector3(0, 1, 0),
                new Vector3(0, 0, 1),
                new Vector3(1, 0, 1)
            };

            // 应用剪切变换
            var target = source.Select(p => new Vector3(
                p.X + 0.3 * p.Y,  // X方向剪切
                p.Y + 0.2 * p.Z,  // Y方向剪切
                p.Z
            )).ToList();

            // 相似变换测试
            var similarityResult = GeometrySimilarity.ComputeSimilarityTransform(source, target);
            Console.WriteLine("相似变换结果:");
            Console.WriteLine($"  成功: {similarityResult.IsSimilar}");
            if (similarityResult.IsSimilar)
            {
                Console.WriteLine($"  误差: {similarityResult.Error:E4}");
            }
            else
            {
                Console.WriteLine($"  误差: {similarityResult.Error:F6}");
            }

            // 仿射变换测试
            var affineResult = GeometryAffinity.ComputeAffineTransform(source, target);
            Console.WriteLine("仿射变换结果:");
            Console.WriteLine($"  成功: {affineResult.IsValid}");
            if (affineResult.IsValid)
            {
                Console.WriteLine($"  类型: {affineResult.GetTransformType()}");
                Console.WriteLine($"  误差: {affineResult.Error:E4}");
                Console.WriteLine($"  包含剪切: {affineResult.HasShear()}");
                Console.WriteLine($"  剪切因子: XY={affineResult.ShearXY:F3}, XZ={affineResult.ShearXZ:F3}, YZ={affineResult.ShearYZ:F3}");
            }
            Console.WriteLine();
        }

        /// <summary>
        /// 性能对比测试
        /// </summary>
        private static void PerformanceComparison()
        {
            Console.WriteLine("测试4: 性能对比");
            Console.WriteLine();

            var random = new Random(42);
            int testCount = 1000;

            // 生成测试数据
            var testCases = new List<(List<Vector3> source, List<Vector3> target)>();
            for (int i = 0; i < testCount; i++)
            {
                var source = new List<Vector3>();
                for (int j = 0; j < 6; j++)
                {
                    source.Add(new Vector3(
                        random.NextDouble() * 10 - 5,
                        random.NextDouble() * 10 - 5,
                        random.NextDouble() * 10 - 5
                    ));
                }

                // 生成相似变换目标
                var scale = 1 + random.NextDouble() * 2;
                var target = source.Select(p => p * scale + new Vector3(
                    random.NextDouble() * 4 - 2,
                    random.NextDouble() * 4 - 2,
                    random.NextDouble() * 4 - 2
                )).ToList();

                testCases.Add((source, target));
            }

            // 测试相似变换性能
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int similaritySuccess = 0;
            for (int i = 0; i < testCount; i++)
            {
                var result = GeometrySimilarity.ComputeSimilarityTransform(testCases[i].source, testCases[i].target);
                if (result.IsSimilar) similaritySuccess++;
            }
            sw.Stop();
            var similarityTime = sw.ElapsedMilliseconds;

            // 测试仿射变换性能
            sw.Restart();
            int affineSuccess = 0;
            for (int i = 0; i < testCount; i++)
            {
                var result = GeometryAffinity.ComputeAffineTransform(testCases[i].source, testCases[i].target);
                if (result.IsValid && result.Error < 1e-10) affineSuccess++;
            }
            sw.Stop();
            var affineTime = sw.ElapsedMilliseconds;

            Console.WriteLine($"测试数量: {testCount}");
            Console.WriteLine();
            Console.WriteLine("相似变换:");
            Console.WriteLine($"  成功次数: {similaritySuccess}");
            Console.WriteLine($"  总耗时: {similarityTime}ms");
            Console.WriteLine($"  平均耗时: {similarityTime / (double)testCount:F3}ms/次");
            Console.WriteLine($"  成功率: {similaritySuccess * 100.0 / testCount:F1}%");
            Console.WriteLine();
            Console.WriteLine("仿射变换:");
            Console.WriteLine($"  成功次数: {affineSuccess}");
            Console.WriteLine($"  总耗时: {affineTime}ms");
            Console.WriteLine($"  平均耗时: {affineTime / (double)testCount:F3}ms/次");
            Console.WriteLine($"  成功率: {affineSuccess * 100.0 / testCount:F1}%");
            Console.WriteLine();
            Console.WriteLine($"性能比值: {(double)affineTime / similarityTime:F2}x (仿射/相似)");
        }
    }
}
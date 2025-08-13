using GeometrySimilarityChecker.Models;
using GeometrySimilarityChecker.Utility;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GeometrySimilarityChecker.Examples
{
    /// <summary>
    /// 仿射变换使用示例
    /// </summary>
    public static class AffineTransformExamples
    {
        /// <summary>
        /// 演示基本仿射变换
        /// </summary>
        public static void BasicAffineTransformExample()
        {
            Console.WriteLine("=== 基本仿射变换示例 ===");

            // 创建源点集（正方形的四个顶点 + 一个额外点）
            var sourcePoints = new List<Vector3>
            {
                new Vector3(0, 0, 0),
                new Vector3(1, 0, 0),
                new Vector3(1, 1, 0),
                new Vector3(0, 1, 0),
                new Vector3(0.5, 0.5, 1)  // 额外的3D点
            };

            // 手动创建目标点集（非均匀缩放 + 剪切 + 平移）
            var targetPoints = new List<Vector3>
            {
                new Vector3(5, 3, 2),      // (0,0,0) -> 缩放、剪切、平移
                new Vector3(7, 3, 2),      // (1,0,0) -> 
                new Vector3(8, 6, 2),      // (1,1,0) -> 
                new Vector3(6, 6, 2),      // (0,1,0) -> 
                new Vector3(6.5, 4.5, 4)   // (0.5,0.5,1) -> 
            };

            Console.WriteLine("源点集:");
            sourcePoints.ForEach(p => Console.WriteLine($"  {p}"));
            Console.WriteLine("\n目标点集:");
            targetPoints.ForEach(p => Console.WriteLine($"  {p}"));

            // 计算仿射变换
            var result = GeometryAffinity.ComputeAffineTransform(sourcePoints, targetPoints);

            Console.WriteLine($"\n仿射变换结果:");
            Console.WriteLine(result.ToSimpleString());

            if (result.IsValid)
            {
                Console.WriteLine($"\n详细分析:");
                Console.WriteLine($"变换类型: {result.GetTransformType()}");
                Console.WriteLine($"是否包含剪切: {result.HasShear()}");
                Console.WriteLine($"是否包含反射: {result.HasReflection()}");
                Console.WriteLine($"是否均匀缩放: {result.IsUniformScale()}");

                // 验证变换
                Console.WriteLine("\n变换验证:");
                var transformedPoints = result.TransformPoints(sourcePoints);
                for (int i = 0; i < sourcePoints.Count; i++)
                {
                    var error = (transformedPoints[i] - targetPoints[i]).Length();
                    Console.WriteLine($"  {sourcePoints[i]} -> {transformedPoints[i]} (目标: {targetPoints[i]}, 误差: {error:E4})");
                }
            }
        }

        /// <summary>
        /// 演示不同类型的仿射变换
        /// </summary>
        public static void DifferentAffineTransformTypes()
        {
            Console.WriteLine("\n=== 不同类型的仿射变换示例 ===");

            // 基础立方体点集
            var cube = new List<Vector3>
            {
                new Vector3(0, 0, 0),
                new Vector3(1, 0, 0),
                new Vector3(1, 1, 0),
                new Vector3(0, 1, 0),
                new Vector3(0, 0, 1),
                new Vector3(1, 0, 1),
                new Vector3(1, 1, 1),
                new Vector3(0, 1, 1)
            };

            // 测试1: 纯平移
            Console.WriteLine("\n1. 纯平移变换:");
            var translated = cube.Select(p => p + new Vector3(5, 3, -2)).ToList();
            TestAffineTransform(cube, translated);

            // 测试2: 均匀缩放
            Console.WriteLine("\n2. 均匀缩放变换:");
            var uniformScaled = cube.Select(p => p * 2.5).ToList();
            TestAffineTransform(cube, uniformScaled);

            // 测试3: 非均匀缩放
            Console.WriteLine("\n3. 非均匀缩放变换:");
            var nonUniformScaled = cube.Select(p => new Vector3(p.X * 2, p.Y * 1.5, p.Z * 3)).ToList();
            TestAffineTransform(cube, nonUniformScaled);

            // 测试4: 剪切变换
            Console.WriteLine("\n4. 剪切变换:");
            var sheared = cube.Select(p => new Vector3(p.X + 0.5 * p.Y, p.Y + 0.3 * p.Z, p.Z)).ToList();
            TestAffineTransform(cube, sheared);

            // 测试5: 复合变换（缩放 + 剪切 + 平移）
            Console.WriteLine("\n5. 复合变换:");
            var complex = cube.Select(p => 
            {
                // 先缩放
                var scaled = new Vector3(p.X * 1.5, p.Y * 2, p.Z * 0.8);
                // 再剪切
                var sheared = new Vector3(scaled.X + 0.3 * scaled.Y, scaled.Y, scaled.Z + 0.2 * scaled.X);
                // 最后平移
                return sheared + new Vector3(10, -5, 3);
            }).ToList();
            TestAffineTransform(cube, complex);
        }

        /// <summary>
        /// 演示退化情况的处理
        /// </summary>
        public static void DegenerateCaseExample()
        {
            Console.WriteLine("\n=== 退化情况处理示例 ===");

            // 测试1: 点数不足
            Console.WriteLine("\n1. 点数不足的情况:");
            var fewPoints = new List<Vector3>
            {
                new Vector3(0, 0, 0),
                new Vector3(1, 0, 0),
                new Vector3(0, 1, 0)  // 只有3个点，不足以确定3D仿射变换
            };
            var fewTargets = new List<Vector3>
            {
                new Vector3(1, 1, 1),
                new Vector3(2, 1, 1),
                new Vector3(1, 2, 1)
            };
            TestAffineTransform(fewPoints, fewTargets);

            // 测试2: 共面点
            Console.WriteLine("\n2. 共面点的情况:");
            var coplanarPoints = new List<Vector3>
            {
                new Vector3(0, 0, 0),
                new Vector3(1, 0, 0),
                new Vector3(1, 1, 0),
                new Vector3(0, 1, 0),
                new Vector3(0.5, 0.5, 0)  // 所有点都在z=0平面上
            };
            var coplanarTargets = new List<Vector3>
            {
                new Vector3(0, 0, 5),
                new Vector3(2, 0, 5),
                new Vector3(2, 3, 5),
                new Vector3(0, 3, 5),
                new Vector3(1, 1.5, 5)
            };
            TestAffineTransform(coplanarPoints, coplanarTargets);
        }

        /// <summary>
        /// 性能测试
        /// </summary>
        public static void PerformanceTest()
        {
            Console.WriteLine("\n=== 仿射变换性能测试 ===");

            var random = new Random(42);
            int testCount = 100;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int successCount = 0;

            for (int i = 0; i < testCount; i++)
            {
                // 生成随机点集
                var points = new List<Vector3>();
                for (int j = 0; j < 8; j++)
                {
                    points.Add(new Vector3(
                        random.NextDouble() * 10 - 5,
                        random.NextDouble() * 10 - 5,
                        random.NextDouble() * 10 - 5
                    ));
                }

                // 应用随机仿射变换
                var targets = points.Select(p => new Vector3(
                    1.5 * p.X + 0.2 * p.Y + 3,
                    0.1 * p.X + 2.0 * p.Y + 0.3 * p.Z - 1,
                    0.8 * p.Z + 0.1 * p.X + 2
                )).ToList();

                var result = GeometryAffinity.ComputeAffineTransform(points, targets);
                if (result.IsValid && result.Error < 1e-10) successCount++;
            }

            sw.Stop();
            Console.WriteLine($"执行{testCount}次仿射变换计算，成功{successCount}次");
            Console.WriteLine($"总耗时: {sw.ElapsedMilliseconds}ms，平均: {sw.ElapsedMilliseconds / (double)testCount:F2}ms/次");
            Console.WriteLine($"成功率: {(double)successCount / testCount * 100:F1}%");
        }

        /// <summary>
        /// 辅助方法：测试仿射变换
        /// </summary>
        private static void TestAffineTransform(List<Vector3> source, List<Vector3> target)
        {
            var result = GeometryAffinity.ComputeAffineTransform(source, target);
            if (result.IsValid)
            {
                Console.WriteLine($"  成功: {result.GetTransformType()}, 误差: {result.Error:E4}");
            }
            else
            {
                Console.WriteLine($"  失败: {result.ErrorMessage}");
            }
        }

        /// <summary>
        /// 运行所有示例
        /// </summary>
        public static void RunAllExamples()
        {
            BasicAffineTransformExample();
            DifferentAffineTransformTypes();
            DegenerateCaseExample();
            PerformanceTest();
        }
    }
}
using GeometrySimilarityChecker.Models;
using GeometrySimilarityChecker.Utility;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GeometrySimilarityChecker.Examples
{
    /// <summary>
    /// Matrix4x4使用示例
    /// </summary>
    public static class Matrix4x4Examples
    {
        /// <summary>
        /// 演示Matrix4x4的基本使用
        /// </summary>
        public static void BasicMatrix4x4Example()
        {
            Console.WriteLine("=== Matrix4x4基本使用示例 ===");

            // 1. 创建基本变换矩阵
            var translation = Matrix4x4.CreateTranslation(new Vector3(5, 3, -2));
            var scale = Matrix4x4.CreateScale(2.0);
            var rotation3x3 = new Matrix3x3
            {
                M11 = 0, M12 = -1, M13 = 0,  // 绕Z轴旋转90度
                M21 = 1, M22 = 0, M23 = 0,
                M31 = 0, M32 = 0, M33 = 1
            };
            var rotation = Matrix4x4.CreateFrom3x3(rotation3x3);

            Console.WriteLine("平移矩阵:");
            Console.WriteLine(translation);
            Console.WriteLine("\n缩放矩阵:");
            Console.WriteLine(scale);
            Console.WriteLine("\n旋转矩阵:");
            Console.WriteLine(rotation);

            // 2. 组合变换：先缩放，再旋转，最后平移
            var combined = translation * rotation * scale;
            Console.WriteLine("\n组合变换矩阵 (T*R*S):");
            Console.WriteLine(combined);

            // 3. 应用变换到点
            var point = new Vector3(1, 0, 0);
            var transformedPoint = combined * point;
            Console.WriteLine($"\n原始点: {point}");
            Console.WriteLine($"变换后: {transformedPoint}");
        }

        /// <summary>
        /// 演示如何从相似变换结果中提取和使用4x4矩阵
        /// </summary>
        public static void SimilarityTransformExample()
        {
            Console.WriteLine("\n=== 相似变换Matrix4x4示例 ===");

            // 创建源点集（正方形的四个顶点）
            var sourcePoints = new List<Vector3>
            {
                new Vector3(0, 0, 0),
                new Vector3(1, 0, 0),
                new Vector3(1, 1, 0),
                new Vector3(0, 1, 0)
            };

            // 手动创建目标点集
            // 变换顺序：先缩放2倍，再绕Z轴逆时针旋转90度，最后平移到(10,5,0)
            // 旋转90度的矩阵: [0 -1; 1 0]，即 (x,y) -> (-y, x)
            var targetPoints = new List<Vector3>
            {
                new Vector3(10, 5, 0),     // (0,0) -> 缩放2 -> (0,0) -> 旋转90° -> (0,0) -> 平移 -> (10,5)
                new Vector3(10, 7, 0),     // (1,0) -> 缩放2 -> (2,0) -> 旋转90° -> (0,2) -> 平移 -> (10,7)
                new Vector3(8, 7, 0),      // (1,1) -> 缩放2 -> (2,2) -> 旋转90° -> (-2,2) -> 平移 -> (8,7)
                new Vector3(8, 5, 0)       // (0,1) -> 缩放2 -> (0,2) -> 旋转90° -> (-2,0) -> 平移 -> (8,5)
            };

            Console.WriteLine("源点集:");
            sourcePoints.ForEach(p => Console.WriteLine($"  {p}"));
            Console.WriteLine("\n目标点集:");
            targetPoints.ForEach(p => Console.WriteLine($"  {p}"));

            // 验证手动变换是否正确
            Console.WriteLine("\n验证手动变换逻辑:");
            var scale = 2.0;
            var rotation = new Matrix3x3
            {
                M11 = 0, M12 = -1, M13 = 0,  // 绕Z轴逆时针旋转90度
                M21 = 1, M22 = 0, M23 = 0,
                M31 = 0, M32 = 0, M33 = 1
            };
            var translation = new Vector3(10, 5, 0);

            var verifiedPoints = new List<Vector3>();
            for (int i = 0; i < sourcePoints.Count; i++)
            {
                var scaled = sourcePoints[i] * scale;
                var rotated = rotation.Multiply(scaled);
                var transformed = rotated + translation;
                verifiedPoints.Add(transformed);
                Console.WriteLine($"  {sourcePoints[i]} -> 缩放 -> {scaled} -> 旋转 -> {rotated} -> 平移 -> {transformed}");
            }

            // 计算相似变换
            var result = GeometrySimilarity.ComputeSimilarityTransform(sourcePoints, verifiedPoints);

            Console.WriteLine($"\n算法结果: 错误={result.Error:F6}, 置信度={result.Confidence:F4}, 相似={result.IsSimilar}");
            if (!result.IsSimilar)
            {
                Console.WriteLine($"检测到的缩放: {result.Scale:F4}");
                Console.WriteLine($"检测到的旋转矩阵:\n{result.Rotation}");
                Console.WriteLine($"检测到的平移: {result.Translation}");
                
                // 测试算法计算的变换
                Console.WriteLine("\n用算法结果变换源点:");
                for (int i = 0; i < sourcePoints.Count; i++)
                {
                    var transformed = result.Rotation.Multiply(result.Scale * sourcePoints[i]) + result.Translation;
                    var error = (transformed - verifiedPoints[i]).Length();
                    Console.WriteLine($"  {sourcePoints[i]} -> {transformed} (目标: {verifiedPoints[i]}, 误差: {error:F6})");
                }
            }

            if (result.IsSimilar)
            {
                Console.WriteLine("\n检测到相似变换!");
                Console.WriteLine($"缩放因子: {result.Scale:F4}");
                Console.WriteLine($"平移向量: {result.Translation}");
                Console.WriteLine("\n旋转矩阵:");
                Console.WriteLine(result.Rotation);
                
                Console.WriteLine("\n完整的4x4变换矩阵:");
                Console.WriteLine(result.TransformMatrix);

                // 验证变换
                Console.WriteLine("\n验证变换结果:");
                var transformedByResult = result.TransformPoints(sourcePoints);
                for (int i = 0; i < sourcePoints.Count; i++)
                {
                    var error = (transformedByResult[i] - verifiedPoints[i]).Length();
                    Console.WriteLine($"  {sourcePoints[i]} -> {transformedByResult[i]} (目标: {verifiedPoints[i]}, 误差: {error:E4})");
                }
            }
            else
            {
                // 尝试简化的测试案例
                Console.WriteLine("\n尝试简化测试案例（仅缩放和平移）:");
                var simpleTargets = sourcePoints.Select(p => p * 2.0 + new Vector3(5, 3, 0)).ToList();
                var simpleResult = GeometrySimilarity.ComputeSimilarityTransform(sourcePoints, simpleTargets);
                
                if (simpleResult.IsSimilar)
                {
                    Console.WriteLine("简化案例成功!");
                    Console.WriteLine($"缩放: {simpleResult.Scale:F4}, 平移: {simpleResult.Translation}");
                }
                else
                {
                    Console.WriteLine($"简化案例也失败。错误: {simpleResult.Error:F6}");
                }
            }
        }

        /// <summary>
        /// 演示Matrix4x4的高级操作
        /// </summary>
        public static void AdvancedMatrix4x4Example()
        {
            Console.WriteLine("\n=== Matrix4x4高级操作示例 ===");

            // 创建一个复杂的变换矩阵
            var matrix = new Matrix4x4(
                2, 0, 0, 10,
                0, 2, 0, 5,
                0, 0, 2, -3,
                0, 0, 0, 1
            );

            Console.WriteLine("原始矩阵:");
            Console.WriteLine(matrix);

            // 提取组件
            Console.WriteLine($"\n行列式: {matrix.Determinant():F4}");
            Console.WriteLine($"3x3旋转部分:\n{matrix.GetRotationMatrix()}");
            Console.WriteLine($"平移部分: {matrix.GetTranslation()}");

            // 矩阵运算
            var identity = Matrix4x4.Identity;
            var transposed = matrix.Transpose();
            
            Console.WriteLine("\n转置矩阵:");
            Console.WriteLine(transposed);

            // 变换多个点
            var testPoints = new List<Vector3>
            {
                new Vector3(1, 0, 0),
                new Vector3(0, 1, 0),
                new Vector3(0, 0, 1)
            };

            Console.WriteLine("\n点变换:");
            foreach (var point in testPoints)
            {
                var transformed = matrix * point;
                Console.WriteLine($"  {point} -> {transformed}");
            }
        }

        /// <summary>
        /// 运行所有示例
        /// </summary>
        public static void RunAllExamples()
        {
            BasicMatrix4x4Example();
            SimilarityTransformExample();
            AdvancedMatrix4x4Example();
        }
    }
}
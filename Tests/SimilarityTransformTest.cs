using GeometrySimilarityChecker.Models;
using GeometrySimilarityChecker.Utility;

namespace GeometrySimilarityChecker.Tests
{
    public static class SimilarityTransformTest
    {
        public static void Start()
        {
            Console.WriteLine("几何相似性检查器 - Matrix4x4增强版");
            Console.WriteLine("=======================================");

            // 测试1: 相同立方体，不同位置和旋转
            TestSimilarCubes();

            // 测试2: 立方体和长方体
            TestCubeAndCuboid();

            // 测试3: 不同比例的长方体
            TestDifferentCuboids();

            // 测试4: Matrix4x4变换验证
            TestMatrix4x4Transform();

            // 测试5: 性能测试
            TestPerformance();

            Console.WriteLine("\n测试完成!");

            // 只有在交互式环境下才等待按键
            if (Environment.UserInteractive && !Console.IsInputRedirected)
            {
                Console.WriteLine("按任意键退出……");
                Console.ReadKey();
            }
        }

        static void TestSimilarCubes()
        {
            Console.WriteLine("\n测试1: 相同立方体，不同位置和旋转");

            // 生成4x4x4立方体顶点
            var cube1 = BaseTest.GenerateCubeVertices(4);

            // 应用随机变换 (缩放2倍)
            var cube2 = BaseTest.ApplyRandomTransform(cube1, 2.0);

            // 检查相似性
            var result = GeometrySimilarity.ComputeSimilarityTransform(cube1, cube2);
            Console.WriteLine(result.ToSimpleString()); // 使用简化输出避免输出过长

            // 额外测试：简单的缩放和平移（无旋转）
            Console.WriteLine("\n简单缩放测试:");
            var cube3 = cube1.Select(p => p * 3.0 + new Vector3(5, 5, 5)).ToList();
            var result2 = GeometrySimilarity.ComputeSimilarityTransform(cube1, cube3);
            Console.WriteLine(result2.ToSimpleString());
        }

        static void TestCubeAndCuboid()
        {
            Console.WriteLine("\n测试2: 立方体和长方体");

            // 4x4x4立方体
            var cube = BaseTest.GenerateCubeVertices(4);

            // 5x8x6长方体
            var cuboid = BaseTest.GenerateCuboidVertices(5, 8, 6);

            // 检查相似性
            var result = GeometrySimilarity.ComputeSimilarityTransform(cube, cuboid);
            Console.WriteLine(result.ToSimpleString());
        }

        static void TestDifferentCuboids()
        {
            Console.WriteLine("\n测试3: 不同比例的长方体");

            // 2x4x6长方体
            var cuboid1 = BaseTest.GenerateCuboidVertices(2, 4, 6);

            // 4x8x12长方体 (比例相同，2倍缩放)
            var cuboid2 = BaseTest.GenerateCuboidVertices(4, 8, 12);

            // 检查相似性
            var result1 = GeometrySimilarity.ComputeSimilarityTransform(cuboid1, cuboid2);
            Console.WriteLine("相同比例的长方体:");
            Console.WriteLine(result1.ToSimpleString());

            // 2x4x6长方体
            var cuboid3 = BaseTest.GenerateCuboidVertices(2, 4, 6);

            // 3x4x5长方体 (比例不同)
            var cuboid4 = BaseTest.GenerateCuboidVertices(3, 4, 5);

            // 检查相似性
            var result2 = GeometrySimilarity.ComputeSimilarityTransform(cuboid3, cuboid4);
            Console.WriteLine("\n不同比例的长方体:");
            Console.WriteLine(result2.ToSimpleString());
        }

        static void TestMatrix4x4Transform()
        {
            Console.WriteLine("\n测试4: Matrix4x4变换验证");

            // 创建一个简单的立方体
            var originalCube = BaseTest.GenerateCubeVertices(2);
            
            // 应用已知变换：缩放1.5倍，平移(10, 5, -3)
            var scale = 1.5;
            var translation = new Vector3(10, 5, -3);
            var transformedCube = originalCube.Select(p => p * scale + translation).ToList();

            // 计算相似变换
            var result = GeometrySimilarity.ComputeSimilarityTransform(originalCube, transformedCube);

            if (result.IsSimilar)
            {
                Console.WriteLine("变换成功识别！");
                Console.WriteLine($"检测到的缩放: {result.Scale:F4} (期望: {scale:F4})");
                Console.WriteLine($"检测到的平移: {result.Translation} (期望: {translation})");
                
                Console.WriteLine("\n4x4变换矩阵:");
                Console.WriteLine(result.TransformMatrix);

                // 验证变换结果
                Console.WriteLine("\n变换验证:");
                var testPoint = originalCube[0];
                var expectedTransformed = testPoint * scale + translation;
                var actualTransformed = result.TransformMatrix.Transform(testPoint);
                
                Console.WriteLine($"原始点: {testPoint}");
                Console.WriteLine($"期望变换结果: {expectedTransformed}");
                Console.WriteLine($"实际变换结果: {actualTransformed}");
                Console.WriteLine($"误差: {(expectedTransformed - actualTransformed).Length():E4}");

                // 使用TransformPoints方法验证整个点集
                var transformedByMatrix = result.TransformPoints(originalCube);
                double totalError = 0;
                for (int i = 0; i < originalCube.Count; i++)
                {
                    totalError += (transformedByMatrix[i] - transformedCube[i]).Length();
                }
                Console.WriteLine($"整个点集变换平均误差: {totalError / originalCube.Count:E4}");
            }
            else
            {
                Console.WriteLine("变换识别失败！");
            }
        }

        static void TestPerformance()
        {
            Console.WriteLine("\n测试5: 性能测试");

            var sw = System.Diagnostics.Stopwatch.StartNew();
            int testCount = 1000;
            int successCount = 0;

            for (int i = 0; i < testCount; i++)
            {
                var cube1 = BaseTest.GenerateCubeVertices(4);
                var cube2 = BaseTest.ApplyRandomTransform(cube1, 2.0 + i * 0.001);
                var result = GeometrySimilarity.ComputeSimilarityTransform(cube1, cube2);

                if (result.IsSimilar) successCount++;
            }

            sw.Stop();
            Console.WriteLine($"执行{testCount}次相似性检测，成功识别{successCount}次");
            Console.WriteLine($"总耗时: {sw.ElapsedMilliseconds}ms，平均: {sw.ElapsedMilliseconds / (double)testCount:F2}ms/次");
            Console.WriteLine($"成功率: {(double)successCount / testCount * 100:F1}%");
        }
    }
}

using GeometrySimilarityChecker.Tests;
using GeometrySimilarityChecker.Examples;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GeometrySimilarityChecker
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("几何变换检查器");
            Console.WriteLine("=================");
            Console.WriteLine("1. 相似变换测试套件");
            Console.WriteLine("2. Matrix4x4使用示例");
            Console.WriteLine("3. 仿射变换示例");
            Console.WriteLine("4. 相似变换 vs 仿射变换对比");
            Console.WriteLine("5. 运行所有测试");
            Console.Write("请输入选择 (1-5): ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    SimilarityTransformTest.Start();
                    break;
                case "2":
                    Matrix4x4Examples.RunAllExamples();
                    break;
                case "3":
                    AffineTransformExamples.RunAllExamples();
                    break;
                case "4":
                    TransformComparisonTest.RunComparison();
                    break;
                case "5":
                default:
                    Console.WriteLine("=== 相似变换测试 ===");
                    SimilarityTransformTest.Start();
                    Console.WriteLine("\n" + new string('=', 50));
                    Console.WriteLine("=== Matrix4x4示例 ===");
                    Matrix4x4Examples.RunAllExamples();
                    Console.WriteLine("\n" + new string('=', 50));
                    Console.WriteLine("=== 仿射变换示例 ===");
                    AffineTransformExamples.RunAllExamples();
                    Console.WriteLine("\n" + new string('=', 50));
                    Console.WriteLine("=== 变换对比测试 ===");
                    TransformComparisonTest.RunComparison();
                    break;
            }

            Console.WriteLine("\n程序执行完成。");
            
            // 只有在交互式环境下才等待按键
            if (Environment.UserInteractive && !Console.IsInputRedirected)
            {
                Console.WriteLine("按任意键退出...");
                Console.ReadKey();
            }
        }
    }
}
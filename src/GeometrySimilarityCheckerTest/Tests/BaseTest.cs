using GeometrySimilarityChecker.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometrySimilarityChecker.Tests
{
    public static class BaseTest
    {
        // 生成立方体顶点
        public static List<Vector3> GenerateCubeVertices(double size)
        {
            var half = size / 2;
            return new List<Vector3>
            {
                new Vector3(-half, -half, -half),
                new Vector3(-half, -half, half),
                new Vector3(-half, half, -half),
                new Vector3(-half, half, half),
                new Vector3(half, -half, -half),
                new Vector3(half, -half, half),
                new Vector3(half, half, -half),
                new Vector3(half, half, half)
            };
        }

        // 生成长方体顶点
        public static List<Vector3> GenerateCuboidVertices(double x, double y, double z)
        {
            var halfX = x / 2;
            var halfY = y / 2;
            var halfZ = z / 2;
            return new List<Vector3>
            {
                new Vector3(-halfX, -halfY, -halfZ),
                new Vector3(-halfX, -halfY, halfZ),
                new Vector3(-halfX, halfY, -halfZ),
                new Vector3(-halfX, halfY, halfZ),
                new Vector3(halfX, -halfY, -halfZ),
                new Vector3(halfX, -halfY, halfZ),
                new Vector3(halfX, halfY, -halfZ),
                new Vector3(halfX, halfY, halfZ)
            };
        }


        // 应用随机旋转和平移
        public static List<Vector3> ApplyRandomTransform(List<Vector3> points, double scale)
        {
            var random = new Random(42); // 使用固定种子以获得可重现的结果

            // 生成随机旋转角度
            double alpha = random.NextDouble() * Math.PI * 2; // 绕Z轴
            double beta = random.NextDouble() * Math.PI * 2;  // 绕Y轴
            double gamma = random.NextDouble() * Math.PI * 2; // 绕X轴

            // 创建旋转矩阵 (Z-Y-X顺序)
            var cosA = Math.Cos(alpha); var sinA = Math.Sin(alpha);
            var cosB = Math.Cos(beta); var sinB = Math.Sin(beta);
            var cosG = Math.Cos(gamma); var sinG = Math.Sin(gamma);

            var rotation = new Matrix3x3
            {
                M11 = cosA * cosB,
                M12 = cosA * sinB * sinG - sinA * cosG,
                M13 = cosA * sinB * cosG + sinA * sinG,

                M21 = sinA * cosB,
                M22 = sinA * sinB * sinG + cosA * cosG,
                M23 = sinA * sinB * cosG - cosA * sinG,

                M31 = -sinB,
                M32 = cosB * sinG,
                M33 = cosB * cosG
            };

            // 生成随机平移
            var translation = new Vector3(
                (random.NextDouble() - 0.5) * 10,
                (random.NextDouble() - 0.5) * 10,
                (random.NextDouble() - 0.5) * 10);

            // 应用变换
            return points.Select(p => scale * rotation.Multiply(p) + translation).ToList();
        }
    }
}

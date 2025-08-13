using GeometrySimilarityChecker.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometrySimilarityChecker.Utility
{
    public static class Core
    {
        // 计算质心
        public static Vector3 ComputeCentroid(IEnumerable<Vector3> points)
        {
            var centroid = new Vector3();
            int count = 0;

            foreach (var p in points)
            {
                centroid.X += p.X;
                centroid.Y += p.Y;
                centroid.Z += p.Z;
                count++;
            }

            if (count > 0)
            {
                centroid.X /= count;
                centroid.Y /= count;
                centroid.Z /= count;
            }

            return centroid;
        }

        // 中心化点集
        public static List<Vector3> CenterPoints(List<Vector3> points, Vector3 centroid)
        {
            return points.Select(p => p - centroid).ToList();
        }

        // 计算两个点集之间的最佳对应关系（最近邻匹配）
        public static List<int> FindBestMatching(List<Vector3> source, List<Vector3> target)
        {
            var matching = new List<int>();
            var usedIndices = new HashSet<int>();

            for (int i = 0; i < source.Count; i++)
            {
                int bestMatch = -1;
                double bestDistance = double.MaxValue;

                for (int j = 0; j < target.Count; j++)
                {
                    if (usedIndices.Contains(j)) continue;

                    double distance = (source[i] - target[j]).LengthSquared();
                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        bestMatch = j;
                    }
                }

                if (bestMatch != -1)
                {
                    matching.Add(bestMatch);
                    usedIndices.Add(bestMatch);
                }
                else
                {
                    matching.Add(-1); // 没有找到匹配
                }
            }

            return matching;
        }

        // 四元数转旋转矩阵
        public static Matrix3x3 QuaternionToMatrix(double[] q)
        {
            double w = q[0], x = q[1], y = q[2], z = q[3];

            // 归一化四元数
            double norm = Math.Sqrt(w * w + x * x + y * y + z * z);
            if (norm > 1e-10)
            {
                w /= norm; x /= norm; y /= norm; z /= norm;
            }

            return new Matrix3x3
            {
                M11 = 1 - 2 * (y * y + z * z),
                M12 = 2 * (x * y - w * z),
                M13 = 2 * (x * z + w * y),

                M21 = 2 * (x * y + w * z),
                M22 = 1 - 2 * (x * x + z * z),
                M23 = 2 * (y * z - w * x),

                M31 = 2 * (x * z - w * y),
                M32 = 2 * (y * z + w * x),
                M33 = 1 - 2 * (x * x + y * y)
            };
        }

        // 检查点集是否退化（所有点在一条直线上或一个平面上）
        public static bool IsDegenerate(List<Vector3> points)
        {
            if (points.Count < 3) return true;

            // 对于3D相似变换，我们需要至少3个不共线的点
            // 检查是否所有点都共线
            
            // 找到距离第一个点最远的点作为第二个点
            int maxDistIndex = 1;
            double maxDist = (points[1] - points[0]).Length();
            for (int i = 2; i < points.Count; i++)
            {
                double dist = (points[i] - points[0]).Length();
                if (dist > maxDist)
                {
                    maxDist = dist;
                    maxDistIndex = i;
                }
            }

            if (maxDist < 1e-10) return true; // 所有点重合

            // 计算第一条边向量
            var edge1 = (points[maxDistIndex] - points[0]).Normalize();

            // 检查是否所有其他点都在这条直线上
            bool allCollinear = true;
            for (int i = 0; i < points.Count; i++)
            {
                if (i == 0 || i == maxDistIndex) continue;
                
                var toPoint = points[i] - points[0];
                if (toPoint.Length() < 1e-10) continue; // 跳过重合点
                
                var normalized = toPoint.Normalize();
                // 检查是否平行（点积接近±1）
                double dot = Math.Abs(edge1.Dot(normalized));
                if (dot < 0.999) // 不平行，说明不共线
                {
                    allCollinear = false;
                    break;
                }
            }

            return allCollinear;
        }
    }
}

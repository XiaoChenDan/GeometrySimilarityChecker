using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometrySimilarityChecker.Models
{
    // 相似变换结果
    public class SimilarityTransformResult
    {
        public bool IsSimilar { get; set; }
        public double Scale { get; set; }
        public Matrix3x3 Rotation { get; set; }
        public Vector3 Translation { get; set; }
        public double Error { get; set; }
        public double Confidence { get; set; } // 置信度

        /// <summary>
        /// 最终的4x4相似变换矩阵
        /// 变换形式: T = [s*R | t]
        ///              [0   | 1]
        /// 其中s是缩放因子，R是旋转矩阵，t是平移向量
        /// </summary>
        public Matrix4x4 TransformMatrix { get; set; }

        /// <summary>
        /// 构造函数，自动计算4x4变换矩阵
        /// </summary>
        public SimilarityTransformResult()
        {
            TransformMatrix = Matrix4x4.Identity;
        }

        /// <summary>
        /// 更新变换矩阵（当Scale、Rotation、Translation发生变化时调用）
        /// </summary>
        public void UpdateTransformMatrix()
        {
            if (IsSimilar)
            {
                TransformMatrix = new Matrix4x4(Rotation, Scale, Translation);
            }
            else
            {
                TransformMatrix = Matrix4x4.Identity;
            }
        }

        /// <summary>
        /// 应用变换到点
        /// </summary>
        public Vector3 TransformPoint(Vector3 point)
        {
            if (!IsSimilar) return point;
            return TransformMatrix.Transform(point);
        }

        /// <summary>
        /// 应用变换到点集
        /// </summary>
        public List<Vector3> TransformPoints(List<Vector3> points)
        {
            if (!IsSimilar) return points;
            return points.Select(p => TransformMatrix.Transform(p)).ToList();
        }

        public override string ToString()
        {
            if (!IsSimilar)
                return "几何体不相似";

            return $"几何体相似:\n" +
                   $"缩放因子: {Scale:F4}\n" +
                   $"旋转矩阵:\n{Rotation}\n" +
                   $"平移向量: {Translation}\n" +
                   $"4x4变换矩阵:\n{TransformMatrix}\n" +
                   $"误差: {Error:E4}\n" +
                   $"置信度: {Confidence:F4}";
        }

        /// <summary>
        /// 简化输出（不包含4x4矩阵）
        /// </summary>
        public string ToSimpleString()
        {
            if (!IsSimilar)
                return "几何体不相似";

            return $"几何体相似:\n" +
                   $"缩放因子: {Scale:F4}\n" +
                   $"旋转矩阵:\n{Rotation}\n" +
                   $"平移向量: {Translation}\n" +
                   $"误差: {Error:E4}\n" +
                   $"置信度: {Confidence:F4}";
        }
    }
}

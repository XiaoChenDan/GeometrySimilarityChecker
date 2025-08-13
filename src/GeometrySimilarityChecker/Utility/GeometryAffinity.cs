using GeometrySimilarityChecker.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometrySimilarityChecker.Utility
{
    /// <summary>
    /// 仿射变换求解器
    /// 仿射变换是比相似变换更一般的变换，包括：
    /// - 平移（Translation）
    /// - 旋转（Rotation）
    /// - 缩放（Scale）- 可以是非均匀的
    /// - 剪切（Shear）
    /// - 反射（Reflection）
    /// 
    /// 仿射变换保持平行线的平行性，但不保持角度和长度比例
    /// </summary>
    public static class GeometryAffinity
    {
        /// <summary>
        /// 计算从源点集到目标点集的仿射变换
        /// </summary>
        public static AffineTransformResult ComputeAffineTransform(List<Vector3> source, List<Vector3> target)
        {
            return ComputeAffineTransform(new PointCloud(source), new PointCloud(target));
        }

        /// <summary>
        /// 计算从源点云到目标点云的仿射变换
        /// </summary>
        public static AffineTransformResult ComputeAffineTransform(PointCloud source, PointCloud target)
        {
            if (source.Points.Count != target.Points.Count || source.Points.Count < 4)
            {
                return new AffineTransformResult 
                { 
                    IsValid = false, 
                    Error = double.MaxValue,
                    ErrorMessage = "需要至少4个对应点来计算3D仿射变换"
                };
            }

            try
            {
                // 使用最小二乘法求解仿射变换矩阵
                var result = SolveAffineTransformLeastSquares(source.Points, target.Points);
                
                // 验证变换质量
                ValidateTransform(result, source.Points, target.Points);
                
                return result;
            }
            catch (Exception ex)
            {
                return new AffineTransformResult
                {
                    IsValid = false,
                    Error = double.MaxValue,
                    ErrorMessage = $"仿射变换计算失败: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// 使用最小二乘法求解仿射变换矩阵
        /// 对于3D仿射变换，我们需要求解12个参数（3x4矩阵的前3行）
        /// </summary>
        private static AffineTransformResult SolveAffineTransformLeastSquares(List<Vector3> source, List<Vector3> target)
        {
            int n = source.Count;
            
            // 构建超定方程组 A * x = b
            // 对于每个坐标分量（X, Y, Z），我们有一个独立的方程组
            var result = new AffineTransformResult();
            
            // 分别求解X, Y, Z三个方程组
            var matrixRows = new List<double[]>();
            
            // 对于X坐标的方程组
            SolveCoordinateComponent(source, target, 0, matrixRows);
            
            // 对于Y坐标的方程组  
            SolveCoordinateComponent(source, target, 1, matrixRows);
            
            // 对于Z坐标的方程组
            SolveCoordinateComponent(source, target, 2, matrixRows);
            
            // 构建完整的4x4变换矩阵
            result.TransformMatrix = new Matrix4x4(
                matrixRows[0][0], matrixRows[0][1], matrixRows[0][2], matrixRows[0][3],  // X行
                matrixRows[1][0], matrixRows[1][1], matrixRows[1][2], matrixRows[1][3],  // Y行
                matrixRows[2][0], matrixRows[2][1], matrixRows[2][2], matrixRows[2][3],  // Z行
                0, 0, 0, 1  // 齐次坐标行
            );
            
            // 计算误差
            result.Error = ComputeTransformationError(source, target, result.TransformMatrix);
            
            // 分解变换矩阵以获得各个分量
            DecomposeAffineMatrix(result);
            
            // 设置有效性
            result.IsValid = result.Error < GetErrorTolerance(source, target);
            
            return result;
        }

        /// <summary>
        /// 求解单个坐标分量的仿射变换参数
        /// </summary>
        private static void SolveCoordinateComponent(List<Vector3> source, List<Vector3> target, int component, List<double[]> matrixRows)
        {
            int n = source.Count;
            
            // 构建系数矩阵A (n x 4) 和目标向量b (n x 1)
            double[,] A = new double[n, 4];
            double[] b = new double[n];
            
            for (int i = 0; i < n; i++)
            {
                var s = source[i];
                A[i, 0] = s.X;
                A[i, 1] = s.Y;
                A[i, 2] = s.Z;
                A[i, 3] = 1.0;  // 齐次坐标
                
                // 目标值
                switch (component)
                {
                    case 0: b[i] = target[i].X; break;
                    case 1: b[i] = target[i].Y; break;
                    case 2: b[i] = target[i].Z; break;
                }
            }
            
            // 使用正规方程求解: (A^T * A) * x = A^T * b
            double[] solution = SolveNormalEquations(A, b);
            matrixRows.Add(solution);
        }

        /// <summary>
        /// 使用正规方程求解最小二乘问题
        /// </summary>
        private static double[] SolveNormalEquations(double[,] A, double[] b)
        {
            int n = A.GetLength(0);  // 方程数
            int m = A.GetLength(1);  // 未知数个数 (4)
            
            // 计算 A^T * A
            double[,] ATA = new double[m, m];
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    ATA[i, j] = 0;
                    for (int k = 0; k < n; k++)
                    {
                        ATA[i, j] += A[k, i] * A[k, j];
                    }
                }
            }
            
            // 计算 A^T * b
            double[] ATb = new double[m];
            for (int i = 0; i < m; i++)
            {
                ATb[i] = 0;
                for (int k = 0; k < n; k++)
                {
                    ATb[i] += A[k, i] * b[k];
                }
            }
            
            // 求解线性方程组 ATA * x = ATb
            return SolveLinearSystem(ATA, ATb);
        }

        /// <summary>
        /// 使用高斯消元法求解线性方程组
        /// </summary>
        private static double[] SolveLinearSystem(double[,] A, double[] b)
        {
            int n = A.GetLength(0);
            double[,] augmented = new double[n, n + 1];
            
            // 构建增广矩阵
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    augmented[i, j] = A[i, j];
                }
                augmented[i, n] = b[i];
            }
            
            // 高斯消元
            for (int i = 0; i < n; i++)
            {
                // 寻找主元
                int maxRow = i;
                for (int k = i + 1; k < n; k++)
                {
                    if (Math.Abs(augmented[k, i]) > Math.Abs(augmented[maxRow, i]))
                    {
                        maxRow = k;
                    }
                }
                
                // 交换行
                if (maxRow != i)
                {
                    for (int j = 0; j <= n; j++)
                    {
                        (augmented[i, j], augmented[maxRow, j]) = (augmented[maxRow, j], augmented[i, j]);
                    }
                }
                
                // 检查奇异性
                if (Math.Abs(augmented[i, i]) < 1e-12)
                {
                    throw new InvalidOperationException("矩阵奇异，无法求解");
                }
                
                // 消元
                for (int k = i + 1; k < n; k++)
                {
                    double factor = augmented[k, i] / augmented[i, i];
                    for (int j = i; j <= n; j++)
                    {
                        augmented[k, j] -= factor * augmented[i, j];
                    }
                }
            }
            
            // 回代求解
            double[] x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                x[i] = augmented[i, n];
                for (int j = i + 1; j < n; j++)
                {
                    x[i] -= augmented[i, j] * x[j];
                }
                x[i] /= augmented[i, i];
            }
            
            return x;
        }

        /// <summary>
        /// 计算变换误差
        /// </summary>
        private static double ComputeTransformationError(List<Vector3> source, List<Vector3> target, Matrix4x4 transform)
        {
            double totalError = 0;
            int n = source.Count;
            
            for (int i = 0; i < n; i++)
            {
                var transformed = transform.Transform(source[i]);
                var error = (transformed - target[i]).Length();
                totalError += error * error;
            }
            
            return Math.Sqrt(totalError / n);  // RMS误差
        }

        /// <summary>
        /// 分解仿射变换矩阵以获得各个分量
        /// </summary>
        private static void DecomposeAffineMatrix(AffineTransformResult result)
        {
            var matrix = result.TransformMatrix;
            
            // 提取平移部分
            result.Translation = new Vector3(matrix.M14, matrix.M24, matrix.M34);
            
            // 提取3x3线性变换矩阵
            var linear = new Matrix3x3
            {
                M11 = matrix.M11, M12 = matrix.M12, M13 = matrix.M13,
                M21 = matrix.M21, M22 = matrix.M22, M23 = matrix.M23,
                M31 = matrix.M31, M32 = matrix.M32, M33 = matrix.M33
            };
            
            result.LinearTransform = linear;
            
            // 计算行列式（体积缩放因子）
            result.Determinant = linear.Determinant();
            
            // 分解线性变换为缩放、旋转和剪切
            DecomposeLinearTransform(linear, result);
        }

        /// <summary>
        /// 分解线性变换矩阵
        /// 使用极分解：A = R * S，其中R是旋转矩阵，S是对称正定矩阵
        /// </summary>
        private static void DecomposeLinearTransform(Matrix3x3 linear, AffineTransformResult result)
        {
            // 计算 A^T * A
            var ATA = linear.Transpose() * linear;
            
            // 特征值分解获得缩放信息
            // 简化实现：使用对角元素作为缩放的近似
            result.ScaleX = Math.Sqrt(ATA.M11);
            result.ScaleY = Math.Sqrt(ATA.M22);
            result.ScaleZ = Math.Sqrt(ATA.M33);
            
            // 计算剪切因子（非对角元素）
            result.ShearXY = ATA.M12 / (result.ScaleX * result.ScaleY + 1e-10);
            result.ShearXZ = ATA.M13 / (result.ScaleX * result.ScaleZ + 1e-10);
            result.ShearYZ = ATA.M23 / (result.ScaleY * result.ScaleZ + 1e-10);
            
            // 估算旋转矩阵（简化版本）
            if (result.ScaleX > 1e-10 && result.ScaleY > 1e-10 && result.ScaleZ > 1e-10)
            {
                result.Rotation = new Matrix3x3
                {
                    M11 = linear.M11 / result.ScaleX,
                    M12 = linear.M12 / result.ScaleY,
                    M13 = linear.M13 / result.ScaleZ,
                    M21 = linear.M21 / result.ScaleX,
                    M22 = linear.M22 / result.ScaleY,
                    M23 = linear.M23 / result.ScaleZ,
                    M31 = linear.M31 / result.ScaleX,
                    M32 = linear.M32 / result.ScaleY,
                    M33 = linear.M33 / result.ScaleZ
                };
            }
            else
            {
                result.Rotation = Matrix3x3.Identity;
            }
        }

        /// <summary>
        /// 验证变换质量
        /// </summary>
        private static void ValidateTransform(AffineTransformResult result, List<Vector3> source, List<Vector3> target)
        {
            if (!result.IsValid) return;
            
            // 检查行列式（不应该为0）
            if (Math.Abs(result.Determinant) < 1e-12)
            {
                result.IsValid = false;
                result.ErrorMessage = "变换矩阵退化（行列式接近0）";
                return;
            }
            
            // 检查数值稳定性
            var matrix = result.TransformMatrix;
            bool hasNaN = double.IsNaN(matrix.M11) || double.IsNaN(matrix.M12) || double.IsNaN(matrix.M13) ||
                         double.IsNaN(matrix.M21) || double.IsNaN(matrix.M22) || double.IsNaN(matrix.M23) ||
                         double.IsNaN(matrix.M31) || double.IsNaN(matrix.M32) || double.IsNaN(matrix.M33);
            
            if (hasNaN)
            {
                result.IsValid = false;
                result.ErrorMessage = "变换矩阵包含无效值";
                return;
            }
            
            // 计算置信度（基于误差和条件数）
            result.Confidence = ComputeConfidence(result, source, target);
        }

        /// <summary>
        /// 计算变换置信度
        /// </summary>
        private static double ComputeConfidence(AffineTransformResult result, List<Vector3> source, List<Vector3> target)
        {
            // 基于误差的置信度
            double maxExpectedError = GetErrorTolerance(source, target);
            double errorRatio = Math.Min(1.0, result.Error / maxExpectedError);
            double errorConfidence = Math.Exp(-errorRatio * 5); // 指数衰减
            
            // 基于条件数的置信度（简化版本）
            double conditionConfidence = 1.0 / (1.0 + Math.Abs(Math.Log10(Math.Abs(result.Determinant))));
            
            // 综合置信度
            return Math.Min(errorConfidence, conditionConfidence);
        }

        /// <summary>
        /// 获取误差容忍度
        /// </summary>
        private static double GetErrorTolerance(List<Vector3> source, List<Vector3> target)
        {
            // 基于点集尺度的自适应容忍度
            double sourceScale = ComputePointSetScale(source);
            double targetScale = ComputePointSetScale(target);
            double avgScale = (sourceScale + targetScale) * 0.5;
            
            return Math.Max(avgScale * 0.01, 1e-6); // 1%相对误差或绝对误差1e-6
        }

        /// <summary>
        /// 计算点集的特征尺度
        /// </summary>
        private static double ComputePointSetScale(List<Vector3> points)
        {
            if (points.Count < 2) return 1.0;
            
            // 计算质心
            var centroid = new Vector3();
            foreach (var p in points)
            {
                centroid += p;
            }
            centroid *= (1.0 / points.Count);
            
            // 计算RMS距离
            double sumSquaredDistances = 0;
            foreach (var p in points)
            {
                sumSquaredDistances += (p - centroid).LengthSquared();
            }
            
            return Math.Sqrt(sumSquaredDistances / points.Count);
        }

        /// <summary>
        /// 应用仿射变换到点集
        /// </summary>
        public static List<Vector3> TransformPoints(List<Vector3> points, Matrix4x4 transform)
        {
            return points.Select(p => transform.Transform(p)).ToList();
        }

        /// <summary>
        /// 检查两个点集是否可以通过仿射变换相互转换
        /// </summary>
        public static bool CanTransformAffine(List<Vector3> source, List<Vector3> target, double tolerance = -1)
        {
            var result = ComputeAffineTransform(source, target);
            
            if (tolerance < 0)
                tolerance = GetErrorTolerance(source, target);
                
            return result.IsValid && result.Error < tolerance;
        }
    }
}

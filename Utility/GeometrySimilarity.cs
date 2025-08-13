using GeometrySimilarityChecker.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometrySimilarityChecker.Utility
{
    public static class GeometrySimilarity
    {
        // 使用Kabsch算法计算最优旋转矩阵
        public static Matrix3x3 ComputeOptimalRotation(List<Vector3> source, List<Vector3> target)
        {
            if (source.Count != target.Count || source.Count < 3)
                return Matrix3x3.Identity;

            // 为了正确计算旋转，需要先标准化点集的尺度
            double sourceRMS = Math.Sqrt(source.Sum(p => p.LengthSquared()) / source.Count);
            double targetRMS = Math.Sqrt(target.Sum(p => p.LengthSquared()) / target.Count);
            
            if (sourceRMS < 1e-10 || targetRMS < 1e-10)
                return Matrix3x3.Identity;

            // 标准化到单位尺度
            var normalizedSource = source.Select(p => p * (1.0 / sourceRMS)).ToList();
            var normalizedTarget = target.Select(p => p * (1.0 / targetRMS)).ToList();

            // 构建协方差矩阵 H = Σ(source_i × target_i^T)
            var H = new Matrix3x3();
            for (int i = 0; i < normalizedSource.Count; i++)
            {
                var s = normalizedSource[i];
                var t = normalizedTarget[i];

                H.M11 += s.X * t.X; H.M12 += s.X * t.Y; H.M13 += s.X * t.Z;
                H.M21 += s.Y * t.X; H.M22 += s.Y * t.Y; H.M23 += s.Y * t.Z;
                H.M31 += s.Z * t.X; H.M32 += s.Z * t.Y; H.M33 += s.Z * t.Z;
            }

            // 使用专门的3x3 SVD实现
            return ComputeRotationFromSVD(H);
        }

        // 专门用于3x3矩阵的SVD实现来计算旋转矩阵
        private static Matrix3x3 ComputeRotationFromSVD(Matrix3x3 H)
        {
            // 使用更直接的方法：对于2D旋转，我们可以从协方差矩阵直接提取角度
            if (Math.Abs(H.M33) < 1e-10 && Math.Abs(H.M13) < 1e-10 && Math.Abs(H.M23) < 1e-10) 
            {
                // 这是一个纯2D旋转（围绕z轴）
                double angle = Math.Atan2(H.M12 - H.M21, H.M11 + H.M22);
                
                double cosA = Math.Cos(angle);
                double sinA = Math.Sin(angle);
                
                return new Matrix3x3
                {
                    M11 = cosA, M12 = -sinA, M13 = 0,
                    M21 = sinA, M22 = cosA, M23 = 0,
                    M31 = 0, M32 = 0, M33 = 1
                };
            }
            
            // 对于一般3D情况，使用改进的SVD方法
            // 使用Horn's四元数方法的简化版本
            var N = new double[4, 4];

            // 填充N矩阵（用于四元数特征值问题）
            N[0, 0] = H.M11 + H.M22 + H.M33;
            N[0, 1] = H.M23 - H.M32;
            N[0, 2] = H.M31 - H.M13;
            N[0, 3] = H.M12 - H.M21;

            N[1, 0] = H.M23 - H.M32;
            N[1, 1] = H.M11 - H.M22 - H.M33;
            N[1, 2] = H.M12 + H.M21;
            N[1, 3] = H.M31 + H.M13;

            N[2, 0] = H.M31 - H.M13;
            N[2, 1] = H.M12 + H.M21;
            N[2, 2] = -H.M11 + H.M22 - H.M33;
            N[2, 3] = H.M23 + H.M32;

            N[3, 0] = H.M12 - H.M21;
            N[3, 1] = H.M31 + H.M13;
            N[3, 2] = H.M23 + H.M32;
            N[3, 3] = -H.M11 - H.M22 + H.M33;

            // 使用幂迭代法求最大特征值对应的特征向量（四元数）
            var q = ComputeDominantEigenvector4x4(N);

            // 检查四元数的有效性
            double qNorm = Math.Sqrt(q.Sum(x => x * x));
            if (qNorm < 1e-10)
            {
                // 退化情况，使用正交化方法
                return ComputeRotationByOrthogonalization(H);
            }

            // 将四元数转换为旋转矩阵
            var result = Core.QuaternionToMatrix(q);
            
            // 验证旋转矩阵的有效性
            double det = result.Determinant();
            if (Math.Abs(det - 1.0) > 0.1) // 行列式应该接近1
            {
                // 如果四元数方法失败，使用正交化方法作为后备
                return ComputeRotationByOrthogonalization(H);
            }
            
            return result;
        }
        
        // 使用Gram-Schmidt正交化计算旋转矩阵的后备方法
        private static Matrix3x3 ComputeRotationByOrthogonalization(Matrix3x3 H)
        {
            // 使用改进的正交化方法
            var c1 = new Vector3(H.M11, H.M21, H.M31);
            var c2 = new Vector3(H.M12, H.M22, H.M32);
            var c3 = new Vector3(H.M13, H.M23, H.M33);
            
            // 正交化第一列
            if (c1.Length() > 1e-10) 
                c1 = c1.Normalize();
            else 
                c1 = new Vector3(1, 0, 0);
            
            // 正交化第二列
            if (c2.Length() > 1e-10)
            {
                c2 = c2 - c1 * c2.Dot(c1);
                if (c2.Length() > 1e-10) 
                    c2 = c2.Normalize();
                else 
                    c2 = new Vector3(0, 1, 0);
            }
            else 
                c2 = new Vector3(0, 1, 0);
            
            // 第三列通过叉积生成，确保右手坐标系
            c3 = c1.Cross(c2).Normalize();
            
            // 确保第二列与第一、第三列正交
            c2 = c3.Cross(c1).Normalize();
            
            return new Matrix3x3
            {
                M11 = c1.X, M12 = c2.X, M13 = c3.X,
                M21 = c1.Y, M22 = c2.Y, M23 = c3.Y,
                M31 = c1.Z, M32 = c2.Z, M33 = c3.Z
            };
        }
        
        // 计算4x4矩阵的主特征向量
        private static double[] ComputeDominantEigenvector4x4(double[,] matrix)
        {
            var v = new double[] { 1.0, 0.0, 0.0, 0.0 }; // 初始向量

            for (int iter = 0; iter < 50; iter++)
            {
                var newV = new double[4];

                // 矩阵向量乘法
                for (int i = 0; i < 4; i++)
                {
                    newV[i] = 0;
                    for (int j = 0; j < 4; j++)
                    {
                        newV[i] += matrix[i, j] * v[j];
                    }
                }

                // 归一化
                double norm = Math.Sqrt(newV.Sum(x => x * x));
                if (norm > 1e-10)
                {
                    for (int i = 0; i < 4; i++)
                        newV[i] /= norm;
                }

                // 检查收敛
                double diff = 0;
                for (int i = 0; i < 4; i++)
                    diff += (newV[i] - v[i]) * (newV[i] - v[i]);

                v = newV;

                if (Math.Sqrt(diff) < 1e-10) break;
            }

            return v;
        }

        // 计算置信度（基于误差分布的一致性）
        private static double CalculateConfidence(List<Vector3> source, List<Vector3> target, double scale, Matrix3x3 rotation, Vector3 translation)
        {
            var errors = new List<double>();

            for (int i = 0; i < source.Count; i++)
            {
                var transformed = rotation.Multiply(scale * source[i]) + translation;
                var error = (transformed - target[i]).Length();
                errors.Add(error);
            }

            // 基于误差的标准差计算置信度
            double meanError = errors.Average();
            double stdError = Math.Sqrt(errors.Sum(e => (e - meanError) * (e - meanError)) / errors.Count);

            // 置信度与误差的一致性成反比，取值范围[0,1]
            double normalizedStd = stdError / (meanError + 1e-10);
            double confidence = Math.Exp(-normalizedStd);
            return Math.Min(1.0, Math.Max(0.0, confidence));
        }

        // 改进的相似变换计算
        public static SimilarityTransformResult ComputeSimilarityTransform(List<Vector3> source, List<Vector3> target)
        {
            return ComputeSimilarityTransform(new PointCloud(source), new PointCloud(target));
        }

        public static SimilarityTransformResult ComputeSimilarityTransform(PointCloud source, PointCloud target)
        {
            if (source.Points.Count != target.Points.Count || source.Points.Count < 3)
                return new SimilarityTransformResult { IsSimilar = false };

            // 计算质心并中心化
            var sourceCentroid = source.Centroid;
            var targetCentroid = target.Centroid;

            var centeredSource = source.CenteredPoints;
            var centeredTarget = target.CenteredPoints;

            // 检查是否退化（所有点都在一条直线上或一个平面上）
            if (Core.IsDegenerate(centeredSource) || Core.IsDegenerate(centeredTarget))
            {
                return new SimilarityTransformResult { IsSimilar = false };
            }

            // 计算改进的缩放因子（使用RMS）
            double sourceRMS = Math.Sqrt(centeredSource.Sum(p => p.LengthSquared()) / centeredSource.Count);
            double targetRMS = Math.Sqrt(centeredTarget.Sum(p => p.LengthSquared()) / centeredTarget.Count);

            if (sourceRMS < 1e-10 || targetRMS < 1e-10)
                return new SimilarityTransformResult { IsSimilar = false };

            double scale = targetRMS / sourceRMS;

            // 直接用中心化的点计算旋转
            var rotation = ComputeOptimalRotation(centeredSource, centeredTarget);

            // 计算平移向量: t = target_centroid - R * scale * source_centroid
            var translation = targetCentroid - rotation.Multiply(scale * sourceCentroid);

            // 计算误差和置信度
            double error = 0;
            double maxError = 0;
            for (int i = 0; i < source.Points.Count; i++)
            {
                var transformed = rotation.Multiply(scale * source.Points[i]) + translation;
                var diff = transformed - target.Points[i];
                var pointError = diff.Length();
                error += pointError * pointError;
                maxError = Math.Max(maxError, pointError);
            }

            error = Math.Sqrt(error / source.Points.Count);

            // 计算置信度（基于误差分布的一致性）
            double confidence = CalculateConfidence(source.Points, target.Points, scale, rotation, translation);

            // 动态调整相似性判断标准
            double tolerance = Math.Max(targetRMS * 0.05, 1e-4); // 相对于目标尺寸的5%或绝对误差1e-4
            bool isSimilar = error < tolerance && confidence > 0.7;

            var result = new SimilarityTransformResult
            {
                IsSimilar = isSimilar,
                Scale = scale,
                Rotation = rotation,
                Translation = translation,
                Error = error,
                Confidence = confidence
            };

            // 更新4x4变换矩阵
            result.UpdateTransformMatrix();

            return result;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometrySimilarityChecker.Models
{
    /// <summary>
    /// 仿射变换结果
    /// 仿射变换是比相似变换更一般的变换，可以包含：
    /// - 平移（Translation）
    /// - 旋转（Rotation）
    /// - 非均匀缩放（Non-uniform scaling）
    /// - 剪切（Shear）
    /// - 反射（Reflection）
    /// </summary>
    public class AffineTransformResult
    {
        /// <summary>
        /// 变换是否有效
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// 完整的4x4仿射变换矩阵
        /// </summary>
        public Matrix4x4 TransformMatrix { get; set; }

        /// <summary>
        /// 3x3线性变换矩阵（不包含平移）
        /// </summary>
        public Matrix3x3 LinearTransform { get; set; }

        /// <summary>
        /// 平移向量
        /// </summary>
        public Vector3 Translation { get; set; }

        /// <summary>
        /// 旋转矩阵（从极分解中提取）
        /// </summary>
        public Matrix3x3 Rotation { get; set; }

        /// <summary>
        /// X轴缩放因子
        /// </summary>
        public double ScaleX { get; set; }

        /// <summary>
        /// Y轴缩放因子
        /// </summary>
        public double ScaleY { get; set; }

        /// <summary>
        /// Z轴缩放因子
        /// </summary>
        public double ScaleZ { get; set; }

        /// <summary>
        /// XY平面剪切因子
        /// </summary>
        public double ShearXY { get; set; }

        /// <summary>
        /// XZ平面剪切因子
        /// </summary>
        public double ShearXZ { get; set; }

        /// <summary>
        /// YZ平面剪切因子
        /// </summary>
        public double ShearYZ { get; set; }

        /// <summary>
        /// 变换矩阵的行列式（体积缩放因子）
        /// </summary>
        public double Determinant { get; set; }

        /// <summary>
        /// 变换误差（RMS）
        /// </summary>
        public double Error { get; set; }

        /// <summary>
        /// 变换置信度 [0, 1]
        /// </summary>
        public double Confidence { get; set; }

        /// <summary>
        /// 错误信息（如果变换无效）
        /// </summary>
        public string ErrorMessage { get; set; } = "";

        /// <summary>
        /// 构造函数
        /// </summary>
        public AffineTransformResult()
        {
            TransformMatrix = Matrix4x4.Identity;
            LinearTransform = Matrix3x3.Identity;
            Rotation = Matrix3x3.Identity;
            Translation = new Vector3(0, 0, 0);
            ScaleX = ScaleY = ScaleZ = 1.0;
            ShearXY = ShearXZ = ShearYZ = 0.0;
            Determinant = 1.0;
            Error = 0.0;
            Confidence = 1.0;
            IsValid = true;
        }

        /// <summary>
        /// 应用变换到单个点
        /// </summary>
        public Vector3 TransformPoint(Vector3 point)
        {
            if (!IsValid) return point;
            return TransformMatrix.Transform(point);
        }

        /// <summary>
        /// 应用变换到点集
        /// </summary>
        public List<Vector3> TransformPoints(List<Vector3> points)
        {
            if (!IsValid) return points;
            return points.Select(p => TransformMatrix.Transform(p)).ToList();
        }

        /// <summary>
        /// 检查是否为纯平移变换
        /// </summary>
        public bool IsPureTranslation()
        {
            const double tolerance = 1e-10;
            return Math.Abs(ScaleX - 1.0) < tolerance &&
                   Math.Abs(ScaleY - 1.0) < tolerance &&
                   Math.Abs(ScaleZ - 1.0) < tolerance &&
                   Math.Abs(ShearXY) < tolerance &&
                   Math.Abs(ShearXZ) < tolerance &&
                   Math.Abs(ShearYZ) < tolerance &&
                   IsRotationIdentity();
        }

        /// <summary>
        /// 检查是否为均匀缩放变换
        /// </summary>
        public bool IsUniformScale()
        {
            const double tolerance = 1e-10;
            return Math.Abs(ScaleX - ScaleY) < tolerance &&
                   Math.Abs(ScaleY - ScaleZ) < tolerance &&
                   Math.Abs(ShearXY) < tolerance &&
                   Math.Abs(ShearXZ) < tolerance &&
                   Math.Abs(ShearYZ) < tolerance;
        }

        /// <summary>
        /// 检查是否包含剪切变换
        /// </summary>
        public bool HasShear()
        {
            const double tolerance = 1e-10;
            return Math.Abs(ShearXY) > tolerance ||
                   Math.Abs(ShearXZ) > tolerance ||
                   Math.Abs(ShearYZ) > tolerance;
        }

        /// <summary>
        /// 检查是否包含反射
        /// </summary>
        public bool HasReflection()
        {
            return Determinant < 0;
        }

        /// <summary>
        /// 检查旋转矩阵是否为单位矩阵
        /// </summary>
        private bool IsRotationIdentity()
        {
            const double tolerance = 1e-10;
            var identity = Matrix3x3.Identity;
            return Math.Abs(Rotation.M11 - identity.M11) < tolerance &&
                   Math.Abs(Rotation.M12 - identity.M12) < tolerance &&
                   Math.Abs(Rotation.M13 - identity.M13) < tolerance &&
                   Math.Abs(Rotation.M21 - identity.M21) < tolerance &&
                   Math.Abs(Rotation.M22 - identity.M22) < tolerance &&
                   Math.Abs(Rotation.M23 - identity.M23) < tolerance &&
                   Math.Abs(Rotation.M31 - identity.M31) < tolerance &&
                   Math.Abs(Rotation.M32 - identity.M32) < tolerance &&
                   Math.Abs(Rotation.M33 - identity.M33) < tolerance;
        }

        /// <summary>
        /// 获取变换类型描述
        /// </summary>
        public string GetTransformType()
        {
            if (!IsValid) return "无效变换";

            var types = new List<string>();

            if (IsPureTranslation())
            {
                return "纯平移变换";
            }

            if (!IsRotationIdentity())
            {
                types.Add("旋转");
            }

            if (IsUniformScale())
            {
                if (Math.Abs(ScaleX - 1.0) > 1e-10)
                {
                    types.Add("均匀缩放");
                }
            }
            else
            {
                if (Math.Abs(ScaleX - 1.0) > 1e-10 ||
                    Math.Abs(ScaleY - 1.0) > 1e-10 ||
                    Math.Abs(ScaleZ - 1.0) > 1e-10)
                {
                    types.Add("非均匀缩放");
                }
            }

            if (HasShear())
            {
                types.Add("剪切");
            }

            if (HasReflection())
            {
                types.Add("反射");
            }

            if (Translation.Length() > 1e-10)
            {
                types.Add("平移");
            }

            if (types.Count == 0)
            {
                return "恒等变换";
            }

            return string.Join(" + ", types) + "变换";
        }

        /// <summary>
        /// 详细的字符串表示
        /// </summary>
        public override string ToString()
        {
            if (!IsValid)
            {
                return $"仿射变换无效: {ErrorMessage}";
            }

            var sb = new StringBuilder();
            sb.AppendLine($"仿射变换结果:");
            sb.AppendLine($"变换类型: {GetTransformType()}");
            sb.AppendLine($"误差: {Error:E4}");
            sb.AppendLine($"置信度: {Confidence:F4}");
            sb.AppendLine($"行列式: {Determinant:F6}");
            
            sb.AppendLine($"缩放因子: X={ScaleX:F4}, Y={ScaleY:F4}, Z={ScaleZ:F4}");
            
            if (HasShear())
            {
                sb.AppendLine($"剪切因子: XY={ShearXY:F4}, XZ={ShearXZ:F4}, YZ={ShearYZ:F4}");
            }
            
            sb.AppendLine($"平移向量: {Translation}");
            
            sb.AppendLine("4x4变换矩阵:");
            sb.AppendLine(TransformMatrix.ToString());

            return sb.ToString();
        }

        /// <summary>
        /// 简化的字符串表示
        /// </summary>
        public string ToSimpleString()
        {
            if (!IsValid)
            {
                return $"仿射变换无效: {ErrorMessage}";
            }

            return $"仿射变换: {GetTransformType()}\n" +
                   $"误差: {Error:E4}, 置信度: {Confidence:F4}\n" +
                   $"缩放: ({ScaleX:F2}, {ScaleY:F2}, {ScaleZ:F2}), 平移: {Translation}";
        }
    }
}
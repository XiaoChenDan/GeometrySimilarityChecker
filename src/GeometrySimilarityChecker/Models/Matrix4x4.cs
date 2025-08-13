using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometrySimilarityChecker.Models
{
    /// <summary>
    /// 4x4齐次变换矩阵结构
    /// </summary>
    public struct Matrix4x4
    {
        // 矩阵元素 (行优先存储)
        public double M11, M12, M13, M14;
        public double M21, M22, M23, M24;
        public double M31, M32, M33, M34;
        public double M41, M42, M43, M44;

        /// <summary>
        /// 构造函数
        /// </summary>
        public Matrix4x4(
            double m11, double m12, double m13, double m14,
            double m21, double m22, double m23, double m24,
            double m31, double m32, double m33, double m34,
            double m41, double m42, double m43, double m44)
        {
            M11 = m11; M12 = m12; M13 = m13; M14 = m14;
            M21 = m21; M22 = m22; M23 = m23; M24 = m24;
            M31 = m31; M32 = m32; M33 = m33; M34 = m34;
            M41 = m41; M42 = m42; M43 = m43; M44 = m44;
        }

        /// <summary>
        /// 从3x3旋转矩阵、缩放和平移向量构造4x4变换矩阵
        /// </summary>
        public Matrix4x4(Matrix3x3 rotation, double scale, Vector3 translation)
        {
            // 应用缩放到旋转矩阵
            M11 = rotation.M11 * scale; M12 = rotation.M12 * scale; M13 = rotation.M13 * scale; M14 = translation.X;
            M21 = rotation.M21 * scale; M22 = rotation.M22 * scale; M23 = rotation.M23 * scale; M24 = translation.Y;
            M31 = rotation.M31 * scale; M32 = rotation.M32 * scale; M33 = rotation.M33 * scale; M34 = translation.Z;
            M41 = 0; M42 = 0; M43 = 0; M44 = 1;
        }

        /// <summary>
        /// 单位矩阵
        /// </summary>
        public static Matrix4x4 Identity => new Matrix4x4(
            1, 0, 0, 0,
            0, 1, 0, 0,
            0, 0, 1, 0,
            0, 0, 0, 1);

        /// <summary>
        /// 矩阵乘法
        /// </summary>
        public static Matrix4x4 operator *(Matrix4x4 a, Matrix4x4 b)
        {
            return new Matrix4x4(
                a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31 + a.M14 * b.M41,
                a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32 + a.M14 * b.M42,
                a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33 + a.M14 * b.M43,
                a.M11 * b.M14 + a.M12 * b.M24 + a.M13 * b.M34 + a.M14 * b.M44,

                a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31 + a.M24 * b.M41,
                a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32 + a.M24 * b.M42,
                a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33 + a.M24 * b.M43,
                a.M21 * b.M14 + a.M22 * b.M24 + a.M23 * b.M34 + a.M24 * b.M44,

                a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31 + a.M34 * b.M41,
                a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32 + a.M34 * b.M42,
                a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33 + a.M34 * b.M43,
                a.M31 * b.M14 + a.M32 * b.M24 + a.M33 * b.M34 + a.M34 * b.M44,

                a.M41 * b.M11 + a.M42 * b.M21 + a.M43 * b.M31 + a.M44 * b.M41,
                a.M41 * b.M12 + a.M42 * b.M22 + a.M43 * b.M32 + a.M44 * b.M42,
                a.M41 * b.M13 + a.M42 * b.M23 + a.M43 * b.M33 + a.M44 * b.M43,
                a.M41 * b.M14 + a.M42 * b.M24 + a.M43 * b.M34 + a.M44 * b.M44
            );
        }

        /// <summary>
        /// 变换3D向量（齐次坐标，假设w=1）
        /// </summary>
        public Vector3 Transform(Vector3 vector)
        {
            return new Vector3(
                M11 * vector.X + M12 * vector.Y + M13 * vector.Z + M14,
                M21 * vector.X + M22 * vector.Y + M23 * vector.Z + M24,
                M31 * vector.X + M32 * vector.Y + M33 * vector.Z + M34
            );
        }

        /// <summary>
        /// 变换3D向量（齐次坐标，假设w=1）- 操作符重载
        /// </summary>
        public static Vector3 operator *(Matrix4x4 matrix, Vector3 vector)
        {
            return matrix.Transform(vector);
        }

        /// <summary>
        /// 计算矩阵行列式
        /// </summary>
        public double Determinant()
        {
            return M11 * (M22 * (M33 * M44 - M34 * M43) - M23 * (M32 * M44 - M34 * M42) + M24 * (M32 * M43 - M33 * M42))
                 - M12 * (M21 * (M33 * M44 - M34 * M43) - M23 * (M31 * M44 - M34 * M41) + M24 * (M31 * M43 - M33 * M41))
                 + M13 * (M21 * (M32 * M44 - M34 * M42) - M22 * (M31 * M44 - M34 * M41) + M24 * (M31 * M42 - M32 * M41))
                 - M14 * (M21 * (M32 * M43 - M33 * M42) - M22 * (M31 * M43 - M33 * M41) + M23 * (M31 * M42 - M32 * M41));
        }

        /// <summary>
        /// 获取上左3x3旋转/缩放矩阵部分
        /// </summary>
        public Matrix3x3 GetRotationMatrix()
        {
            return new Matrix3x3
            {
                M11 = M11, M12 = M12, M13 = M13,
                M21 = M21, M22 = M22, M23 = M23,
                M31 = M31, M32 = M32, M33 = M33
            };
        }

        /// <summary>
        /// 获取平移向量部分
        /// </summary>
        public Vector3 GetTranslation()
        {
            return new Vector3(M14, M24, M34);
        }

        /// <summary>
        /// 创建平移矩阵
        /// </summary>
        public static Matrix4x4 CreateTranslation(Vector3 translation)
        {
            return new Matrix4x4(
                1, 0, 0, translation.X,
                0, 1, 0, translation.Y,
                0, 0, 1, translation.Z,
                0, 0, 0, 1);
        }

        /// <summary>
        /// 创建均匀缩放矩阵
        /// </summary>
        public static Matrix4x4 CreateScale(double scale)
        {
            return new Matrix4x4(
                scale, 0, 0, 0,
                0, scale, 0, 0,
                0, 0, scale, 0,
                0, 0, 0, 1);
        }

        /// <summary>
        /// 创建非均匀缩放矩阵
        /// </summary>
        public static Matrix4x4 CreateScale(double scaleX, double scaleY, double scaleZ)
        {
            return new Matrix4x4(
                scaleX, 0, 0, 0,
                0, scaleY, 0, 0,
                0, 0, scaleZ, 0,
                0, 0, 0, 1);
        }

        /// <summary>
        /// 从3x3矩阵创建4x4矩阵
        /// </summary>
        public static Matrix4x4 CreateFrom3x3(Matrix3x3 matrix)
        {
            return new Matrix4x4(
                matrix.M11, matrix.M12, matrix.M13, 0,
                matrix.M21, matrix.M22, matrix.M23, 0,
                matrix.M31, matrix.M32, matrix.M33, 0,
                0, 0, 0, 1);
        }

        /// <summary>
        /// 矩阵转置
        /// </summary>
        public Matrix4x4 Transpose()
        {
            return new Matrix4x4(
                M11, M21, M31, M41,
                M12, M22, M32, M42,
                M13, M23, M33, M43,
                M14, M24, M34, M44);
        }

        /// <summary>
        /// 格式化输出
        /// </summary>
        public override string ToString()
        {
            return $"[{M11:F4}, {M12:F4}, {M13:F4}, {M14:F4}]\n" +
                   $"[{M21:F4}, {M22:F4}, {M23:F4}, {M24:F4}]\n" +
                   $"[{M31:F4}, {M32:F4}, {M33:F4}, {M34:F4}]\n" +
                   $"[{M41:F4}, {M42:F4}, {M43:F4}, {M44:F4}]";
        }

        /// <summary>
        /// 检查两个矩阵是否近似相等
        /// </summary>
        public bool Equals(Matrix4x4 other, double tolerance = 1e-6)
        {
            return Math.Abs(M11 - other.M11) < tolerance && Math.Abs(M12 - other.M12) < tolerance &&
                   Math.Abs(M13 - other.M13) < tolerance && Math.Abs(M14 - other.M14) < tolerance &&
                   Math.Abs(M21 - other.M21) < tolerance && Math.Abs(M22 - other.M22) < tolerance &&
                   Math.Abs(M23 - other.M23) < tolerance && Math.Abs(M24 - other.M24) < tolerance &&
                   Math.Abs(M31 - other.M31) < tolerance && Math.Abs(M32 - other.M32) < tolerance &&
                   Math.Abs(M33 - other.M33) < tolerance && Math.Abs(M34 - other.M34) < tolerance &&
                   Math.Abs(M41 - other.M41) < tolerance && Math.Abs(M42 - other.M42) < tolerance &&
                   Math.Abs(M43 - other.M43) < tolerance && Math.Abs(M44 - other.M44) < tolerance;
        }
    }
}
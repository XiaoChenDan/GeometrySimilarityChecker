using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometrySimilarityChecker.Models
{
    // 3x3矩阵结构
    public struct Matrix3x3
    {
        public double M11, M12, M13;
        public double M21, M22, M23;
        public double M31, M32, M33;

        public Vector3 Multiply(Vector3 v)
        {
            return new Vector3(
                M11 * v.X + M12 * v.Y + M13 * v.Z,
                M21 * v.X + M22 * v.Y + M23 * v.Z,
                M31 * v.X + M32 * v.Y + M33 * v.Z);
        }

        // 矩阵行列式
        public double Determinant()
        {
            return M11 * (M22 * M33 - M23 * M32) -
                   M12 * (M21 * M33 - M23 * M31) +
                   M13 * (M21 * M32 - M22 * M31);
        }

        // 矩阵转置
        public Matrix3x3 Transpose()
        {
            return new Matrix3x3
            {
                M11 = M11,
                M12 = M21,
                M13 = M31,
                M21 = M12,
                M22 = M22,
                M23 = M32,
                M31 = M13,
                M32 = M23,
                M33 = M33
            };
        }

        // 矩阵乘法
        public static Matrix3x3 operator *(Matrix3x3 a, Matrix3x3 b)
        {
            return new Matrix3x3
            {
                M11 = a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31,
                M12 = a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32,
                M13 = a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33,

                M21 = a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31,
                M22 = a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32,
                M23 = a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33,

                M31 = a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31,
                M32 = a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32,
                M33 = a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33
            };
        }

        public static Matrix3x3 Identity => new Matrix3x3
        {
            M11 = 1,
            M22 = 1,
            M33 = 1
        };

        public override string ToString() =>
            $"[{M11:F2}, {M12:F2}, {M13:F2}]\n" +
            $"[{M21:F2}, {M22:F2}, {M23:F2}]\n" +
            $"[{M31:F2}, {M32:F2}, {M33:F2}]";
    }
}

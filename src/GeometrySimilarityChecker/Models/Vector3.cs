using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometrySimilarityChecker.Models
{
    // 三维向量结构
    public struct Vector3
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public Vector3(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public static Vector3 operator -(Vector3 a, Vector3 b) => new Vector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static Vector3 operator +(Vector3 a, Vector3 b) => new Vector3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static Vector3 operator *(double s, Vector3 v) => new Vector3(s * v.X, s * v.Y, s * v.Z);
        public static Vector3 operator *(Vector3 v, double s) => s * v;

        public double LengthSquared() => X * X + Y * Y + Z * Z;
        public double Length() => Math.Sqrt(LengthSquared());

        // 点积
        public double Dot(Vector3 other) => X * other.X + Y * other.Y + Z * other.Z;

        // 叉积
        public Vector3 Cross(Vector3 other) => new Vector3(
            Y * other.Z - Z * other.Y,
            Z * other.X - X * other.Z,
            X * other.Y - Y * other.X);

        // 单位化
        public Vector3 Normalize()
        {
            var len = Length();
            return len > 1e-10 ? this * (1.0 / len) : new Vector3(0, 0, 0);
        }

        public override string ToString() => $"({X:F2}, {Y:F2}, {Z:F2})";
    }
}

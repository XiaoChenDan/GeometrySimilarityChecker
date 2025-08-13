using GeometrySimilarityChecker.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometrySimilarityChecker.Models
{
    public class PointCloud
    {
        public List<Vector3> Points { get; }
        public Vector3 Centroid { get; }         // 质心
        public List<Vector3> CenteredPoints { get; } // 去质心后的点

        public PointCloud(List<Vector3> points)
        {
            Points = points;

            Centroid = Core.ComputeCentroid(Points);
            CenteredPoints = Core.CenterPoints(Points, Centroid);
        }
    }
}

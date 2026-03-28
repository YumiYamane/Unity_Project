using UnityEngine;

namespace Utils
{
    public static class VectorExtensions
    {
        public static Vector2 XZ(this Vector3 vector) => new Vector2(vector.x, vector.z);
        
        public static Vector3 X0Z(this Vector2 vector) => new Vector3(vector.x, 0, vector.y);

        public static float InverseLerp(this Quaternion value, Quaternion from, Quaternion to)
        {
            var tx = Mathf.InverseLerp(from.x, to.x, value.x);
            var ty = Mathf.InverseLerp(from.y, to.y, value.y);
            var tz = Mathf.InverseLerp(from.z, to.z, value.z);
            var tw = Mathf.InverseLerp(from.w, to.w, value.w);
            return (tx + ty + tz + tw) / 4;
        }
        
        public static Vector2 Rotate(this Vector2 v, float degrees) 
        {
            float sin = Mathf.Sin(degrees * Mathf.Deg2Rad);
            float cos = Mathf.Cos(degrees * Mathf.Deg2Rad);
		
            float tx = v.x;
            float ty = v.y;
            v.x = (cos * tx) - (sin * ty);
            v.y = (sin * tx) + (cos * ty);
            return v;
        }

        public static Pose GetPose(this Transform transform)
        {
            return new Pose(transform.position, transform.rotation);
        }
    }
}
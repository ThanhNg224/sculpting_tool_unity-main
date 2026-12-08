// Minimal .NET-only substitutes for compiling and exercising HandTracking.
// Unity imports the actual production sources from Assets, not these stubs.
namespace UnityEngine
{
    public class MonoBehaviour
    {
        protected static void print(object value) {}
    }

    public class GameObject
    {
        public readonly Transform transform = new Transform();
    }

    public class Transform
    {
        public Vector3 localPosition;
    }

    public struct Vector3
    {
        public readonly float x;
        public readonly float y;
        public readonly float z;

        public Vector3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
    }
}

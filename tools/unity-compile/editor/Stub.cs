namespace UnityEditor.Build { public struct NamedBuildTarget { public static NamedBuildTarget Android; public static implicit operator UnityEditor.BuildTargetGroup(NamedBuildTarget t) => default; } }

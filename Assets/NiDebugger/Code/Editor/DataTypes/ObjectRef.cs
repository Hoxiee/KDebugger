using UnityEditor;
using UnityEngine;

namespace NiDebugger.Editor
{
    public readonly struct ObjectRef
    {
        internal ObjectRef(Object obj)
        {
            Obj = obj;
        }

        public readonly Object Obj;
        
        public string Guid => AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(Obj));
        public string Path => AssetDatabase.GetAssetPath(Obj);
        public string PathRelatedToAssets => AssetDatabase.GetAssetPath(Obj).Remove(0, 7);
        
        public string AbsolutePath
        {
            get
            {
                var path = System.IO.Path.GetDirectoryName(Application.dataPath);
                var assetPath = AssetDatabase.GetAssetPath(Obj);

                path = path == null ? assetPath : System.IO.Path.Combine(path, assetPath);

                return path;
            }
        }

        public string CombineRelativePath(string path)
        {
            return System.IO.Path.Combine(Path, path);
        }

        public string CombineRelativePath(string path1, string path2)
        {
            return System.IO.Path.Combine(Path, path1, path2);
        }

        public string CombineAbsolutePath(string path)
        {
            return System.IO.Path.Combine(Path, path);
        }

        public string CombineAbsolutePath(string path1, string path2)
        {
            return System.IO.Path.Combine(Path, path1, path2);
        }

        public static implicit operator ObjectRef(Object obj)
        {
            return new ObjectRef(obj);
        }

        public static implicit operator Object(ObjectRef obj)
        {
            return obj.Obj;
        }
    }
}
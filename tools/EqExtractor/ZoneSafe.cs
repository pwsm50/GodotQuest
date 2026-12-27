using LanternExtractor.EQ.Wld.Fragments;

/// <summary>What Lantern's glTF writer asks for before it writes something that would break it.</summary>
static class ZoneSafe
{
    /// <summary>Write surfaces with animated vertices as they stand in the first frame.</summary>
    public static bool SkipMorphs;

    // Some skeletons (e.g. drk, the drake) have attachment-point bones outside the bone tree, with
    // empty names and no parent, which crashes the glTF writer. Hang them off the root bone.
    public static void FixBoneNames(SkeletonHierarchy skeleton)
    {
        var bones = skeleton.Skeleton;
        if (bones == null || bones.Count == 0) return;
        var root = bones[0];
        var T = typeof(LanternExtractor.EQ.Wld.DataTypes.SkeletonBone);
        void Put(object b, string n, object v) { var p = T.GetProperty(n); if (p != null) p.SetValue(b, v); else T.GetField(n)?.SetValue(b, v); }
        var prefix = (skeleton.ModelBase ?? "").ToUpperInvariant();
        for (int i = 1; i < bones.Count; i++)
        {
            var b = bones[i];
            if (b.Parent != null && !string.IsNullOrEmpty(b.CleanedName)) continue;
            var raw = b.Name ?? ("BONE" + i);
            var clean = raw.Replace("_DAG", "");
            if (prefix.Length > 0 && clean.StartsWith(prefix)) clean = clean.Substring(prefix.Length);
            clean = clean.ToLowerInvariant();
            if (clean.Length == 0) clean = "bone" + i;
            if (b.Parent == null)
            {
                Put(b, "Parent", root);
                root.Children ??= new List<int>();
                if (!root.Children.Contains(i)) root.Children.Add(i);
            }
            Put(b, "Name", raw);
            Put(b, "CleanedName", clean);
            Put(b, "FullPath", root.FullPath + "/" + raw);
            Put(b, "CleanedFullPath", root.CleanedFullPath + "/" + clean);
        }
    }
}

using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

public sealed class NativeBundleLoader : IDisposable
{
    private readonly Dictionary<string, AssetBundle> loaded =
        new Dictionary<string, AssetBundle>(
            StringComparer.Ordinal);

    private readonly List<string> loadOrder =
        new List<string>();

    private bool disposed;

    public int LoadedCount => loaded.Count;

    public AssetBundle LoadManifest(
        string bundleDirectory,
        string manifestPath,
        string rootBundle)
    {
        if (disposed)
            throw new ObjectDisposedException(
                nameof(NativeBundleLoader));

        if (loaded.Count != 0)
            throw new InvalidOperationException(
                "Loader already contains bundles.");

        var groups =
            new SortedDictionary<int, List<string>>();

        var names =
            new HashSet<string>(StringComparer.Ordinal);

        if (!Directory.Exists(bundleDirectory))
            throw new DirectoryNotFoundException(
                bundleDirectory);

        if (!File.Exists(manifestPath))
            throw new FileNotFoundException(
                "Manifest not found.", manifestPath);

        foreach (string rawLine in
            File.ReadAllLines(manifestPath))
        {
            string line = rawLine.Trim();

            if (line.Length == 0 || line.StartsWith("#"))
                continue;

            string[] fields = line.Split('\t');

            if (fields.Length != 2 ||
                !int.TryParse(fields[0], out int group) ||
                group < 1)
            {
                throw new InvalidDataException(
                    "Invalid manifest entry: " + line);
            }

            string name = fields[1].Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                name.Contains("/") ||
                name.Contains("\\") ||
                !name.EndsWith(
                    ".bundle", StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    "Invalid bundle name: " + name);
            }

            if (!names.Add(name))
                throw new InvalidDataException(
                    "Duplicate bundle: " + name);

            string path = Path.Combine(
                bundleDirectory, name);

            if (!File.Exists(path))
                throw new FileNotFoundException(
                    "Dependency not found.", path);

            if (!groups.ContainsKey(group))
                groups[group] = new List<string>();

            groups[group].Add(name);
        }

        if (!names.Contains(rootBundle))
            throw new InvalidDataException(
                "Root bundle missing from manifest.");

        Debug.Log("DEPENDENCY_LOAD_BEGIN");
        Debug.Log("DEPENDENCY_ROOT: " + rootBundle);
        Debug.Log("DEPENDENCY_EXPECTED: " + names.Count);
        Debug.Log("DEPENDENCY_GROUPS: " + groups.Count);

        var timer = Stopwatch.StartNew();

        try
        {
            foreach (var group in groups)
            {
                Debug.Log(
                    "DEPENDENCY_GROUP_BEGIN: " +
                    group.Key +
                    " | Bundles: " +
                    group.Value.Count);

                foreach (string name in group.Value)
                {
                    LoadBundle(bundleDirectory, name);
                }

                Debug.Log(
                    "DEPENDENCY_GROUP_COMPLETE: " +
                    group.Key);
            }

            timer.Stop();

            Debug.Log(
                "DEPENDENCY_LOADED_COUNT: " +
                loaded.Count);

            Debug.Log(
                "DEPENDENCY_LOAD_TIME_MS: " +
                timer.ElapsedMilliseconds);

            Debug.Log("DEPENDENCY_LOAD_COMPLETE");

            return loaded[rootBundle];
        }
        catch
        {
            UnloadAll();
            throw;
        }
    }

    private void LoadBundle(
        string directory,
        string name)
    {
        if (loaded.ContainsKey(name))
        {
            Debug.Log(
                "DEPENDENCY_ALREADY_LOADED: " + name);

            return;
        }

        string path = Path.Combine(directory, name);

        var timer = Stopwatch.StartNew();

        Debug.Log("DEPENDENCY_LOADING: " + name);

        AssetBundle bundle =
            AssetBundle.LoadFromFile(path);

        timer.Stop();

        if (bundle == null)
        {
            throw new InvalidOperationException(
                "Failed to load bundle: " + name);
        }

        loaded.Add(name, bundle);
        loadOrder.Add(name);

        Debug.Log(
            "DEPENDENCY_LOADED: " + name +
            " | InternalName: " + bundle.name +
            " | Milliseconds: " +
            timer.ElapsedMilliseconds);
    }

    public AssetBundle GetBundle(string name)
    {
        if (loaded.TryGetValue(name, out AssetBundle bundle))
            return bundle;

        return null;
    }

    public void UnloadAll()
    {
        Debug.Log("DEPENDENCY_UNLOAD_BEGIN");

        for (int i = loadOrder.Count - 1; i >= 0; i--)
        {
            string name = loadOrder[i];

            if (loaded.TryGetValue(name, out AssetBundle bundle)
                && bundle != null)
            {
                bundle.Unload(true);

                Debug.Log(
                    "DEPENDENCY_UNLOADED: " + name);
            }
        }

        loaded.Clear();
        loadOrder.Clear();

        Debug.Log("DEPENDENCY_UNLOAD_COMPLETE");
    }

    public void Dispose()
    {
        if (disposed)
            return;

        UnloadAll();
        disposed = true;
    }
}

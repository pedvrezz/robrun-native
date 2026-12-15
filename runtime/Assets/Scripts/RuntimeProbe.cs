using System;
using System.IO;
using UnityEngine;

public class RuntimeProbe : MonoBehaviour
{
    private NativeBundleLoader dependencyLoader;
    private AssetBundle standaloneBundle;

    private void ReleaseBundles()
    {
        if (dependencyLoader != null)
        {
            dependencyLoader.Dispose();
            dependencyLoader = null;
        }

        if (standaloneBundle != null)
        {
            standaloneBundle.Unload(true);
            standaloneBundle = null;
        }
    }

    private void OnApplicationQuit()
    {
        ReleaseBundles();
    }

    private void OnDestroy()
    {
        ReleaseBundles();
    }

    private void Start()
    {
        Debug.Log("Unity: " + Application.unityVersion);
        Debug.Log("Platform: " + Application.platform);
        Debug.Log("GPU: " + SystemInfo.graphicsDeviceName);

        string path = Environment.GetEnvironmentVariable("BUNDLE_PATH");

        if (string.IsNullOrEmpty(path) || !File.Exists(path))
        {
            Debug.LogError("Bundle file not found");
            Application.Quit(1);
            return;
        }

        Debug.Log("Bundle: " + Path.GetFileName(path));

        try
        {
            string manifestPath =
                Environment.GetEnvironmentVariable(
                    "BUNDLE_MANIFEST");

            AssetBundle bundle;

            if (!string.IsNullOrWhiteSpace(manifestPath))
            {
                Debug.Log("BUNDLE_MODE: DEPENDENCY_MANIFEST");
                Debug.Log("BUNDLE_MANIFEST: " + manifestPath);

                dependencyLoader = new NativeBundleLoader();

                bundle = dependencyLoader.LoadManifest(
                    Path.GetDirectoryName(
                        Path.GetFullPath(path)),
                    manifestPath,
                    Path.GetFileName(path));
            }
            else
            {
                Debug.Log("BUNDLE_MODE: STANDALONE");

                standaloneBundle =
                    AssetBundle.LoadFromFile(path);

                bundle = standaloneBundle;
            }

            if (bundle == null)
            {
                Debug.LogError("BUNDLE_LOAD_FAILED");
                Application.Quit(2);
                return;
            }

            Debug.Log("BUNDLE_LOAD_SUCCESS");
            Debug.Log("Asset count: " + bundle.GetAllAssetNames().Length);
            Debug.Log("Scene count: " + bundle.GetAllScenePaths().Length);


            foreach (string asset in bundle.GetAllAssetNames())
            {
                Debug.Log("ASSET: " + asset);
            }

            foreach (string scene in bundle.GetAllScenePaths())
            {
                Debug.Log("SCENE: " + scene);
            }


            if (Environment.GetEnvironmentVariable(
                "INSPECT_TYPED_ASSETS") == "1")
            {
                TypedAssetInspector.Inspect(bundle);
                ReleaseBundles();
                Application.Quit(0);
                return;
            }

            if (Environment.GetEnvironmentVariable(
                "INSPECT_ASSET_TYPES") == "1")
            {
                AssetTypeInspector.Inspect(bundle);
                ReleaseBundles();
                Application.Quit(0);
                return;
            }

            string modelPath =
                Environment.GetEnvironmentVariable("MODEL_PATH");

            if (!string.IsNullOrEmpty(modelPath))
            {
                if (!ModelPreview.Show(
                    bundle, modelPath, dependencyLoader))
                {
                    ReleaseBundles();
                    Application.Quit(4);
                }

                return;
            }

            ReleaseBundles();

            Application.Quit(0);
        }
        catch (Exception error)
        {
            Debug.LogError(error.ToString());
            ReleaseBundles();
            Application.Quit(3);
        }
    }
}

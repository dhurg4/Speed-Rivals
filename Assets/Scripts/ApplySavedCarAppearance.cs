using System.Collections.Generic;
using UnityEngine;

public class ApplySavedCarAppearance : MonoBehaviour
{
    [SerializeField] private int playerNumber = 1;

    // Use the same order as the customization menu.
    [SerializeField] private GameObject[] carOptions;

    private void Awake()
    {
        if (carOptions.Length == 0)
        {
            Debug.LogError("Assign the car options.", this);
            return;
        }

        string key = playerNumber == 2 ? "Player2Car" : "Player1Car";
        int index = Mathf.Clamp(
            PlayerPrefs.GetInt(key, 0), 0, carOptions.Length - 1
        );

        GameObject selectedPrefab = carOptions[index];

        if (selectedPrefab == null)
        {
            Debug.LogError("The selected car option is missing.", this);
            return;
        }

        var sourceRenderers = new Dictionary<string, MeshRenderer>();

        foreach (MeshRenderer source in
                 selectedPrefab.GetComponentsInChildren<MeshRenderer>(true))
        {
            string path = GetPath(
                source.transform, selectedPrefab.transform
            );

            sourceRenderers[path] = source;
        }

        int applied = 0;

        foreach (MeshRenderer target in
                 GetComponentsInChildren<MeshRenderer>(true))
        {
            string path = GetPath(target.transform, transform);

            if (sourceRenderers.TryGetValue(path, out MeshRenderer source))
            {
                target.sharedMaterials = source.sharedMaterials;
                applied++;
            }
        }

        if (applied == 0)
        {
            Debug.LogWarning(
                "No matching car parts found. Check the prefab child names.",
                this
            );
        }
    }

    private static string GetPath(Transform part, Transform root)
    {
        string path = "";

        while (part != root && part != null)
        {
            path = string.IsNullOrEmpty(path)
                ? part.name
                : part.name + "/" + path;

            part = part.parent;
        }

        return path;
    }
}
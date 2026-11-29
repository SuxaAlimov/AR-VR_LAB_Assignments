using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class AnchorPersistence : MonoBehaviour
{
    [SerializeField] private GameObject contentPrefab;

    private const string DeviceKey = "Lab7.DeviceAnchor";
    private const string PreviewKey = "Lab7.SyntheticRoomPose";
    private GameObject placedContent;
    private bool busy;

    [Serializable]
    private struct PreviewPose
    {
        public Vector3 position;
        public Quaternion rotation;
    }

    public async void CreateAndSaveAnchor(Vector3 position, Quaternion rotation, bool preview)
    {
        if (busy)
            return;

        if (preview)
        {
            ReplaceContent(Instantiate(contentPrefab, position, rotation));
            PlayerPrefs.SetString(PreviewKey, JsonUtility.ToJson(new PreviewPose
            {
                position = position,
                rotation = rotation
            }));
            PlayerPrefs.Save();
            Debug.Log($"AnchorPersistence: saved synthetic-room pose at {position}.", this);
            return;
        }

        busy = true;
        GameObject candidate = null;
        try
        {
            candidate = Instantiate(contentPrefab, position, rotation);
            var anchor = candidate.AddComponent<OVRSpatialAnchor>();
            if (!await anchor.WhenCreatedAsync() || this == null)
                return;

            var result = await anchor.SaveAnchorAsync();
            if (this == null)
                return;
            if (!result.Success)
            {
                Debug.LogWarning("AnchorPersistence: device anchor save failed.", this);
                return;
            }

            PlayerPrefs.SetString(DeviceKey, anchor.Uuid.ToString());
            PlayerPrefs.Save();
            ReplaceContent(candidate);
            candidate = null;
            Debug.Log($"AnchorPersistence: saved device anchor {anchor.Uuid}.", this);
        }
        catch (Exception error)
        {
            Debug.LogWarning($"AnchorPersistence: {error.Message}", this);
        }
        finally
        {
            if (candidate != null)
                Destroy(candidate);
            busy = false;
        }
    }

    public async void LoadSavedAnchor(bool preview)
    {
        if (busy)
            return;

        if (preview)
        {
            if (PlayerPrefs.HasKey(PreviewKey))
            {
                var saved = JsonUtility.FromJson<PreviewPose>(PlayerPrefs.GetString(PreviewKey));
                ReplaceContent(Instantiate(contentPrefab, saved.position, saved.rotation));
                Debug.Log("AnchorPersistence: restored synthetic-room pose.", this);
            }
            return;
        }

        if (!Guid.TryParse(PlayerPrefs.GetString(DeviceKey), out Guid uuid))
            return;

        busy = true;
        try
        {
            var anchors = new List<OVRSpatialAnchor.UnboundAnchor>();
            var result = await OVRSpatialAnchor.LoadUnboundAnchorsAsync(new[] { uuid }, anchors);
            if (this == null || !result.Success || anchors.Count == 0)
                return;

            var anchor = anchors[0];
            if (!await anchor.LocalizeAsync() || this == null)
                return;

            var content = Instantiate(contentPrefab);
            anchor.BindTo(content.AddComponent<OVRSpatialAnchor>());
            ReplaceContent(content);
            Debug.Log($"AnchorPersistence: reloaded device anchor {uuid}.", this);
        }
        catch (Exception error)
        {
            Debug.LogWarning($"AnchorPersistence: {error.Message}", this);
        }
        finally
        {
            busy = false;
        }
    }

    private void ReplaceContent(GameObject content)
    {
        if (placedContent != null)
            Destroy(placedContent);
        placedContent = content;
    }
}

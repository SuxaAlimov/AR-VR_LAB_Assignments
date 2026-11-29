using System.Collections.Generic;
using Meta.XR.MRUtilityKit;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(SceneQuery), typeof(Lab7View))]
public sealed class EnvironmentalTagger : MonoBehaviour
{
    public GameObject infoTagPrefab;

    private readonly List<GameObject> spawned = new();
    private SceneQuery roomQuery;
    private Lab7View view;
    private TMP_FontAsset font;

    private void OnEnable()
    {
        roomQuery = GetComponent<SceneQuery>();
        view = GetComponent<Lab7View>();
        roomQuery.RoomLoaded += PlaceTags;
    }

    private void OnDisable()
    {
        roomQuery.RoomLoaded -= PlaceTags;
        ClearTags();
        if (font != null)
        {
            Destroy(font);
            font = null;
        }
    }

    private void PlaceTags(MRUKRoom room)
    {
        ClearTags();
        if (font == null)
            font = TMP_FontAsset.CreateFontAsset(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));

        Vector3 viewer = view.ViewCamera.transform.position;
        var floor = room.GetFloorAnchor();
        int floorCount = 0;
        if (floor != null)
        {
            SpawnTag(floor.transform.position + Vector3.up * 0.4f,
                viewer, "Floor\nRoom footprint tracked");
            floorCount = 1;
        }

        int wallCount = 0;
        var walls = room.GetWallAnchors();
        if (walls != null)
        {
            foreach (var wall in walls)
            {
                if (wall == null)
                    continue;

                Vector3 position = wall.transform.position;
                Vector3 normal = wall.transform.forward;
                if (Vector3.Dot(normal, viewer - position) < 0f)
                    normal = -normal;
                SpawnTag(position + normal * 0.05f, viewer, "Wall\nEst. heat loss: moderate (sample)");
                wallCount++;
            }
        }

        Debug.Log($"EnvironmentalTagger: placed {floorCount} floor tag(s) and {wallCount} wall tag(s).", this);
    }

    private void SpawnTag(Vector3 position, Vector3 viewer, string content)
    {
        Vector3 direction = Vector3.ProjectOnPlane(position - viewer, Vector3.up);
        Quaternion rotation = direction.sqrMagnitude > 0.0001f
            ? Quaternion.LookRotation(direction, Vector3.up) : Quaternion.identity;
        var tag = Instantiate(infoTagPrefab, position, rotation);
        var label = tag.GetComponentInChildren<TMP_Text>(true);
        label.font = font;
        label.text = content;
        spawned.Add(tag);
    }

    private void ClearTags()
    {
        foreach (var tag in spawned)
            Destroy(tag);
        spawned.Clear();
    }
}


using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class RoomBuilder
{
    [MenuItem("Tools/Build Encounter Rooms")]
    public static void BuildRooms()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Exit Play Mode first.");
            return;
        }

        GameObject oldMap = GameObject.Find("EncounterRooms");

        if (oldMap != null)
        {
            Undo.DestroyObjectImmediate(oldMap);
        }

        GameObject root = new GameObject("EncounterRooms");
        Undo.RegisterCreatedObjectUndo(root, "Build Rooms");

        // Outer walls
        CreateWall(root, "Wall_Left",
            new Vector3(-10, 1.5f, 0),
            new Vector3(0.5f, 3, 40));

        CreateWall(root, "Wall_Right",
            new Vector3(10, 1.5f, 0),
            new Vector3(0.5f, 3, 40));

        CreateWall(root, "Wall_Front",
            new Vector3(0, 1.5f, 20),
            new Vector3(20, 3, 0.5f));

        CreateWall(root, "Wall_Back",
            new Vector3(0, 1.5f, -20),
            new Vector3(20, 3, 0.5f));

        // Room 1 divider
        CreateWall(root, "Room1_Wall_A",
            new Vector3(-9, 1.5f, -7),
            new Vector3(2, 3, 0.5f));

        CreateWall(root, "Room1_Wall_B",
            new Vector3(3, 1.5f, -7),
            new Vector3(14, 3, 0.5f));

        // Room 2 divider
        CreateWall(root, "Room2_Wall_A",
            new Vector3(-3, 1.5f, 7),
            new Vector3(14, 3, 0.5f));

        CreateWall(root, "Room2_Wall_B",
            new Vector3(9, 1.5f, 7),
            new Vector3(2, 3, 0.5f));

        // Tactical cover
        CreateWall(root, "Cover_01",
            new Vector3(0, 1.25f, 0),
            new Vector3(5, 2.5f, 1));

        CreateWall(root, "Cover_02",
            new Vector3(6, 1.25f, -3),
            new Vector3(2, 2.5f, 2));

        CreateWall(root, "Cover_03",
            new Vector3(-5, 1.25f, 13),
            new Vector3(2, 2.5f, 3));

        // Disable old obstacles
        DisableObject("ObstacleCourse");
        DisableObject("TargetCube");

        // Player spawn
        MoveObject("Player",
            new Vector3(0, 0, -15));

        GameObject player = GameObject.Find("Player");

        if (player != null)
        {
            Undo.RecordObject(player.transform, "Rotate Player");
            player.transform.rotation = Quaternion.identity;
        }

        // Enemy spawn
        MoveObject("EnemyCapsule",
            new Vector3(0, 1, 13));

        // Patrol points
        MoveObject("PatrolPoint1",
            new Vector3(7, 0, 10));

        MoveObject("PatrolPoint2",
            new Vector3(7, 0, 17));

        MoveObject("PatrolPoint3",
            new Vector3(-2, 0, 17));

        EditorSceneManager.MarkSceneDirty(root.scene);

        Selection.activeGameObject = root;

        Debug.Log("Encounter rooms created successfully!");
        Debug.Log("Please rebuild the NavMesh.");
    }

    private static void CreateWall(
        GameObject root,
        string objectName,
        Vector3 position,
        Vector3 scale)
    {
        GameObject wall =
            GameObject.CreatePrimitive(PrimitiveType.Cube);

        Undo.RegisterCreatedObjectUndo(wall, "Create Wall");

        wall.name = objectName;
        wall.transform.SetParent(root.transform);
        wall.transform.position = position;
        wall.transform.localScale = scale;
        wall.transform.rotation = Quaternion.identity;
        wall.isStatic = true;
    }

    private static void MoveObject(
        string objectName,
        Vector3 position)
    {
        GameObject obj = GameObject.Find(objectName);

        if (obj != null)
        {
            Undo.RecordObject(obj.transform, "Move Object");
            obj.transform.position = position;
        }
        else
        {
            Debug.LogWarning(objectName + " not found.");
        }
    }

    private static void DisableObject(string objectName)
    {
        GameObject obj = GameObject.Find(objectName);

        if (obj != null)
        {
            Undo.RecordObject(obj, "Disable Object");
            obj.SetActive(false);
        }
    }
}

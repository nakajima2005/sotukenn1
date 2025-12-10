using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(MazeGenerator))]
public class MazeGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        MazeGenerator mazeGenerator = (MazeGenerator)target;

        if (GUILayout.Button("作る"))
        {
            mazeGenerator.GenerateMaze();
        }
        if (GUILayout.Button("消す"))
        {
            mazeGenerator.ClearMaze();
        }
    }
}

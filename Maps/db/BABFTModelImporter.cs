using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

/// <summary>
/// Unity Editor 工具：导入 BABFT (Build a Boat for Treasure) 蓝图 db.json 模型
///
/// 使用方法：
/// 1. 将此脚本放入 Unity 项目的 Assets/Editor/ 文件夹
/// 2. 菜单栏 → Tools → Import BABFT Model → 选择 db.json 文件
/// 3. 模型会自动生成在场景中
/// </summary>
public class BABFTModelImporter : EditorWindow
{
    private string jsonPath = "";
    private Material defaultMaterial;

    [MenuItem("Tools/Import BABFT Model (db.json)")]
    public static void ShowWindow()
    {
        GetWindow<BABFTModelImporter>("BABFT 模型导入");
    }

    private void OnGUI()
    {
        GUILayout.Label("BABFT 蓝图模型导入工具", EditorStyles.boldLabel);
        GUILayout.Space(10);

        EditorGUILayout.HelpBox(
            "将 Build a Boat for Treasure 的 db.json 蓝图文件导入到 Unity 场景中。\n" +
            "支持的方块类型：长方体 (PrimitiveType 3)、圆柱体 (PrimitiveType 2)\n" +
            "颜色和位置/旋转/缩放都会被正确还原。",
            MessageType.Info);

        GUILayout.Space(10);

        GUILayout.Label("JSON 文件路径：");
        EditorGUILayout.BeginHorizontal();
        jsonPath = EditorGUILayout.TextField(jsonPath);
        if (GUILayout.Button("浏览...", GUILayout.Width(60)))
        {
            string selected = EditorUtility.OpenFilePanel("选择 db.json 文件", "", "json");
            if (!string.IsNullOrEmpty(selected))
                jsonPath = selected;
        }
        EditorGUILayout.EndHorizontal();

        GUILayout.Space(10);

        GUI.enabled = !string.IsNullOrEmpty(jsonPath) && File.Exists(jsonPath);
        if (GUILayout.Button("导入模型到场景", GUILayout.Height(40)))
        {
            ImportModel(jsonPath);
        }
        GUI.enabled = true;

        // 也支持直接拖放文件
        GUILayout.Space(15);
        GUILayout.Label("或者将 db.json 文件拖放到这里：", EditorStyles.centeredGreyMiniLabel);

        // 处理拖放事件
        Event evt = Event.current;
        switch (evt.type)
        {
            case EventType.DragUpdated:
            case EventType.DragPerform:
                DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
                if (evt.type == EventType.DragPerform)
                {
                    DragAndDrop.AcceptDrag();
                    foreach (string path in DragAndDrop.paths)
                    {
                        if (path.EndsWith(".json"))
                        {
                            ImportModel(path);
                            break;
                        }
                    }
                }
                evt.Use();
                break;
        }
    }

    private void ImportModel(string path)
    {
        if (!File.Exists(path))
        {
            EditorUtility.DisplayDialog("错误", $"文件不存在：\n{path}", "确定");
            return;
        }

        string jsonContent = File.ReadAllText(path);
        ModelData data;

        try
        {
            data = JsonUtility.FromJson<ModelData>(jsonContent);
        }
        catch (System.Exception e)
        {
            EditorUtility.DisplayDialog("JSON 解析错误", $"无法解析 JSON 文件：\n{e.Message}", "确定");
            return;
        }

        if (data.Blocks == null || data.Blocks.Length == 0)
        {
            EditorUtility.DisplayDialog("错误", "JSON 文件中没有找到方块数据 (Blocks)。", "确定");
            return;
        }

        // 创建根物体
        GameObject root = new GameObject("BABFT_Model");
        Undo.RegisterCreatedObjectUndo(root, "Import BABFT Model");

        // 统计
        int boxCount = 0, cylCount = 0;
        Dictionary<string, Material> materialCache = new Dictionary<string, Material>();

        // 创建默认材质
        Material defaultMat = new Material(Shader.Find("Standard"));
        defaultMat.SetFloat("_Metallic", 0.1f);
        defaultMat.SetFloat("_Glossiness", 0.4f);

        foreach (var block in data.Blocks)
        {
            // 创建方块子物体
            GameObject blockObj = new GameObject(block.Name ?? "Block");
            blockObj.transform.SetParent(root.transform);

            // 设置位置 (BABFT 坐标系和 Unity 一致：Y 轴朝上)
            Vector3 pos = new Vector3(
                block.Position?.x ?? 0f,
                block.Position?.y ?? 0f,
                block.Position?.z ?? 0f
            );
            blockObj.transform.localPosition = pos;

            // 设置旋转 (BABFT 用角度，Unity 也是角度)
            Quaternion rot = Quaternion.Euler(
                block.Rotation?.x ?? 0f,
                block.Rotation?.y ?? 0f,
                block.Rotation?.z ?? 0f
            );
            blockObj.transform.localRotation = rot;

            // 设置缩放
            Vector3 scale = new Vector3(
                Mathf.Abs(block.Scale?.x ?? 1f),
                Mathf.Abs(block.Scale?.y ?? 1f),
                Mathf.Abs(block.Scale?.z ?? 1f)
            );
            blockObj.transform.localScale = scale;

            // 获取颜色
            string colorHex = block.Properties?.Color ?? "898989FF";
            Color color = HexToColor(colorHex);

            // 获取/创建材质
            Material mat;
            if (!materialCache.TryGetValue(colorHex, out mat))
            {
                mat = new Material(defaultMat);
                mat.color = color;
                mat.name = $"BABFT_Mat_{colorHex}";
                materialCache[colorHex] = mat;
            }

            // 根据 PrimitiveType 创建网格
            int primitiveType = block.Properties?.PrimitiveType ?? 3;
            GameObject visualObj = blockObj;

            switch (primitiveType)
            {
                case 2: // 圆柱体
                    {
                        GameObject cyl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                        cyl.name = block.Name ?? "Cylinder";
                        cyl.transform.SetParent(blockObj.transform);
                        cyl.transform.localPosition = Vector3.zero;
                        cyl.transform.localRotation = Quaternion.identity;
                        cyl.transform.localScale = Vector3.one;
                        MeshRenderer mr = cyl.GetComponent<MeshRenderer>();
                        mr.sharedMaterial = mat;
                        // 移除碰撞体以节省资源（可选）
                        // DestroyImmediate(cyl.GetComponent<Collider>());
                        cylCount++;
                    }
                    break;

                case 3: // 长方体
                default:
                    {
                        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        cube.name = block.Name ?? "Cube";
                        cube.transform.SetParent(blockObj.transform);
                        cube.transform.localPosition = Vector3.zero;
                        cube.transform.localRotation = Quaternion.identity;
                        cube.transform.localScale = Vector3.one;
                        MeshRenderer mr = cube.GetComponent<MeshRenderer>();
                        mr.sharedMaterial = mat;
                        boxCount++;
                    }
                    break;
            }

            Undo.RegisterCreatedObjectUndo(blockObj, "Import BABFT Block");
        }

        // 选中根物体
        Selection.activeGameObject = root;
        EditorGUIUtility.PingObject(root);

        EditorUtility.DisplayDialog("导入完成",
            $"成功导入 {data.Blocks.Length} 个方块！\n\n" +
            $"长方体: {boxCount}\n" +
            $"圆柱体: {cylCount}\n\n" +
            $"模型已创建在场景中，根物体名为 \"BABFT_Model\"。",
            "确定");

        Debug.Log($"[BABFT Importer] 导入完成：{data.Blocks.Length} 个方块 ({boxCount} 长方体, {cylCount} 圆柱体)");
    }

    private static Color HexToColor(string hex)
    {
        // 格式: RRGGBBAA
        if (hex.Length < 6) return Color.gray;

        float r = int.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
        float g = int.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
        float b = int.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
        float a = 1f;
        if (hex.Length >= 8)
            a = int.Parse(hex.Substring(6, 2), System.Globalization.NumberStyles.HexNumber) / 255f;

        return new Color(r, g, b, a);
    }

    // --- JSON 数据结构 ---
    [System.Serializable]
    private class ModelData
    {
        public int RootObjectId;
        public BlockData[] Blocks;
    }

    [System.Serializable]
    private class BlockData
    {
        public string Name;
        public int ObjectId;
        public int ParentId;
        public Vector3Data Position;
        public Vector3Data Rotation;
        public Vector3Data Scale;
        public int BlockType;
        public BlockProperties Properties;
    }

    [System.Serializable]
    private class Vector3Data
    {
        public float x;
        public float y;
        public float z;
    }

    [System.Serializable]
    private class BlockProperties
    {
        public int PrimitiveType;
        public string Color;
        public int PrimitiveFlags;
        public bool Static;
        public int MovementSmoothing;
    }
}

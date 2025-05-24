using UnityEditor;
using UnityEngine;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Exportor
{
    internal class ExportorEditor : Editor
    {
        private static string configPath = @"Assets\TableExporter\Editor\ConfigAsset\config.Asset";
        private static string templatePath = @"Assets\TableExporter\Editor\ConfigAsset\template.Asset";



        [MenuItem("MyTool/Table Exporter/Export", false, 100)]
        private static void Precess()
        {
            Export();
        }

        [MenuItem("MyTool/Table Exporter/Create Asset/Create Config Asset", false, 201)]
        private static void CreateConfigAsset()
        {
            Config.CreateValue(configPath);
            Debug.Log("Create Config Asset Finish");
        }

        [MenuItem("MyTool/Table Exporter/Create Asset/Create Template Asset", false, 202)]
        private static void CreateTemplateAsset()
        {
            Template.CreateValue(templatePath);
            Debug.Log("Create Template Asset Finish");
        }

        [MenuItem("MyTool/Table Exporter/Selection Asset/Selection Config Asset", false, 301)]
        private static void SelectionConfigAsset()
        {
            SelectionAsset(configPath);
        }

        [MenuItem("MyTool/Table Exporter/Selection Asset/Selection Template Asset", false, 302)]
        private static void SelectionTemplatePathAsset()
        {
            SelectionAsset(templatePath);
        }


        [MenuItem("MyTool/Table Exporter/Clear Output/Clear Code", false, 401)]
        private static void ClearOutputCode()
        {
            Config.LoadValue(configPath);
            ClearFile(Config.Inst.SaveCodePath);
        }

        [MenuItem("MyTool/Table Exporter/Clear Output/Clear Data", false, 402)]
        private static void ClearOutputData()
        {
            Config.LoadValue(configPath);
            ClearFile(Config.Inst.SaveDataPath);
        }

        /// <summary>
        /// 导出数据
        /// </summary>
        private static void Export()
        {
            Log.Reset();

            // 加载配置
            Config.LoadValue(configPath);
            Template.LoadValue(templatePath);

            // 处理文件
            if (!Log.ErrorFlag)
            {
                Exportor e = new Exportor();
                e.precessFiles();
            }

            // 结束
            if (Log.ErrorFlag)
            {
                Log.PrintError("处理失败");
            }
            else
            {
                Log.PrintLog("处理完成");
            }

            // 打印
            if (Log.ErrorFlag)
            {
                EditorUtility.DisplayDialog("Exporter Error", string.Join('\n', Log.GetMsg(true)), "ok");
            }
            else if (Config.Inst.IsLogDetail)
            {
                EditorUtility.DisplayDialog("Exporter", string.Join('\n', Log.GetMsg(false)), "ok");
            }

            // 刷新
            AssetDatabase.Refresh();
        }

        /// <summary>
        /// 选中文件
        /// </summary>
        /// <param name="path"></param>
        private static void SelectionAsset(string path)
        {
            Object obj = AssetDatabase.LoadAssetAtPath<Object>(path);
            if (obj != null)
            {
                Selection.activeObject = obj;
                Debug.Log("Asset:" + obj);
            }
            else
            {
                Debug.LogWarning("Can not find Asset:" + path);
            }
        }

        /// <summary>
        /// 清除文件夹下的所有文件
        /// </summary>
        /// <param name="dirPath"></param>
        private static void ClearFile(string dirPath)
        {
            try
            {
                string[] files = System.IO.Directory.GetFiles(dirPath);
                for (int i = 0; i < files.Length; i++)
                {
                    System.IO.File.Delete(files[i]);
                }
                EditorUtility.DisplayDialog("Exporter Clear", "清除文件成功,path:" + dirPath, "ok");
            }
            catch
            {
                EditorUtility.DisplayDialog("Exporter Clear Error", "清除文件失败,path:" + dirPath, "ok");
            }
            AssetDatabase.Refresh();
        }
    }
}
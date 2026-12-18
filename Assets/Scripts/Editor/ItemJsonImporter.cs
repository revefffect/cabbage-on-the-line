using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using UnityEditor;
using UnityEngine;

namespace CabbageOnTheLine
{
    public sealed class ItemJsonImporter : EditorWindow
    {
        private const string ItemFolder = "Assets/Items";

        [MenuItem("Tools/Cabbage on the Line/Import item JSON")]
        private static void Open() => GetWindow<ItemJsonImporter>("Импорт предмета");

        private void OnGUI()
        {
            EditorGUILayout.LabelField(
                $"Поля JSON — name, kind и amount. Повторный импорт обновит предмет в {ItemFolder} по имени файла.",
                EditorStyles.wordWrappedLabel);
            if (!GUILayout.Button("Выбрать JSON…", GUILayout.Height(28)))
                return;

            string path = EditorUtility.OpenFilePanel("Выбрать предмет", Path.GetFullPath("Examples"), "json");
            if (string.IsNullOrEmpty(path))
                return;

            try
            {
                string action = ImportFile(path) ? "Создан" : "Обновлён";
                ShowNotification(new GUIContent($"{action} {Path.GetFileNameWithoutExtension(path)}.asset"));
            }
            catch (JsonException error)
            {
                EditorUtility.DisplayDialog("Ошибка JSON",
                    $"Проверь строку {error.LineNumber + 1}, позицию {error.BytePositionInLine + 1}.", "OK");
            }
            catch (Exception error)
            {
                EditorUtility.DisplayDialog("Ошибка импорта", error.Message, "OK");
            }
        }

        private static bool ImportFile(string path)
        {
            string fileName = Path.GetFileNameWithoutExtension(path);
            if (string.IsNullOrWhiteSpace(fileName) || !path.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Выбери файл с расширением .json.");

            var (name, kind, amount) = ReadItem(path);
            if (!AssetDatabase.IsValidFolder(ItemFolder))
                AssetDatabase.CreateFolder("Assets", "Items");

            string assetPath = $"{ItemFolder}/{fileName}.asset";
            var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(assetPath);
            if (item)
            {
                Undo.RecordObject(item, "Импорт предмета");
                item.SetData(name, kind, amount);
                EditorUtility.SetDirty(item);
                AssetDatabase.SaveAssetIfDirty(item);
                return false;
            }

            if (File.Exists(assetPath) || Directory.Exists(assetPath))
                throw new IOException($"Путь {assetPath} занят другим файлом или папкой.");

            item = CreateInstance<ItemDefinition>();
            item.SetData(name, kind, amount);
            AssetDatabase.CreateAsset(item, assetPath);
            if (AssetDatabase.Contains(item))
                return true;

            DestroyImmediate(item);
            throw new IOException($"Не удалось сохранить {assetPath}.");
        }

        private static (string name, ItemKind kind, int amount) ReadItem(string path)
        {
            using var json = JsonDocument.Parse(File.ReadAllText(path));
            var root = json.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException("В файле должен быть один JSON-объект.");

            var keys = new HashSet<string>();
            foreach (var field in root.EnumerateObject())
                if (!keys.Add(field.Name))
                    throw new InvalidDataException($"Поле {field.Name} указано несколько раз.");

            string name = ReadString(root, "name");
            if (string.IsNullOrEmpty(name))
                throw new InvalidDataException("Укажи название предмета в поле name.");

            ItemKind kind = ReadString(root, "kind") switch
            {
                "Cabbage" => ItemKind.Cabbage,
                "Repair" => ItemKind.Repair,
                _ => throw new InvalidDataException("Для kind укажи Cabbage или Repair.")
            };

            if (!root.TryGetProperty("amount", out var value) || value.ValueKind != JsonValueKind.Number ||
                !value.TryGetInt32(out int amount) || amount <= 0)
                throw new InvalidDataException("В amount нужно положительное целое число.");

            return (name, kind, amount);
        }

        private static string ReadString(JsonElement root, string key) =>
            root.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String
                ? value.GetString().Trim() : null;
    }
}

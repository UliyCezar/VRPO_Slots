using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;

namespace VRPO_5
{
    internal static class SaveManager
    {
        private static string path = "save.json";

        public static void Save(SaveData data)
        {
            string json = JsonConvert.SerializeObject(data, Formatting.Indented);

            File.WriteAllText(path, json);
        }

        public static SaveData Load()
        {
            if (!File.Exists(path))
            {
                return null;
            }

            string json = File.ReadAllText(path);

            return JsonConvert.DeserializeObject<SaveData>(json);
        }
    }
}

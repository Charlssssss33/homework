using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static homework.Settings;

namespace homework
{
    public class Settings
    {
        public int VolumeLevel { get; set; }
        public string Language { get; set; }
        public bool IsDarkMode { get; set; }

        public Settings()
        {
            VolumeLevel = 50;
            Language = "en";
            IsDarkMode = false;
        }

        public void Display()
        {
            Console.WriteLine($"Громкость: {VolumeLevel}%, Язык: {Language}, Тёмная тема: {(IsDarkMode ? "Да" : "Нет")}");
        }
        public class SettingsManager
        {
            public void Save(Settings settings, string filePath)
            {
                string json = JsonConvert.SerializeObject(settings, Formatting.Indented);
                File.WriteAllText(filePath, json);
                Console.WriteLine($"✓ Настройки сохранены в {filePath}");
            }

            public Settings Load(string filePath)
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    return JsonConvert.DeserializeObject<Settings>(json) ?? new Settings();
                }
                return new Settings();
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = "settings.json";
            var manager = new SettingsManager();

            // Создание и сохранение
            var settings1 = new Settings();
            manager.Save(settings1, path);

            // Загрузка и изменение
            var settings2 = manager.Load(path);
            settings2.VolumeLevel = 100;
            settings2.Language = "fr";
            settings2.IsDarkMode = true;
            manager.Save(settings2, path);

            // Проверка
            var settings3 = manager.Load(path);
            settings3.Display();
        }
    }
}

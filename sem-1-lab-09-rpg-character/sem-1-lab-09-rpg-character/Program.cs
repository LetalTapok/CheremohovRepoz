using System;
using System.IO;
using System.Threading;

namespace sem_1_lab_09_rpg_character
{
    public class Character
    {
        private const int ExperienceForLevelUp = 100;

        public string Name { get; }
        public string CharClass { get; private set; }
        public int MaxHealth { get; }
        public int Health { get; private set; }
        public int Level { get; private set; }
        public int Experience { get; private set; }
        public int Gold { get; private set; }
        public int Strength { get; private set; }
        public int Defense { get; private set; }

        // Для тестов
        public Character(string name, int maxHealth)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Имя не может быть пустым.");
            if (maxHealth <= 0) throw new ArgumentException("Здоровье должно быть > 0.");
            Name = name;
            MaxHealth = maxHealth;
            Health = maxHealth;
            CharClass = "Unknown";
            Level = 1;
            Strength = 10;
            Defense = 5;
        }

        // Для загрузки из файла
        public Character(string name, string charClass, int maxHealth, int level, int exp, int gold, int str, int def)
            : this(name, maxHealth)
        {
            CharClass = charClass;
            Level = level;
            Experience = exp;
            Gold = gold;
            Strength = str;
            Defense = def;
        }

        public void TakeDamage(int damage)
        {
            if (damage < 0) throw new ArgumentException("Урон не может быть отрицательным.");
            // Учет защиты (из твоего кода)
            int effectiveDamage = Math.Max(0, damage - Defense);
            Health = Math.Max(0, Health - effectiveDamage);
        }

        public void Heal(int amount)
        {
            if (amount < 0) throw new ArgumentException("Лечение не может быть отрицательным.");
            Health = Math.Min(MaxHealth, Health + amount);
        }

        public void GainExperience(int amount)
        {
            if (amount < 0) throw new ArgumentException("Опыт не может быть отрицательным.");
            Experience += amount;
        }

        public void LevelUp()
        {
            if (Experience < ExperienceForLevelUp)
                throw new InvalidOperationException("Недостаточно опыта.");

            Level++;
            Experience -= ExperienceForLevelUp;
            Strength++;
            Defense++;
        }

        public void GainGold(int amount)
        {
            if (amount < 0) throw new ArgumentException("Золото не может быть отрицательным.");
            Gold += amount;
        }

        public void SpendGold(int amount)
        {
            if (amount < 0) throw new ArgumentException("Золото не может быть отрицательным.");
            if (amount > Gold) throw new InvalidOperationException("Недостаточно золота.");
            Gold -= amount;
        }

        public void ChooseClass(string charClass)
        {
            if (string.IsNullOrWhiteSpace(charClass)) throw new ArgumentException("Класс не может быть пустым.");
            CharClass = charClass;
        }

        public override string ToString()
        {
            return $"{Name} | Класс: {CharClass} | Ур: {Level} | HP: {Health}/{MaxHealth} | Опыт: {Experience}/{ExperienceForLevelUp} | Золото: {Gold} | Сила: {Strength} | Защита: {Defense}";
        }
    }

    public class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Character player;
            try
            {
                player = LoadCharacter("character.txt");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка загрузки: {ex.Message}");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            bool showInfo = true;

            while (true)
            {
                Console.Clear();
                if (showInfo)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine(player);
                    Console.ResetColor();
                    Console.WriteLine("----------------------------------------------------------------------");
                }

                Console.WriteLine($"1 - {(showInfo ? "Скрыть" : "Показать")} инфо");
                Console.WriteLine("2 - Получить урон");
                Console.WriteLine("3 - Восстановить здоровье");
                Console.WriteLine("4 - Получить опыт");
                Console.WriteLine("5 - Повысить уровень");
                Console.WriteLine("6 - Получить золото");
                Console.WriteLine("7 - Потратить золото");
                Console.WriteLine("8 - Выбрать класс");
                Console.WriteLine("0 - Выход");
                Console.Write("> ");

                string choice = Console.ReadLine();
                if (choice == "0") break;
                if (choice == "1") { showInfo = !showInfo; continue; }

                try
                {
                    if (choice == "2") { Console.Write("Урон: "); player.TakeDamage(int.Parse(Console.ReadLine())); }
                    else if (choice == "3") { Console.Write("Лечение: "); player.Heal(int.Parse(Console.ReadLine())); }
                    else if (choice == "4") { Console.Write("Опыт: "); player.GainExperience(int.Parse(Console.ReadLine())); }
                    else if (choice == "5") { player.LevelUp(); }
                    else if (choice == "6") { Console.Write("Золото: "); player.GainGold(int.Parse(Console.ReadLine())); }
                    else if (choice == "7") { Console.Write("Трата: "); player.SpendGold(int.Parse(Console.ReadLine())); }
                    else if (choice == "8") { Console.Write("Класс: "); player.ChooseClass(Console.ReadLine()); }
                }
                catch (FormatException) { Console.WriteLine("\nОшибка: введите число!"); Thread.Sleep(1500); }
                catch (Exception ex) { Console.WriteLine($"\nОшибка: {ex.Message}"); Thread.Sleep(1500); }
            }
        }

        private static Character LoadCharacter(string path)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("Файл не найден.");
            string[] parts = File.ReadAllText(path).Trim().Split('|');
            if (parts.Length != 8) throw new FormatException("Неверный формат файла.");
            return new Character(parts[0], parts[1], int.Parse(parts[2]), int.Parse(parts[3]), int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6]), int.Parse(parts[7]));
        }
    }
}
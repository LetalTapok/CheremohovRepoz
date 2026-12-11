using System;
using System.Globalization;
using System.IO;

namespace sem_1_lab_03_report_generator
{
    public class Program
    {
        public static string BuildReport(string[] lines)
        {
            // флаг, показывающий, что событие идет
            bool inEvent = false;
            DateTime eventDay = DateTime.MinValue;
            string winnerClan = "";
            int winnerPoints = 0;
            string eventItem = "";
            string consolationReward = "";
            int warnCount = 0;
            int errorCount = 0;

            foreach (string line in lines)
            {
                // проверяем начало события
                if (line.Contains("Событие началось:"))
                {
                    inEvent = true;
                    string dateString = line.Substring(0, 10);
                    eventDay = DateTime.ParseExact(dateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    continue;
                }

                if (inEvent)
                {
                    // проверяем конец события
                    if (line.Contains("закрыто"))
                    {
                        break;
                    }

                    // ищем имя победителя
                    if (line.Contains("объявлены победителями"))
                    {
                        int startPos = line.IndexOf("] ") + 2;
                        int endPos = line.IndexOf(" объявлены победителями");
                        winnerClan = line.Substring(startPos, endPos - startPos);
                    }

                    // ищем очки победителя (безопасно, без исключений)
                    if (line.Contains("очков события") && !line.Contains("утешительную награду:"))
                    {
                        int startPos = line.IndexOf("] ") + 2;
                        int midPos = line.IndexOf(" получили");

                        if (midPos > startPos)
                        {
                            string clanName = line.Substring(startPos, midPos - startPos);
                            int pStart = midPos + " получили ".Length;
                            int pEnd = line.IndexOf(" очков", pStart);

                            if (pEnd > pStart)
                            {
                                string pointsText = line.Substring(pStart, pEnd - pStart);
                                int pointsValue;

                                if (int.TryParse(pointsText, out pointsValue))
                                {
                                    if (winnerClan == "" || winnerClan == clanName)
                                    {
                                        winnerPoints = pointsValue;
                                    }
                                }
                            }
                        }
                    }

                    // ищем предмет
                    if (line.Contains("ивентовый предмет:"))
                    {
                        string searchString = "ивентовый предмет: ";
                        int startPos = line.IndexOf(searchString) + searchString.Length;
                        eventItem = line.Substring(startPos).Trim();
                    }

                    // ищем утешительную награду и правильно склоняем
                    if (line.Contains("утешительную награду:"))
                    {
                        int startPos = line.IndexOf("] ") + 2;
                        int midPos = line.IndexOf(" получили");

                        if (midPos > startPos)
                        {
                            string clanName = line.Substring(startPos, midPos - startPos);

                            // меняем падеж: делим на слова и заменяем окончания
                            string[] words = clanName.Split(' ');
                            if (words.Length == 2)
                            {
                                string firstWord = words[0].Substring(0, words[0].Length - 2) + "ых";
                                string secondWord = words[1].Substring(0, words[1].Length - 1) + "ов";
                                clanName = firstWord + " " + secondWord;
                            }

                            int pointsStart = line.IndexOf(": ", midPos) + 2;
                            int pointsEnd = line.IndexOf(" очков", pointsStart);

                            if (pointsEnd > pointsStart)
                            {
                                string pointsValue = line.Substring(pointsStart, pointsEnd - pointsStart);
                                consolationReward = clanName + ": " + pointsValue + " очков";
                            }
                        }
                    }

                    if (line.Contains("[Warning]"))
                    {
                        warnCount++;
                    }

                    if (line.Contains("[Error]"))
                    {
                        errorCount++;
                    }
                }
            }

            // собираем текст отчета
            string finalReport = "# Итоги события: Восстание Ледяного Пламени\n\n";
            finalReport += $"Дата: {eventDay:dd.MM.yyyy}\n";
            finalReport += $"Победитель: {winnerClan}\n";
            finalReport += $"Очки победителя: {winnerPoints}\n";
            finalReport += $"Ивентовый предмет: {eventItem}\n";

            if (consolationReward != "")
            {
                finalReport += $"Утешительная награда {consolationReward}\n";
            }
            else
            {
                finalReport += "Утешительная награда: \n";
            }

            finalReport += $"Предупреждений во время события: {warnCount}\n";
            finalReport += $"Ошибок во время события: {errorCount}";

            return finalReport;
        }

        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string[] logLines = File.ReadAllLines("event_server.log");
            Console.WriteLine(BuildReport(logLines));
        }
    }
}
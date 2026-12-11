using System;
using System.Collections.Generic;
using System.IO;

namespace sem_1_lab_07_directory_tree
{
    public class TreeNode
    {
        public string Name { get; set; }
        public List<TreeNode> Children { get; set; } = new List<TreeNode>();
    }

    public class TreeBuilder
    {
        private static int _lineIndex;

        public static TreeNode Build(string[] lines)
        {
            _lineIndex = 1;
            var root = new TreeNode { Name = lines[0].Trim() };
            ParseChildren(lines, root);
            return root;
        }

        private static void ParseChildren(string[] lines, TreeNode parent)
        {
            while (_lineIndex < lines.Length)
            {
                var line = lines[_lineIndex].Trim();

                if (line == "END")
                {
                    _lineIndex++;
                    return;
                }

                if (line.StartsWith("BEGIN "))
                {
                    var child = new TreeNode { Name = line.Substring(6) };
                    parent.Children.Add(child);

                    _lineIndex++;
                    ParseChildren(lines, child);
                }
                else
                {
                    _lineIndex++;
                }
            }
        }
    }

    internal class Program
    {
        private static string[] ArrPreparator(string[] lines)
        {
            var result = new List<string>();
            for (int i = 0; i < lines.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(lines[i]))
                {
                    result.Add(lines[i]);
                }
            }
            return result.ToArray();
        }

        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string[] rawLines = File.ReadAllLines("tree.txt");
            string[] cleanLines = ArrPreparator(rawLines);

            TreeNode root = TreeBuilder.Build(cleanLines);

            Console.WriteLine(root.Name);
            PrintTree(root, "");

            Console.ReadLine();
        }

        private static void PrintTree(TreeNode node, string indent)
        {
            for (int i = 0; i < node.Children.Count; i++)
            {
                TreeNode child = node.Children[i];
                bool isLast = (i == node.Children.Count - 1);

                Console.Write(indent);
                Console.WriteLine((isLast ? "└─" : "├─") + child.Name);

                PrintTree(child, indent + (isLast ? "  " : "│ "));
            }
        }
    }
}
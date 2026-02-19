using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string path = "../../../input.txt";
        if (args.Length > 0)
        {
            path = args[0];
        }

        if (!File.Exists(path))
        {
            Console.WriteLine("File not found");
            return;
        }

        string[] lines = File.ReadAllLines(path);
        int safeCount = 0;

        foreach (var line in lines)
        {
            if (line.Trim().Length == 0)
                continue;

            string[] parts = line.Split(' ');
            int[] nums = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                nums[i] = int.Parse(parts[i]);
            }

            if (IsSafe(nums))
            {
                safeCount++;
            }
        }

        Console.WriteLine("Safe reports: " + safeCount);
    }

    static bool IsSafe(int[] levels)
    {
        if (levels.Length < 2)
            return true;

        int direction = 0; 

        for (int i = 1; i < levels.Length; i++)
        {
            int diff = levels[i] - levels[i - 1];

            if (diff == 0)
                return false;

            int abs = Math.Abs(diff);
            if (abs < 1 || abs > 3)
                return false;

            int currentDir = diff > 0 ? 1 : -1;

            if (direction == 0)
            {
                direction = currentDir; 
            }
            else if (currentDir != direction)
            {
                return false;
            }
        }

        return true;
    }
}

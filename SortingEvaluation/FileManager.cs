using System.Globalization;

namespace SortingAlgorithms;

public class FileManager
{
    public static Array LoadFile(string filePath, bool isNumber)
    {
        if (filePath is null) throw new ArgumentNullException(nameof(filePath));
        
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Soubor neexistuje.", filePath);
        
        if (isNumber)
        {
            int count = CountLines(filePath);
            var arr = new int[count];

            int idx = 0;
            foreach (var line in File.ReadLines(filePath))
            {
                if (idx >= count) break;
                
                var s = line.Trim();

                if (!int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int val))
                    throw new FormatException($"Neplatne cislo na radku {idx + 1}: '{line}'");

                arr[idx++] = val;
            }

            if (idx != count)
                Array.Resize(ref arr, idx);

            return arr;
        }
        else
        {
            int count = CountLines(filePath);
            var arr = new string[count];

            int idx = 0;
            foreach (var line in File.ReadLines(filePath))
            {
                if (idx >= count) break;
                arr[idx++] = line; 
            }

            if (idx != count)
                Array.Resize(ref arr, idx);

            return arr;
        }
    }
    
    private static int CountLines(string filePath)
    {
        int count = 0;
        foreach (var _ in File.ReadLines(filePath))
            count++;
        return count;
    }
}
public class RedixSort
{
    static int[] redixSort(int[] n)
    {
        int max = 0;
        for (int i = 0; i < n.Length; i++)
        {
            if (max < n[i])
            {
                max = n[i];
            }
        }
        int j = 1;
        int[] sort = new int[n.Length];
        sort = bucketSort(n, j);
        while (j < max.ToString().Length)
        {
            j++;
            sort = bucketSort(sort, j);
        }
        return sort;
    }
    static int[] bucketSort(int[] n, int number)
    {
        List<int>[] ints = new List<int>[10];
        for (int i = 0; i < ints.Length; i++)
        {
            ints[i] = new();
        }
        for (int j = 0; j < n.Length; j++)
        {
            string num = n[j].ToString();
            int x = 0;
            if (num.Length - number >= 0)
            {
                x = num[num.Length - number] - 48;/*1 * Convert.ToInt32(Math.Pow(10, number*/
            }
            ints[x].Add(n[j]);
            // switch (x)
            // {
            //     case 0:
            //         ints[0].Add(n[j]);// ints[0][ints[0][0]] = n[j];
            //         break;
            //     case 1:
            //         ints[1].Add(n[j]);
            //         break;
            //     case 2:
            //         ints[2].Add(n[j]);
            //         break;
            //     case 3:
            //         ints[3].Add(n[j]);
            //         break;
            //     case 4:
            //         ints[4].Add(n[j]);
            //         break;
            //     case 5:
            //         ints[5].Add(n[j]);
            //         break;
            //     case 6:
            //         ints[6].Add(n[j]);
            //         break;
            //     case 7:
            //         ints[7].Add(n[j]);
            //         break;
            //     case 8:
            //         ints[8].Add(n[j]);
            //         break;
            //     case 9:
            //         ints[9].Add(n[j]);
            //         break;
            // }
        }
        int[] innit = new int[n.Length];
        int init = 0;
        foreach (List<int> I in ints)
        {
            foreach (int i in I)
            {
                innit[init] = i;
                init++;
            }
        }
        return innit;
    }
    static void Main()
    {
        int[][] ints = new int[1][] { new int[] { 300000, 1000000000, 11, 12, 62, 03, 14, 65, 26, 06, 47, 68, 78, 28, 29 } };
        Console.WriteLine(redixSort(ints[0]));
    }
}
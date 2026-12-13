"""Run the actual Android evaluator without Android or third-party packages."""
from pathlib import Path
import subprocess
import tempfile

root = Path(__file__).resolve().parents[1]
source = (root / "ASCIIPoker.Android/MainActivity.cs").read_text(encoding="utf-8-sig")
start = source.index("        public static string EvaluateHand(string Hand)")
end = source.index("        public static int SetDifficulty()", start)
method = source[start:end]
program = """
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

static class Program
{
    static long HandValue;
    static List<string> MyHand = new();
    static List<string> ComputerHand = new();
""" + method + """
    static (long key, int category) Reference(int[] cards, bool flush)
    {
        var groups = cards.GroupBy(x => x)
            .OrderByDescending(g => g.Count()).ThenByDescending(g => g.Key).ToArray();
        var sorted = cards.OrderByDescending(x => x).ToArray();
        bool wheel = sorted.SequenceEqual(new[]{14,5,4,3,2});
        bool straight = groups.Length == 5 && (wheel || sorted[0] - sorted[4] == 4);
        int category;
        int[] ranks;
        if (straight && flush) { category = 8; ranks = new[]{wheel ? 5 : sorted[0]}; }
        else if (groups[0].Count() == 4) { category = 7; ranks = groups.Select(g => g.Key).ToArray(); }
        else if (groups[0].Count() == 3 && groups[1].Count() == 2) { category = 6; ranks = groups.Select(g => g.Key).ToArray(); }
        else if (flush) { category = 5; ranks = sorted; }
        else if (straight) { category = 4; ranks = new[]{wheel ? 5 : sorted[0]}; }
        else if (groups[0].Count() == 3) { category = 3; ranks = groups.Select(g => g.Key).ToArray(); }
        else if (groups[0].Count() == 2 && groups[1].Count() == 2) { category = 2; ranks = groups.Select(g => g.Key).ToArray(); }
        else if (groups[0].Count() == 2) { category = 1; ranks = groups.Select(g => g.Key).ToArray(); }
        else { category = 0; ranks = sorted; }
        long key = category;
        for (int i = 0; i < 5; i++) key = key * 15 + (i < ranks.Length ? ranks[i] : 0);
        return (key, category);
    }

    static List<string> MakeHand(int[] ranks, bool flush, int suitOffset)
    {
        const string symbols = "23456789TJQKA", suits = "CDHS";
        return ranks.Select((r, i) => $"{symbols[r-2]}{suits[(suitOffset + (flush ? 0 : i)) % 4]}").ToList();
    }

    static void Main()
    {
        var results = new List<(long key,long score,string hand,int category)>();
        int[] expected = {1277,2860,858,858,10,1277,156,156,10};
        for (int a=2;a<=14;a++)
        for (int b=a;b<=14;b++)
        for (int c=b;c<=14;c++)
        for (int d=c;d<=14;d++)
        for (int e=d;e<=14;e++)
        {
            if (a==e) continue; // five of a kind is impossible
            int[] ranks = {a,b,c,d,e};
            foreach (bool flush in new[]{false,true})
            {
                if (flush && ranks.Distinct().Count() != 5) continue;
                MyHand = MakeHand(ranks, flush, 0);
                string name = EvaluateHand("MyHand");
                long score = HandValue;
                var reference = Reference(ranks, flush);
                if (reference.category == 8 && a == 2 && e == 14 && d == 5 && name != "5 High Straight Flush")
                    throw new Exception("Wheel flush mislabelled: " + name);
                if (reference.category == 8 && a == 10 && e == 14 && name != "Royal Flush")
                    throw new Exception("Royal flush mislabelled: " + name);
                if (reference.category == 4 && a == 2 && e == 14 && d == 5 && name != "5 High Straight")
                    throw new Exception("Wheel mislabelled: " + name);
                string hand = string.Join(" ",MyHand);
                ComputerHand = MakeHand(ranks, flush, 1);
                ComputerHand.Reverse();
                string alternateName = EvaluateHand("ComputerHand");
                if (HandValue != score || alternateName != name)
                    throw new Exception("Order/suit invariance failed: " + hand);
                results.Add((reference.key, score, hand, reference.category));
            }
        }
        var ordered = results.OrderBy(x => x.key).ToArray();
        if (ordered.Length != 7462 || ordered.Select(x => x.key).Distinct().Count() != 7462)
            throw new Exception("Reference coverage is incorrect");
        for (int i=1;i<ordered.Length;i++)
            if (ordered[i].score <= ordered[i-1].score)
                throw new Exception($"Incorrect ranking: {ordered[i-1]} >= {ordered[i]}");
        for (int category=0;category<expected.Length;category++)
            if (ordered.Count(x=>x.category==category)!=expected[category])
                throw new Exception("Incorrect category coverage: " + category);
        Console.WriteLine("PASS: all 7,462 distinct five-card hand strengths; strict order, wheel/royal labels and suit/order invariance.");
    }
}
"""
with tempfile.TemporaryDirectory(prefix="asciipoker-ranks-") as tmp:
    folder = Path(tmp)
    (folder / "PokerRanking.csproj").write_text(
        '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType>'
        '<TargetFramework>net10.0</TargetFramework></PropertyGroup></Project>', encoding="utf-8")
    (folder / "Program.cs").write_text(program, encoding="utf-8")
    subprocess.run(["dotnet", "run", "--project", str(folder / "PokerRanking.csproj"), "-c", "Release"],
                   cwd=root, check=True)

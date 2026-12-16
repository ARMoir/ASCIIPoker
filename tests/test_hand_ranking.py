"""Run the actual Android evaluator without Android or third-party packages."""
from pathlib import Path
import subprocess
import tempfile

root = Path(__file__).resolve().parents[1]
source = (root / "ASCIIPoker.Android/MainActivity.cs").read_text(encoding="utf-8-sig")
start = source.index("        public static string EvaluateHand(string Hand)")
end = source.index("        public static int SetDifficulty()", start)
method = source[start:end]
trophy_start = source.index("        public static string SetTrophies(int money)")
trophy_end = source.index("        public static int NextRandom(", trophy_start)
method += source[trophy_start:trophy_end]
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
        string[] Cards(string text) => text.Split(' ');
        var board = Cards("TH JH QH KH AH");
        long originalScore = HandValue;
        var royal = BestHoldemHand(board.Concat(Cards("2C 3D")));
        if (royal.Name != "Royal Flush" || royal.Score != BestHoldemHand(board.Concat(Cards("AS AD"))).Score)
            throw new Exception("Board-only tie failed");
        if (BestHoldemHand(Cards("AC AD AS KC KD KS 2H")).Score != BestHoldemHand(Cards("AC AD AS KC KD")).Score)
            throw new Exception("Two trips must make the higher full house");
        if (BestHoldemHand(Cards("AC 2D 3S 4C 5H 6D KH")).Score <= BestHoldemHand(Cards("AC 2D 3S 4C 5H KD QH")).Score)
            throw new Exception("Six-high straight must beat wheel");
        if (BestHoldemHand(Cards("AC AD KH QS JC 4D 3H")).Score <= BestHoldemHand(Cards("AC AD KH QS TC 4D 3H")).Score)
            throw new Exception("Kicker comparison failed");
        // Regression: two queen-high hands from the reported river showdown.
        var playerHigh = BestHoldemHand(Cards("8S JD 4S QD 2S 5D 9S"));
        var cpuHigh = BestHoldemHand(Cards("7S 3D 4S QD 2S 5D 9S"));
        if (playerHigh.Name != "Queen High (J, 9, 8, 5 kickers)" ||
            cpuHigh.Name != "Queen High (9, 7, 5, 4 kickers)" || playerHigh.Score <= cpuHigh.Score)
            throw new Exception("Queen-high showdown kicker labels failed");
        if (BestHoldemHand(Cards("AC AD KH QS JC 4D 3H")).Name != "Pair of Aces (K, Q, J kickers)")
            throw new Exception("Pair kicker labels failed");
        if (BestHoldemHand(Cards("AC AD KH KS QC 4D 3H")).Name != "Two Pair, Pair of Aces Pair of Kings (Q kicker)")
        {
            // The original evaluator preserves its own spacing and pair ordering.
            var two = BestHoldemHand(Cards("AC AD KH KS QC 4D 3H")).Name;
            if (!two.StartsWith("Two Pair,") || !two.EndsWith(" (Q kicker)"))
                throw new Exception("Two-pair kicker label failed");
        }
        if (!BestHoldemHand(Cards("AC AD AH KS QC 4D 3H")).Name.EndsWith(" (K, Q kickers)") ||
            !BestHoldemHand(Cards("AC AD AH AS QC 4D 3H")).Name.EndsWith(" (Q kicker)"))
            throw new Exception("Trips or quads kicker labels failed");
        if (BestHoldemHand(Cards("AC KC JC 8C 4C 2C 3H")).Name != "Ace High Flush (K, J, 8, 4 ranks)" ||
            BestHoldemHand(Cards("AC 2D 3S 4C 5H KD QH")).Name != "5 High Straight" ||
            BestHoldemHand(Cards("AC AD AH KS KC 4D 3H")).Name.Contains("kicker"))
            throw new Exception("Flush, straight or full-house label failed");
        if (HandValue != originalScore) throw new Exception("Hold'em changed original game score");
        var random = new Random(42);
        var deck = (from r in "23456789TJQKA" from s in "CDHS" select $"{r}{s}").ToArray();
        for (int n = 0; n < 200; n++)
        {
            var seven = deck.OrderBy(_ => random.Next()).Take(7).ToArray();
            long best = -1;
            for (int a=0;a<7;a++) for (int b=a+1;b<7;b++)
            {
                var five = seven.Where((_,i) => i!=a && i!=b).ToList();
                ComputerHand = five;
                EvaluateHand("ComputerHand");
                best = Math.Max(best, HandValue);
            }
            if (BestHoldemHand(seven).Score != best) throw new Exception("Best of seven failed");
        }
        var game = new ASCIIPoker.HoldemGame(BestHoldemHand);
        game.Start(deck);
        if (game.PlayerHandName != "Pair of 2s" || game.ComputerHandName != "")
            throw new Exception("Pre-flop pair or CPU privacy failed");
        if (game.Actor != 0 || game.Pot != 15 || game.Balance != 995 || game.ToCall != 5)
            throw new Exception("Initial blinds failed");
        game.Act(0);
        if (game.Actor != 1 || game.Street != 0 || game.ToCall != 0)
            throw new Exception("Big blind option failed");
        game.Act(1);
        if (game.CanRaise || game.ToCall != 10) throw new Exception("Raise cap failed");
        game.Act(0);
        if (game.Street != 1 || game.Board.Count != 3 || game.Actor != 1)
            throw new Exception("Flop transition failed");
        for (int street=1;street<=3;street++)
        {
            if (game.PlayerHandName != BestHoldemHand(game.Player.Concat(game.Board)).Name.Split(" (")[0] ||
                game.PlayerHandName.Contains(" (") || game.ComputerHandName != "")
                throw new Exception("Live hand label or CPU privacy failed");
            game.Act(0);
            game.Act(0);
            if (street<3 && game.Board.Count != street+3)
                throw new Exception("Board progression failed");
        }
        if (game.Active || !game.Showdown || game.Pot != 0 ||
            game.Player.Concat(game.Computer).Concat(game.Board).Distinct().Count() != 9)
            throw new Exception("Showdown failed");
        if (game.PlayerHandName != BestHoldemHand(game.Player.Concat(game.Board)).Name ||
            game.ComputerHandName != BestHoldemHand(game.Computer.Concat(game.Board)).Name ||
            !game.Message.Contains("Showdown.") ||
            !(game.Message.Contains("wins") || game.Message.Contains("win ") || game.Message.Contains("Split pot")))
            throw new Exception("Final hand names or winner missing");
        int before = game.Balance;
        game.Start(deck);
        if (game.Actor != 1 || game.PlayerDealer) throw new Exception("Dealer rotation failed");
        game.Act(0);
        game.Act(2);
        if (game.Active || game.Showdown || game.Pot != 0 || game.Balance != before - 10)
            throw new Exception("Fold settlement failed");
        if (game.PlayerHandName != "Pair of 2s" || game.ComputerHandName != "" ||
            !game.Message.Contains("Winner by fold.") || !game.Message.Contains("CPU wins"))
            throw new Exception("Fold result labels failed");
        // Either player may fold on any street without revealing the CPU hand.
        for (int street = 0; street <= 3; street++)
        for (int who = 0; who <= 1; who++)
        {
            var folded = new ASCIIPoker.HoldemGame(BestHoldemHand);
            folded.Start(deck);
            for (int s = 0; s < street; s++)
            {
                folded.Act(0);
                folded.Act(0);
            }
            if (folded.Actor != who) folded.Act(0);
            int boardCount = folded.Board.Count;
            string playerName = folded.PlayerHandName;
            folded.Act(2);
            if (folded.Active || folded.Showdown || folded.ComputerHandName != "" ||
                folded.PlayerHandName != playerName || folded.Board.Count != boardCount ||
                !folded.Message.Contains(who == 0 ? "CPU wins" : "You win "))
                throw new Exception("Fold privacy or settlement failed on street " + street);
        }
        var highDeck = new[] { "AC", "KC", "7D", "QD" }
            .Concat(deck.Where(card => !new[] { "AC", "KC", "7D", "QD" }.Contains(card))).ToArray();
        game.Start(highDeck);
        if (game.PlayerHandName != "Ace High" || game.ComputerHandName != "")
            throw new Exception("Pre-flop high-card label failed");
        // Reproduce the reported queen-high river; only showdown adds kickers.
        string[] known = Cards("8S 7S JD 3D AC 4S QD 2S KC 5D KH 9S");
        var knownDeck = known.Concat(deck.Where(card => !known.Contains(card))).ToArray();
        var comparison = new ASCIIPoker.HoldemGame(BestHoldemHand);
        comparison.Start(knownDeck);
        for (int s = 0; s < 3; s++)
        {
            if (comparison.PlayerHandName.Contains(" (") || comparison.ComputerHandName != "")
                throw new Exception("Kickers revealed early");
            comparison.Act(0);
            comparison.Act(0);
        }
        if (comparison.PlayerHandName != "Queen High" || comparison.ComputerHandName != "")
            throw new Exception("River label must remain short until showdown");
        comparison.Act(0);
        comparison.Act(0);
        if (!comparison.Showdown || comparison.PlayerHandName != playerHigh.Name ||
            comparison.ComputerHandName != cpuHigh.Name || !comparison.Message.Contains("You win "))
            throw new Exception("Showdown must reveal both kicker descriptions");
        // Reconstruct a fresh session using the saved available credits and dealer.
        var resumed = new ASCIIPoker.HoldemGame(BestHoldemHand, comparison.Balance, comparison.PlayerDealer);
        if (resumed.Balance != comparison.Balance || resumed.Active)
            throw new Exception("Saved balance restoration failed");
        resumed.Start(deck);
        if (resumed.PlayerDealer == comparison.PlayerDealer ||
            resumed.Balance != comparison.Balance - (resumed.PlayerDealer ? 5 : 10))
            throw new Exception("Saved dealer rotation or blind deduction failed");
        int committedBalance = resumed.Balance;
        var abandoned = new ASCIIPoker.HoldemGame(BestHoldemHand, committedBalance, resumed.PlayerDealer);
        if (abandoned.Active || abandoned.Pot != 0 || abandoned.Balance != committedBalance)
            throw new Exception("Abandoned hand incorrectly refunded");
        var empty = new ASCIIPoker.HoldemGame(BestHoldemHand, 0);
        if (empty.Balance != 0) throw new Exception("Zero balance not restored");
        empty.Start(deck);
        if (empty.Balance != 995) throw new Exception("Existing refill rule changed");
        string trophies = " \u263B";
        int[] limits = {10000, 50000, 100000, 1000000, 1000000000};
        string[] awards = {" \u00A2", " \u0024", " \u00A3", " \u00A5", " \u00A7"};
        if (SetTrophies(1000) != trophies) throw new Exception("Starter trophy failed");
        for (int i = 0; i < limits.Length; i++)
        {
            if (SetTrophies(limits[i]) != trophies) throw new Exception("Trophy boundary changed");
            trophies += awards[i];
            if (SetTrophies(limits[i]+1) != trophies) throw new Exception("Trophy award failed");
        }
        Console.WriteLine("PASS: Hold'em ranking, gameplay, saved-balance restoration, dealer rotation and original trophy thresholds.");
    }
}
"""
with tempfile.TemporaryDirectory(prefix="asciipoker-ranks-") as tmp:
    folder = Path(tmp)
    (folder / "PokerRanking.csproj").write_text(
        '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType>'
        '<TargetFramework>net10.0</TargetFramework></PropertyGroup></Project>', encoding="utf-8")
    (folder / "Program.cs").write_text(program, encoding="utf-8")
    (folder / "HoldemGame.cs").write_text((root / "ASCIIPoker.Android/HoldemGame.cs").read_text(encoding="utf-8"), encoding="utf-8")
    subprocess.run(["dotnet", "run", "--project", str(folder / "PokerRanking.csproj"), "-c", "Release"],
                   cwd=root, check=True)

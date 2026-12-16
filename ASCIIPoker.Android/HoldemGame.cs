using System;
using System.Collections.Generic;
using System.Linq;

namespace ASCIIPoker
{
    // Heads-up fixed-limit Hold'em; independent play-credit balance.
    // One raise per street and enough starting credits to cover the cap.
    internal sealed class HoldemGame
    {
        internal const int MinimumStack = 120;
        private readonly Func<IEnumerable<string>, (long Score, string Name)> rank;
        private string[] deck;
        private int next, pending;
        private readonly int[] paid = new int[2];
        private bool playerDealer = false;

        internal int Balance { get; private set; } = 1000;
        internal int Pot { get; private set; }
        internal int Street { get; private set; }
        internal int Actor { get; private set; }
        internal bool Active { get; private set; }
        internal bool Showdown { get; private set; }
        internal bool PlayerDealer => playerDealer;
        internal string Message { get; private set; } = "Deal to begin.";
        internal List<string> Player { get; } = new();
        internal List<string> Computer { get; } = new();
        internal List<string> Board { get; } = new();
        internal int Stake => Street < 2 ? 10 : 20;
        internal int ToCall => Math.Max(paid[0], paid[1]) - paid[Actor];
        internal bool HasBet => Math.Max(paid[0], paid[1]) > 0;
        internal bool CanRaise => Active && Math.Max(paid[0], paid[1]) < 2 * Stake;
        internal string StreetName => new[] { "Pre-flop", "Flop", "Turn", "River" }[Street];

        internal string PlayerHandName => DescribeHand(Player);
        // A fold ends the hand without a showdown; keep the CPU cards private.
        internal string ComputerHandName => Showdown ? DescribeHand(Computer) : "";

        private string DescribeHand(List<string> hole)
        {
            if (hole.Count != 2) return "";
            if (Board.Count >= 3)
            {
                string description = rank(hole.Concat(Board)).Name;
                if (Showdown) return description;
                // Keep the live label short; reveal tie-break ranks at showdown.
                int suffix = description.IndexOf(" (", StringComparison.Ordinal);
                return suffix < 0 ? description : description.Substring(0, suffix);
            }

            // Pre-flop only has two cards: report a made pair or high card.
            const string ranks = "23456789TJQKA";
            string[] names = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "Jack", "Queen", "King", "Ace" };
            int first = ranks.IndexOf(hole[0][0]), second = ranks.IndexOf(hole[1][0]);
            string name = names[Math.Max(first, second)];
            return first == second ? "Pair of " + name + "s" : name + " High";
        }

        internal HoldemGame(Func<IEnumerable<string>, (long Score, string Name)> rank,
            int balance = 1000, bool previousPlayerDealer = false)
        {
            this.rank = rank;
            Balance = Math.Max(0, balance);
            playerDealer = previousPlayerDealer;
        }

        internal void Start(string[] shuffled)
        {
            if (Active) throw new InvalidOperationException("Hand already active.");
            if (shuffled.Length != 52 || shuffled.Distinct().Count() != 52)
                throw new ArgumentException("Expected a full deck.");
            if (Balance < MinimumStack) Balance = 1000;
            deck = shuffled;
            next = 0;
            Pot = Street = 0;
            paid[0] = paid[1] = 0;
            Player.Clear(); Computer.Clear(); Board.Clear();
            playerDealer = !playerDealer;
            int dealer = playerDealer ? 0 : 1;
            for (int i = 0; i < 2; i++)
            {
                (dealer == 0 ? Player : Computer).Add(deck[next++]);
                (dealer == 0 ? Computer : Player).Add(deck[next++]);
            }
            Active = true;
            Showdown = false;
            Pay(dealer, 5);
            Pay(1 - dealer, 10);
            Actor = dealer;
            pending = 2;
            Message = "Blinds posted: 5 / 10.";
        }

        private void Pay(int who, int amount)
        {
            if (who == 0) Balance -= amount;
            Pot += amount;
            paid[who] += amount;
        }

        // 0 = check/call, 1 = bet/raise, 2 = fold.
        internal void Act(int action)
        {
            if (!Active || action < 0 || action > 2 || (action == 1 && !CanRaise))
                throw new InvalidOperationException("Action is not available.");
            int who = Actor;
            string name = who == 0 ? "You" : "CPU";
            if (action == 2)
            {
                Finish(1 - who, false, name + " folded. Winner by fold.");
                return;
            }
            int call = ToCall;
            if (action == 1)
            {
                Pay(who, call + Stake);
                pending = 1;
                Message = name + (call > 0 || paid[1 - who] > 0 ? " raised." : " bet.");
            }
            else
            {
                Pay(who, call);
                pending--;
                Message = name + (call == 0 ? " checked." : " called.");
            }
            Actor = 1 - who;
            if (pending == 0) Advance();
        }

        private void Advance()
        {
            if (Street == 3)
            {
                var player = rank(Player.Concat(Board));
                var computer = rank(Computer.Concat(Board));
                int winner = player.Score == computer.Score ? -1 : player.Score > computer.Score ? 0 : 1;
                Finish(winner, true, "Showdown.");
                return;
            }
            Street++;
            next++; // burn before flop, turn and river
            int count = Street == 1 ? 3 : 1;
            for (int i = 0; i < count; i++) Board.Add(deck[next++]);
            paid[0] = paid[1] = 0;
            pending = 2;
            Actor = playerDealer ? 1 : 0;
            Message += "\n" + StreetName + ".";
        }

        private void Finish(int winner, bool reveal, string message)
        {
            int award = winner == 0 ? Pot : winner == -1 ? Pot / 2 : 0;
            Balance += award;
            Message = message + "\n" + (winner == 0 ? "You win " + Pot + "!" :
                winner == 1 ? "CPU wins " + Pot + "." : "Split pot: " + award + " each.");
            Pot = 0;
            Active = false;
            Showdown = reveal;
        }

        // The CPU sees only its own hole cards and the currently exposed board.
        internal void ComputerTurn(Random random)
        {
            if (!Active || Actor != 1) throw new InvalidOperationException();
            int strength;
            if (Street == 0)
            {
                const string ranks = "23456789TJQKA";
                int a = ranks.IndexOf(Computer[0][0]), b = ranks.IndexOf(Computer[1][0]);
                strength = a == b ? 3 : Math.Max(a, b) >= 10 ? 2 :
                    Computer[0][1] == Computer[1][1] ? 1 : 0;
            }
            else
            {
                long score = rank(Computer.Concat(Board)).Score;
                strength = (int)(score / 100000000000000000L);
            }
            int roll = random.Next(100);
            if (ToCall > 0 && roll < (strength == 0 ? 35 : strength <= 2 ? 12 : 2))
                Act(2);
            else if (CanRaise && roll >= 100 - Math.Min(80, 10 + strength * 8))
                Act(1);
            else
                Act(0);
        }
    }
}

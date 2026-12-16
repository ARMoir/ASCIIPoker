using Android.App;
using Android.Graphics;
using Android.OS;
using Android.Util;
using Android.Views;
using Android.Widget;
using System;
using System.Linq;
using System.Security.Cryptography;

namespace ASCIIPoker
{
    [Activity(Label = "Texas Hold'em", Exported = false, Theme = "@style/AppTheme",
        ConfigurationChanges = Android.Content.PM.ConfigChanges.Orientation | Android.Content.PM.ConfigChanges.ScreenSize)]
    public class HoldemActivity : Activity
    {
        private readonly HoldemGame game = new(MainActivity.BestHoldemHand);
        private TextView[] player, computer, board;
        private TextView header, status, footer;
        private Button deal, call, raise, fold;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.main);
            Window.SetFlags(WindowManagerFlags.KeepScreenOn, WindowManagerFlags.KeepScreenOn);
            ActionBar?.SetDisplayHomeAsUpEnabled(true);
            var root = FindViewById<LinearLayout>(Resource.Id.gameRoot);
            player = new[] { FindViewById<TextView>(Resource.Id.Card1), FindViewById<TextView>(Resource.Id.Card2) };
            computer = new[] { FindViewById<TextView>(Resource.Id.Card4), FindViewById<TextView>(Resource.Id.Card5) };
            board = new[] { FindViewById<TextView>(Resource.Id.CCard1), FindViewById<TextView>(Resource.Id.CCard2),
                FindViewById<TextView>(Resource.Id.CCard3), FindViewById<TextView>(Resource.Id.CCard4),
                FindViewById<TextView>(Resource.Id.CCard5) };
            header = FindViewById<TextView>(Resource.Id.Trophies);
            status = FindViewById<TextView>(Resource.Id.consoleView);
            footer = FindViewById<TextView>(Resource.Id.Bottomtext);
            deal = FindViewById<Button>(Resource.Id.Deal);
            call = FindViewById<Button>(Resource.Id.BetR1);
            raise = FindViewById<Button>(Resource.Id.Draw);
            fold = FindViewById<Button>(Resource.Id.Fold);
            FindViewById<Button>(Resource.Id.BetR2).Visibility = ViewStates.Gone;
            FindViewById<Spinner>(Resource.Id.BetSpinner).Visibility = ViewStates.Gone;
            var font = Typeface.CreateFromAsset(Assets, "PxPlus_TandyNew_225-2y.ttf");
            var allCards = player.Concat(computer).Concat(board)
                .Append(FindViewById<TextView>(Resource.Id.Card3)).ToArray();
            var messages = new[] { header, status, footer };
            var buttons = new[] { deal, call, raise, fold };
            var green = Color.ParseColor("#00fb00");
            var orange = Color.ParseColor("#fb7e00");
            foreach (var card in allCards)
            {
                card.Typeface = font;
                card.SetTextColor(green);
                card.Clickable = false;
            }
            foreach (var message in messages)
            {
                message.Typeface = font;
                message.SetTextColor(orange);
            }
            foreach (var button in buttons)
            {
                button.Typeface = font;
                button.SetTextColor(green);
            }
            void Fit()
            {
                int width = root.Width - root.PaddingLeft - root.PaddingRight;
                if (width <= 0) return;
                using var paint = new Paint { TextSize = 100f };
                paint.SetTypeface(font);
                float widest = new[] { " ╔════╗ ", " ║♥  ☻║ ", " ║☺  ♣║ ", " ║░ÆÞ░║ " }
                    .Max(line => paint.MeasureText(line));
                float density = Resources.DisplayMetrics.Density;
                float size = Math.Max(1f, (width / 5f - 4f * density) * 100f / widest);
                foreach (var card in allCards) card.SetTextSize(ComplexUnitType.Px, size * .92f);
                foreach (var message in messages) message.SetTextSize(ComplexUnitType.Px, size * .85f);
                foreach (var button in buttons) button.SetTextSize(ComplexUnitType.Px,
                    Math.Min(size * .8f, 18f * density));
            }
            root.LayoutChange += (sender, args) => Fit();
            root.Post(Fit);
            deal.Click += (sender, args) =>
            {
                var deck = Enumerable.Range(0, 52).Select(i => MainActivity.GetCard(i.ToString())).ToArray();
                for (int i = deck.Length - 1; i > 0; i--)
                {
                    int j = RandomNumberGenerator.GetInt32(i + 1);
                    (deck[i], deck[j]) = (deck[j], deck[i]);
                }
                game.Start(deck);
                Continue();
            };
            call.Click += (sender, args) => { game.Act(0); Continue(); };
            raise.Click += (sender, args) => { game.Act(1); Continue(); };
            fold.Click += (sender, args) => { game.Act(2); Continue(); };
            Render();
        }

        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            if (item.ItemId == Android.Resource.Id.Home)
            {
                Finish();
                return true;
            }
            return base.OnOptionsItemSelected(item);
        }

        private void Continue()
        {
            while (game.Active && game.Actor == 1) game.ComputerTurn(Random.Shared);
            Render();
        }

        // Same five-line Tandy card art and suit/face helpers as Draw.
        private static string Face(string card)
        {
            string suit = MainActivity.GetSuit(card), face = MainActivity.GetFace(card);
            string middle = card[0] == 'T' ? "10" : card;
            return "\n ╔════╗\n ║" + suit + "  " + face + "║\n ║ " + middle +
                " ║\n ║" + face + "  " + suit + "║\n ╚════╝";
        }

        private void Render()
        {
            header.Text = "YOU (" + game.Balance + ")    CPU" +
                (game.Player.Count == 0 ? "" : game.PlayerDealer ? "  [YOU D]" : "  [CPU D]");
            for (int i = 0; i < 2; i++)
            {
                player[i].Text = game.Player.Count > i ? Face(game.Player[i]) : MainActivity.CardBack;
                computer[i].Text = !game.Active && game.Computer.Count == 2 ? Face(game.Computer[i]) : MainActivity.CardBack;
            }
            for (int i = 0; i < 5; i++)
                board[i].Text = game.Board.Count > i ? Face(game.Board[i]) : MainActivity.CardBack;
            status.Text = "\n" + game.StreetName + " | Pot: " + game.Pot + "\nCommunity cards";
            footer.Text = "\n" + (game.Player.Count == 0 ? "" :
                "Your hand: " + game.PlayerHandName + "\n" +
                (game.Active ? "" : "CPU hand: " + game.ComputerHandName + "\n")) +
                game.Message + "\n" +
                (game.Active ? "Your action. Limit: " + game.Stake :
                 "Play credits only. 5/10 blinds; 10/20 limit.");
            deal.Text = game.Balance < HoldemGame.MinimumStack && !game.Active ? "Refill" : "Deal";
            call.Text = game.ToCall > 0 ? "Call " + game.ToCall : "Check";
            raise.Text = game.HasBet ? "Raise" : "Bet";
            fold.Text = "Fold";
            deal.Enabled = !game.Active;
            call.Enabled = fold.Enabled = game.Active && game.Actor == 0;
            raise.Enabled = call.Enabled && game.CanRaise;
        }
    }
}

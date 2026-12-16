using Android.App;
using Android.Graphics;
using Android.Media;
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
        private HoldemGame game;
        private TextView[] player, computer, board;
        private TextView header, status, footer, playerChip, computerChip;
        private const string DealerChip = "(D)";
        private Button deal, call, raise, fold;
        private MediaPlayer beep1, beep2, beep4;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.main);
            Window.SetFlags(WindowManagerFlags.KeepScreenOn, WindowManagerFlags.KeepScreenOn);
            ActionBar?.SetDisplayHomeAsUpEnabled(true);
            using (var prefs = GetSharedPreferences(PackageName + ".xamarinessentials", Android.Content.FileCreationMode.Private))
                MainActivity.Sound = prefs.GetBoolean("Sound", true);
            using (var prefs = GetSharedPreferences(PackageName + ".holdem", Android.Content.FileCreationMode.Private))
                game = new HoldemGame(MainActivity.BestHoldemHand,
                    prefs.GetInt("Balance", 1000), prefs.GetBoolean("PlayerDealer", false));
            beep1 = MediaPlayer.Create(this, Resource.Raw.pcbeeptandy1);
            beep2 = MediaPlayer.Create(this, Resource.Raw.pcbeeptandy2);
            beep4 = MediaPlayer.Create(this, Resource.Raw.pcbeeptandy4);
            var root = FindViewById<LinearLayout>(Resource.Id.gameRoot);
            player = new[] { FindViewById<TextView>(Resource.Id.Card1), FindViewById<TextView>(Resource.Id.Card2) };
            computer = new[] { FindViewById<TextView>(Resource.Id.Card4), FindViewById<TextView>(Resource.Id.Card5) };
            board = new[] { FindViewById<TextView>(Resource.Id.CCard1), FindViewById<TextView>(Resource.Id.CCard2),
                FindViewById<TextView>(Resource.Id.CCard3), FindViewById<TextView>(Resource.Id.CCard4),
                FindViewById<TextView>(Resource.Id.CCard5) };
            header = FindViewById<TextView>(Resource.Id.Trophies);
            status = FindViewById<TextView>(Resource.Id.consoleView);
            footer = FindViewById<TextView>(Resource.Id.Bottomtext);

            // Reuse the original card views in a compact three-row table.
            // Keep the gaps fixed so tall screens do not split the table.
            var scroll = FindViewById<ScrollView>(Resource.Id.scroll);
            scroll.FillViewport = true;
            var content = FindViewById<LinearLayout>(Resource.Id.linearLayout1);
            var playerRow = FindViewById<LinearLayout>(Resource.Id.MyCardBar);
            playerChip = FindViewById<TextView>(Resource.Id.Card3);
            playerRow.WeightSum = 5f;
            playerRow.SetGravity(GravityFlags.Center);
            var cpuRow = new LinearLayout(this) { Orientation = Android.Widget.Orientation.Horizontal, WeightSum = 5f };
            cpuRow.SetGravity(GravityFlags.Center);
            foreach (var card in computer)
            {
                playerRow.RemoveView(card);
                cpuRow.AddView(card, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f));
            }
            computerChip = new TextView(this);
            computerChip.SetIncludeFontPadding(false);
            cpuRow.AddView(computerChip, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1f));
            var cpuLabel = new TextView(this) { Text = "CPU" };
            cpuLabel.SetIncludeFontPadding(false);
            int insert = content.IndexOfChild(footer);
            var cpuLabelParams = new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
            cpuLabelParams.TopMargin = (int)(8 * Resources.DisplayMetrics.Density + .5f);
            content.AddView(cpuLabel, insert++, cpuLabelParams);
            content.AddView(cpuRow, insert, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
            foreach (var chip in new[] { playerChip, computerChip })
            {
                chip.Text = DealerChip;
                chip.Gravity = GravityFlags.Center;
                chip.SetIncludeFontPadding(false);
                chip.ContentDescription = "Dealer button";
                chip.Visibility = ViewStates.Invisible;
            }

            deal = FindViewById<Button>(Resource.Id.Deal);
            call = FindViewById<Button>(Resource.Id.BetR1);
            raise = FindViewById<Button>(Resource.Id.Draw);
            fold = FindViewById<Button>(Resource.Id.Fold);
            FindViewById<Button>(Resource.Id.BetR2).Visibility = ViewStates.Gone;
            FindViewById<Spinner>(Resource.Id.BetSpinner).Visibility = ViewStates.Gone;
            var font = Typeface.CreateFromAsset(Assets, "PxPlus_TandyNew_225-2y.ttf");
            var allCards = player.Concat(computer).Concat(board)
                .Append(playerChip).Append(computerChip).ToArray();
            var messages = new[] { header, status, footer, cpuLabel };
            var buttons = new[] { deal, call, raise, fold };
            var green = Color.ParseColor("#00fb00");
            var orange = Color.ParseColor("#fb7e00");
            foreach (var card in allCards)
            {
                card.Typeface = font;
                card.SetTextColor(green);
                card.Clickable = false;
            }
            playerChip.SetTextColor(orange);
            computerChip.SetTextColor(orange);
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
                // Keep the simple dealer marker prominent without exceeding its slot.
                float chipWidth = paint.MeasureText(DealerChip);
                float chipSize = Math.Min(size * 1.2f,
                    Math.Max(1f, (width / 5f - 4f * density) * 100f / chipWidth));
                playerChip.SetTextSize(ComplexUnitType.Px, chipSize);
                computerChip.SetTextSize(ComplexUnitType.Px, chipSize);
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
                Play(beep4);
                Continue();
            };
            call.Click += (sender, args) => Act(0);
            raise.Click += (sender, args) => Act(1);
            fold.Click += (sender, args) => Act(2);
            Render();
        }

        public override bool OnCreateOptionsMenu(IMenu menu)
        {
            MenuInflater.Inflate(Resource.Menu.top_menus, menu);
            menu.FindItem(Resource.Id.menu_holdem).SetTitle("5 Card Draw");
            return true;
        }

        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            if (item.ItemId == Android.Resource.Id.Home || item.ItemId == Resource.Id.menu_holdem)
            {
                Finish();
                return true;
            }
            if (item.ItemId == Resource.Id.menu_sound)
            {
                MainActivity.Sound = !MainActivity.Sound;
                using var prefs = GetSharedPreferences(PackageName + ".xamarinessentials", Android.Content.FileCreationMode.Private);
                prefs.Edit().PutBoolean("Sound", MainActivity.Sound).Apply();
                if (!MainActivity.Sound) StopSounds();
                Toast.MakeText(this, MainActivity.Sound ? "Sound: ON" : "Sound: OFF", ToastLength.Short).Show();
                return true;
            }
            if (item.ItemId == Resource.Id.menu_about)
            {
                var version = PackageManager.GetPackageInfo(PackageName, 0)?.VersionName ?? "";
                new AlertDialog.Builder(this).SetTitle("About ASCIIPoker")
                    .SetMessage(version + "\nCreated by Alex Moir\nAlex@Moir.pw\n\nASCII American Standard Code for Information Interchange.")
                    .SetPositiveButton("OK", (sender, args) => { }).Show();
                return true;
            }
            if (item.ItemId == Resource.Id.menu_exit)
            {
                FinishAffinity();
                return true;
            }
            return base.OnOptionsItemSelected(item);
        }

        private void Play(MediaPlayer sound)
        {
            if (!MainActivity.Sound || sound == null) return;
            StopSounds();
            sound.SeekTo(0);
            sound.Start();
        }

        private void StopSounds()
        {
            foreach (var sound in new[] { beep1, beep2, beep4 })
                if (sound != null && sound.IsPlaying) sound.Pause();
        }

        protected override void OnPause()
        {
            StopSounds();
            base.OnPause();
        }

        protected override void OnDestroy()
        {
            foreach (var sound in new[] { beep1, beep2, beep4 })
            {
                sound?.Release();
                sound?.Dispose();
            }
            base.OnDestroy();
        }

        private void Act(int action)
        {
            int street = game.Street;
            game.Act(action);
            Continue();
            Play(!game.Active && game.Showdown ? beep1 :
                !game.Active ? beep2 : game.Street != street ? beep4 : beep1);
        }

        private void Continue()
        {
            while (game.Active && game.Actor == 1) game.ComputerTurn(Random.Shared);
            SaveProgress();
            Render();
        }

        private void SaveProgress()
        {
            // Save the available credits, not the pot: abandoning a hand
            // forfeits the credits already committed, just like folding.
            using var prefs = GetSharedPreferences(PackageName + ".holdem", Android.Content.FileCreationMode.Private);
            if (!prefs.Edit().PutInt("Balance", game.Balance)
                .PutBoolean("PlayerDealer", game.PlayerDealer).Commit())
                Toast.MakeText(this, "Unable to save Hold'em balance.", ToastLength.Short).Show();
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
            header.Text = "YOU (" + game.Balance + ")  Trophies {" +
                MainActivity.SetTrophies(game.Balance) + " }";
            playerChip.Visibility = game.Player.Count == 2 && game.PlayerDealer
                ? ViewStates.Visible : ViewStates.Invisible;
            computerChip.Visibility = game.Player.Count == 2 && !game.PlayerDealer
                ? ViewStates.Visible : ViewStates.Invisible;
            for (int i = 0; i < 2; i++)
            {
                player[i].Text = game.Player.Count > i ? Face(game.Player[i]) : MainActivity.CardBack;
                computer[i].Text = game.Showdown ? Face(game.Computer[i]) : MainActivity.CardBack;
            }
            for (int i = 0; i < 5; i++)
                board[i].Text = game.Board.Count > i ? Face(game.Board[i]) : MainActivity.CardBack;
            status.Text = game.StreetName + " | Pot: " + game.Pot + "\nCommunity cards";
            footer.Text = "\n" + (game.Player.Count == 0 ? "" :
                "Your hand: " + game.PlayerHandName + "\n" +
                (game.Showdown ? "CPU hand: " + game.ComputerHandName + "\n" : "")) +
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

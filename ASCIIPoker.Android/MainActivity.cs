using Android.App;
using Android.Widget;
using Android.OS;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Android.Graphics;
using System.IO;
using Android.Views;
using Android.Media;
using System.Globalization;
using System.Security.Cryptography;
using Android.Content.Res;
using Android.Util;

namespace ASCIIPoker
{

    [Activity(Label = "ASCIIPoker", MainLauncher = true, Exported = true, Theme = "@style/AppTheme", ConfigurationChanges = Android.Content.PM.ConfigChanges.Orientation | Android.Content.PM.ConfigChanges.ScreenSize)]

    public class MainActivity : Activity
    {
        public static List<string> Used { get; set; } = new List<string>();
        public static List<string> MyHand { get; set; } = new List<string>();
        public static List<string> ComputerHand { get; set; } = new List<string>();
        public static long HandValue { get; set; } = 0;
        public static int Money { get; set; } = 0;
        public static int Difficulty { get; set; } = 0;
        public static int Bet { get; set; } = 0;
        public static string TopD { get; set; } = "";
        public static string MiddleD { get; set; } = "";
        public static string BottomD { get; set; } = "";
        public static string Top1D { get; set; } = "";
        public static string Middle1D { get; set; } = "";
        public static string Bottom1D { get; set; } = "";
        public static string Top2D { get; set; } = "";
        public static string Middle2D { get; set; } = "";
        public static string Bottom2D { get; set; } = "";
        public static string Top3D { get; set; } = "";
        public static string Middle3D { get; set; } = "";
        public static string Bottom3D { get; set; } = "";
        public static string Top4D { get; set; } = "";
        public static string Middle4D { get; set; } = "";
        public static string Bottom4D { get; set; } = "";
        public static string Top5D { get; set; } = "";
        public static string Middle5D { get; set; } = "";
        public static string Bottom5D { get; set; } = "";
        public static string MyDrawStringG { get; set; } = "";
        public static string DiffSettingStringG { get; set; } = "";
        public static string BetStringG { get; set; } = "";
        public static string CardBack { get; set; } = "";
        public static string V { get; set; } = "\u2551";
        public static string H { get; set; } = "\u2550";
        public static string TL { get; set; } = "\u2554";
        public static string TR { get; set; } = "\u2557";
        public static string BL { get; set; } = "\u255A";
        public static string BR { get; set; } = "\u255D";
        public static string S { get; set; } = "\u2591";
        public static string AP { get; set; } = "\u00C6\u00DE";
        public static string Numbers { get; set; } = "";
        public static bool NewGame { get; set; } = false;
        public static bool switch1B { get; set; } = false;
        public static bool switch2B { get; set; } = false;
        public static bool switch3B { get; set; } = false;
        public static bool switch4B { get; set; } = false;
        public static bool switch5B { get; set; } = false;
        public static bool Card1B { get; set; } = false;
        public static bool Card2B { get; set; } = false;
        public static bool Card3B { get; set; } = false;
        public static bool Card4B { get; set; } = false;
        public static bool Card5B { get; set; } = false;
        public static bool Sound { get; set; } = false;


        private void SaveSound()
        {
            using var prefs = GetSharedPreferences(PackageName + ".xamarinessentials", Android.Content.FileCreationMode.Private);
            prefs.Edit().PutBoolean("Sound", Sound).Apply();
        }

        public override bool OnCreateOptionsMenu(IMenu menu)
        {
            MenuInflater.Inflate(Resource.Menu.top_menus, menu);
            
            return base.OnCreateOptionsMenu(menu);
        }

        public override bool OnOptionsItemSelected(IMenuItem item)
        {
   
            string MenuItem = item.TitleFormatted?.ToString() ?? "";

            if (item.ItemId == Resource.Id.menu_holdem)
            {
                StartActivity(typeof(HoldemActivity));
                return true;
            }

            if (MenuItem == "About")
            {
                var Version = PackageManager.GetPackageInfo(PackageName, 0)?.VersionName ?? "";
                Android.App.AlertDialog.Builder builder = new Android.App.AlertDialog.Builder(this);
                builder.SetTitle("About ASCIIPoker");
                builder.SetMessage(Version + (Char)10 + "Created by Alex Moir" + (Char)10 + "Alex@Moir.pw" + (Char)10 + (Char)10 + "ASCII American Standard Code for Information Interchange.");
                Android.App.AlertDialog dialog = builder.Create();
                dialog.Show();
            }

            if (MenuItem == "Exit")
            {
                Finish();    
            }

            if (MenuItem == "Sound")
            {
                if (Sound == false)
                {
                    Sound = true;
                    SaveSound();
                    Toast.MakeText(this, "Sound: ON", ToastLength.Short).Show();
                }
                else
                {
                    Sound = false;
                    SaveSound();
                    Toast.MakeText(this, "Sound: OFF", ToastLength.Short).Show();
                }
            }

            if (MenuItem == "Reset")
            {
                Money = 0;
            }

            return MenuItem == "About" || MenuItem == "Exit" || MenuItem == "Sound" || MenuItem == "Reset" || base.OnOptionsItemSelected(item);
        }

        protected override void OnCreate(Bundle savedInstanceState)
        {

            //Create Set View
            base.OnCreate(savedInstanceState);
            this.Window.SetFlags(WindowManagerFlags.KeepScreenOn, WindowManagerFlags.KeepScreenOn);
            SetContentView(Resource.Layout.main);

            TextView consoleView = FindViewById<TextView>(Resource.Id.consoleView);
            TextView Trophies = FindViewById<TextView>(Resource.Id.Trophies);
            TextView Card1 = FindViewById<TextView>(Resource.Id.Card1);
            TextView Card2 = FindViewById<TextView>(Resource.Id.Card2);
            TextView Card3 = FindViewById<TextView>(Resource.Id.Card3);
            TextView Card4 = FindViewById<TextView>(Resource.Id.Card4);
            TextView Card5 = FindViewById<TextView>(Resource.Id.Card5);
            TextView CCard1 = FindViewById<TextView>(Resource.Id.CCard1);
            TextView CCard2 = FindViewById<TextView>(Resource.Id.CCard2);
            TextView CCard3 = FindViewById<TextView>(Resource.Id.CCard3);
            TextView CCard4 = FindViewById<TextView>(Resource.Id.CCard4);
            TextView CCard5 = FindViewById<TextView>(Resource.Id.CCard5);
            TextView Bottomtext = FindViewById< TextView > (Resource.Id.Bottomtext);
            Button Deal = FindViewById<Button>(Resource.Id.Deal);
            Button BetR1 = FindViewById<Button>(Resource.Id.BetR1);
            Button Draw = FindViewById<Button>(Resource.Id.Draw);
            Button BetR2 = FindViewById<Button>(Resource.Id.BetR2);
            Button Fold = FindViewById<Button>(Resource.Id.Fold);
            Spinner BetSpinner = FindViewById<Spinner>(Resource.Id.BetSpinner);
            LinearLayout MyCardBar = FindViewById<LinearLayout>(Resource.Id.MyCardBar);
            LinearLayout CompCardBar = FindViewById<LinearLayout>(Resource.Id.CompCardBar);
            LinearLayout ButtonTool = FindViewById<LinearLayout>(Resource.Id.toolbar1);
            LinearLayout Layout = FindViewById<LinearLayout>(Resource.Id.linearLayout1);

            //Set Sound
            MediaPlayer Beep1;
            Beep1 = MediaPlayer.Create(this, Resource.Raw.pcbeeptandy1);
            MediaPlayer Beep2;
            Beep2 = MediaPlayer.Create(this, Resource.Raw.pcbeeptandy2);
            MediaPlayer Beep3;
            Beep3 = MediaPlayer.Create(this, Resource.Raw.pcbeeptandy3);
            MediaPlayer Beep4;
            Beep4 = MediaPlayer.Create(this, Resource.Raw.pcbeeptandy4);

            //Set Font
            Android.Graphics.Typeface Font = Android.Graphics.Typeface.CreateFromAsset(Assets, "PxPlus_TandyNew_225-2y.ttf");
            Android.Graphics.Color cGreen = Color.ParseColor("#00fb00");
            Android.Graphics.Color cOrange = Color.ParseColor("#fb7e00");
            Android.Graphics.Color cGray = Color.ParseColor("#bfbfbf");
            CultureInfo US = new CultureInfo("en-US");
            Layout.SetBackgroundColor(Android.Graphics.Color.Black);
            consoleView.SetTextColor(cGreen);
            Trophies.SetTextColor(cOrange);
            Card1.SetTextColor(cGreen);
            Card2.SetTextColor(cGreen);
            Card3.SetTextColor(cGreen);
            Card4.SetTextColor(cGreen);
            Card5.SetTextColor(cGreen);
            CCard1.SetTextColor(cGreen);
            CCard2.SetTextColor(cGreen);
            CCard3.SetTextColor(cGreen);
            CCard4.SetTextColor(cGreen);
            CCard5.SetTextColor(cGreen);
            Bottomtext.SetTextColor(cOrange);
            Deal.SetTextColor(cGreen);
            BetR1.SetTextColor(cOrange);
            Draw.SetTextColor(cOrange);
            BetR2.SetTextColor(cOrange);
            Fold.SetTextColor(cOrange);
            consoleView.Typeface = Font;
            Trophies.Typeface = Font;
            Card1.Typeface = Font;
            Card2.Typeface = Font;
            Card3.Typeface = Font;
            Card4.Typeface = Font;
            Card5.Typeface = Font;
            CCard1.Typeface = Font;
            CCard2.Typeface = Font;
            CCard3.Typeface = Font;
            CCard4.Typeface = Font;
            CCard5.Typeface = Font;
            Bottomtext.Typeface = Font;
            Deal.Typeface = Font;
            BetR1.Typeface = Font;
            Draw.Typeface = Font;
            BetR2.Typeface = Font;
            Fold.Typeface = Font;

            // Fit the original monospace graphics to the measured content area,
            // not the physical display (which includes system and action bars).
            var root = FindViewById<LinearLayout>(Resource.Id.gameRoot);
            var cards = new TextView[] { Card1, Card2, Card3, Card4, Card5,
                CCard1, CCard2, CCard3, CCard4, CCard5 };
            var buttons = new Button[] { Deal, BetR1, Draw, BetR2, Fold };
            var messages = new TextView[] { Trophies, consoleView, Bottomtext };
            int lastWidth = 0, lastHeight = 0;
            void FitGame()
            {
                int width = root.Width - root.PaddingLeft - root.PaddingRight;
                int height = root.Height - root.PaddingTop - root.PaddingBottom;
                if (width <= 0 || height <= 0 || (width == lastWidth && height == lastHeight))
                    return;
                lastWidth = width;
                lastHeight = height;
                float density = Resources.DisplayMetrics.Density;
                using var paint = new Paint { TextSize = 100f };
                paint.SetTypeface(Font);
                // Fit actual face and back lines, including suit/face glyphs.
                // Keep the original text art; reserve room for glyph overhang.
                string[] samples =
                {
                    " " + TL + H + H + H + H + TR + " ",
                    " " + V + S + S + S + S + V + " ",
                    " " + V + S + AP + S + V + " ",
                    " " + V + " 10 " + V + " ",
                    " " + V + " KS " + V + " ",
                    " " + V + "♣  ☺" + V + " ",
                    " " + V + "♦  ☻" + V + " ",
                    " " + V + "♥  ☻" + V + " ",
                    " " + V + "♠  ☺" + V + " ",
                    " " + V + "☺  ♣" + V + " ",
                    " " + V + "☻  ♦" + V + " ",
                    " " + BL + H + H + H + H + BR + " "
                };
                float widest = samples.Max(line => paint.MeasureText(line));
                float widthSize = Math.Max(1f, width / 5f - 6f * density) * 100f / widest;
                float originalWidthSize = (width / 5f - 2f * density) * 100f /
                    paint.MeasureText(" ╔════╗ ");
                // The original game uses up to six lines per hand and
                // several message lines. Leave room for the fixed controls.
                float lineHeight = paint.FontSpacing / 100f;
                float heightSize = Math.Max(12f * density, height - 112f * density) /
                    (25f * lineHeight);
                // Small/landscape windows can scroll the play area rather
                // than shrinking the cards to unreadable sizes.
                float size = Math.Max(1f, Math.Min(widthSize,
                    Math.Max(14f * density, heightSize)));
                foreach (var card in cards)
                    card.SetTextSize(ComplexUnitType.Px, Math.Max(1f, size * 0.92f));
                // Do not shrink the rest of the interface just to fit cards.
                float uiSize = Math.Max(1f, Math.Min(originalWidthSize,
                    Math.Max(14f * density, heightSize)));
                foreach (var message in messages)
                    message.SetTextSize(ComplexUnitType.Px, uiSize * 0.85f);
                foreach (var button in buttons)
                    button.SetTextSize(ComplexUnitType.Px, Math.Min(uiSize * 0.80f, 18f * density));
                BetSpinner.SetMinimumHeight((int)(48 * density));
            }
            root.LayoutChange += (sender, args) => FitGame();
            root.Post(FitGame);

            // The welcome screen uses the computer's first slot for a
            // full-width balance message. Restore five equal slots on Deal.
            void SetWelcomeRow(bool welcome)
            {
                CCard1.LayoutParameters = new LinearLayout.LayoutParams(0,
                    ViewGroup.LayoutParams.WrapContent, 1f);
                foreach (var card in new[] { CCard2, CCard3, CCard4, CCard5 })
                    card.Visibility = welcome ? ViewStates.Gone : ViewStates.Visible;
            }


            try
            {

                //Reset
                TopD = "";
                MiddleD = "";
                BottomD = "";
                Top1D = "";
                Middle1D = "";
                Bottom1D = "";
                Top2D = "";
                Middle2D = "";
                Bottom2D = "";
                Top3D = "";
                Middle3D = "";
                Bottom3D = "";
                Top4D = "";
                Middle4D = "";
                Bottom4D = "";
                Top5D = "";
                Middle5D = "";
                Bottom5D = "";
                MyDrawStringG = "";
                DiffSettingStringG = "";
                BetStringG = "";

                //Money
                string path = Application.Context.FilesDir.Path;
                var filePath = System.IO.Path.Combine(path, "money.txt");
                if (File.Exists(filePath))
                {
                    Money = Convert.ToInt32(System.IO.File.ReadAllText(filePath));
                }
                else
                {
                    Money = 1000;
                }

                if (Money <= 0)
                {
                    Money = 1000;
                }

                //Preferences
                // Balance is persisted in the existing money.txt file.
                Sound = GetSharedPreferences(PackageName + ".xamarinessentials", Android.Content.FileCreationMode.Private).GetBoolean("Sound", true);

                //Get Username
                string Username = "Your";

                //Button Status
                Deal.Enabled = true;
                BetR1.Enabled = false;
                Draw.Enabled = false;
                BetR2.Enabled = false;
                Fold.Enabled = false;

                //Draw CardBack
                StringBuilder Back = new StringBuilder();
                Back.Append((Char)10 + " " + TL + H + H + H + H + TR + "");
                Back.Append((Char)10 + " " + V + S + S + S + S + V + "");
                Back.Append((Char)10 + " " + V + S + AP + S + V + "");
                Back.Append((Char)10 + " " + V + S + S + S + S + V + "");
                Back.Append((Char)10 + " " + BL + H + H + H + H + BR + "");
                CardBack = Back.ToString();

                //Start:
                NewGame = true;
                Trophies.Text = "";
                Trophies.Append((Char)10 + "Choose Difficulty");

                Card1.Text = CardBack;
                Card2.Text = CardBack;
                Card3.Text = CardBack;
                Card4.Text = CardBack;
                Card5.Text = CardBack;
                CCard1.Text = "";
                CCard2.Text = "";
                CCard3.Text = "";
                CCard4.Text = "";
                CCard5.Text = "";

                //consoleView.Append((Char)10 + "");
                consoleView.Append((Char)10 + "   Welcome to ASCIIPoker");
                consoleView.Append((Char)10 + "");
                consoleView.Append((Char)10 + "   5 Card Draw");
                consoleView.Append((Char)10 + "");
                SetWelcomeRow(true);
                CCard1.Append((Char)10 + " " + Username + " Trophies {" + SetTrophies() + " }");
                CCard1.Append((Char)10 + "");
                CCard1.Append((Char)10 + " Your Money " + Money.ToString("C", US));
                
                Bottomtext.Text = "";
                Bottomtext.Append((Char)10 + "*DEAL--Initial cards are distributed.");
                Bottomtext.Append((Char)10 + "*BET1--Open pot with pre draw bets.");
                Bottomtext.Append((Char)10 + "*DRAW--Select cards to discard.");
                Bottomtext.Append((Char)10 + "*BET2--Final betting round.");
                Bottomtext.Append((Char)10 + "*FOLD--You may fold at anytime.");

                List<string> Diff = new List<string>();
                Diff.Add("1");
                Diff.Add("2");
                Diff.Add("3");
                Diff.Add("4");
                Diff.Add("5");
                ArrayAdapter Diffset = new ArrayAdapter(this, Resource.Layout.spinner_item, Diff);
                BetSpinner.Adapter = Diffset;

                Fold.Click += delegate
                {

                    Bottomtext.Append((Char)10 + "You Fold");

                    // Button Status
                    Deal.Enabled = true;
                    BetR1.Enabled = false;
                    Draw.Enabled = false;
                    BetR2.Enabled = false;
                    Fold.Enabled = false;
                    Deal.SetTextColor(cGreen);
                    BetR1.SetTextColor(cOrange);
                    Draw.SetTextColor(cOrange);
                    BetR2.SetTextColor(cOrange);
                    Fold.SetTextColor(cOrange);

                    //Money
                    Money = Money - Bet;
                    System.IO.File.WriteAllText(filePath, Money.ToString());
                    if (Money < 5)
                    {

                        OnCreate(savedInstanceState);
                    }

                    //Sound
                    if (Sound == true)
                    {
                        Beep2.Start();
                    }

                    //Draw Card Backs
                    Card1.Text = CardBack;
                    Card1.Append(" ");
                    Card2.Text = CardBack;
                    Card2.Append(" ");
                    Card3.Text = CardBack;
                    Card3.Append(" ");
                    Card4.Text = CardBack;
                    Card4.Append(" ");
                    Card5.Text = CardBack;
                    Card5.Append(" ");

                    Card1.Enabled = false;
                    Card2.Enabled = false;
                    Card3.Enabled = false;
                    Card4.Enabled = false;
                    Card5.Enabled = false;

                    //Reset
                    TopD = "";
                    MiddleD = "";
                    BottomD = "";
                    Top1D = "";
                    Middle1D = "";
                    Bottom1D = "";
                    Top2D = "";
                    Middle2D = "";
                    Bottom2D = "";
                    Top3D = "";
                    Middle3D = "";
                    Bottom3D = "";
                    Top4D = "";
                    Middle4D = "";
                    Bottom4D = "";
                    Top5D = "";
                    Middle5D = "";
                    Bottom5D = "";
                    MyDrawStringG = "";
                    DiffSettingStringG = "";
                    BetStringG = "";
                };


                //Deal Button
                string NumberString;
                Deal.Click += delegate
                {
                    SetWelcomeRow(false);

                    //Beep
                    if (Sound == true)
                    {
                        Beep4.Start();
                    }

                    //Set Dificulty
                    NumberString = "";
                    NumberString = BetSpinner.SelectedItem.ToString();

                    if (Card1B == true)
                    { NumberString = "1"; }
                    if (Card2B == true)
                    { NumberString = "2"; }
                    if (Card3B == true)
                    { NumberString = "3"; }
                    if (Card4B == true)
                    { NumberString = "4"; }
                    if (Card5B == true)
                    { NumberString = "5"; }

                    if (NewGame == true)
                    {
                        DiffSettingStringG = NumberString;
                        Difficulty = SetDifficulty();
                        NewGame = false;
                    }

                    //Reset Selected Cards
                    Card1.SetTextColor(cGreen);
                    Card1B = false;
                    Card2.SetTextColor(cGreen);
                    Card2B = false;
                    Card3.SetTextColor(cGreen);
                    Card3B = false;
                    Card4.SetTextColor(cGreen);
                    Card4B = false;
                    Card5.SetTextColor(cGreen);
                    Card5B = false;

                    //Button Status
                    Deal.Enabled = false;
                    BetR1.Enabled = true;
                    Draw.Enabled = false;
                    BetR2.Enabled = false;
                    Fold.Enabled = true;
                    Deal.SetTextColor(cOrange);
                    BetR1.SetTextColor(cGreen);
                    Draw.SetTextColor(cOrange);
                    BetR2.SetTextColor(cOrange);
                    Fold.SetTextColor(cGreen);
                    Card1.Enabled = false;
                    Card2.Enabled = false;
                    Card3.Enabled = false;
                    Card4.Enabled = false;
                    Card5.Enabled = false;

                    //Shuffle
                    Used.Clear();
                    MyHand.Clear();
                    ComputerHand.Clear();
                    bool Hand = true;
                    consoleView.Text = "";
                    Bet = 5;

                    //Deal Cards
                    for (int i = 0; Used.Count < 10; i++)
                    {
                        string RndCard = Convert.ToString(NextRandom(0,52));
                        string Card = GetCard(RndCard);
                        bool Check = UsedCard(Card);

                        if (Check == false)
                        {

                            if (Hand == true)
                            {
                                MyHand.Add(Card);
                                Hand = false;
                            }
                            else
                            {
                                ComputerHand.Add(Card);
                                Hand = true;
                            }
                        }
                    }

                    //Display first Hand
                    Trophies.Text = "";
                    Trophies.Append((Char)10 + Username + " Trophies {" + SetTrophies() + " } Difficulty " + Difficulty );
                    bool DrawMyHand = DisplayHand("MyHand");

                    //Display Cards
                    Card1.Text = "";
                    Card1.Append((Char)10 + " " + TL + H + H + H + H + TR + "");
                    Card1.Append((Char)10 + " " + Top1D.ToString() + "");
                    Card1.Append((Char)10 + " " + Middle1D.ToString() + "");
                    Card1.Append((Char)10 + " " + Bottom1D.ToString() + "");
                    Card1.Append((Char)10 + " " + BL + H + H + H + H + BR + "");

                    Card2.Text = "";
                    Card2.Append((Char)10 + " " + TL + H + H + H + H + TR + "");
                    Card2.Append((Char)10 + " " + Top2D.ToString() + "");
                    Card2.Append((Char)10 + " " + Middle2D.ToString() + "");
                    Card2.Append((Char)10 + " " + Bottom2D.ToString() + "");
                    Card2.Append((Char)10 + " " + BL + H + H + H + H + BR + "");

                    Card3.Text = "";
                    Card3.Append((Char)10 + " " + TL + H + H + H + H + TR + "");
                    Card3.Append((Char)10 + " " + Top3D.ToString() + "");
                    Card3.Append((Char)10 + " " + Middle3D.ToString() + "");
                    Card3.Append((Char)10 + " " + Bottom3D.ToString() + "");
                    Card3.Append((Char)10 + " " + BL + H + H + H + H + BR + "");

                    Card4.Text = "";
                    Card4.Append((Char)10 + " " + TL + H + H + H + H + TR + "");
                    Card4.Append((Char)10 + " " + Top4D.ToString() + "");
                    Card4.Append((Char)10 + " " + Middle4D.ToString() + "");
                    Card4.Append((Char)10 + " " + Bottom4D.ToString() + "");
                    Card4.Append((Char)10 + " " + BL + H + H + H + H + BR + "");

                    Card5.Text = "";
                    Card5.Append((Char)10 + " " + TL + H + H + H + H + TR + "");
                    Card5.Append((Char)10 + " " + Top5D.ToString() + "");
                    Card5.Append((Char)10 + " " + Middle5D.ToString() + "");
                    Card5.Append((Char)10 + " " + Bottom5D.ToString() + "");
                    Card5.Append((Char)10 + " " + BL + H + H + H + H + BR + "");

                    string MyFirstHandName = EvaluateHand("MyHand");
                    consoleView.Append((Char)10 + MyFirstHandName);

                    //Display Hidden Cards
                    consoleView.Append((Char)10 + "");
                    consoleView.Append((Char)10 + "");
                    consoleView.Append((Char)10 + "Computer's Hand");
                    CCard1.Text = CardBack;
                    CCard2.Text = CardBack;
                    CCard3.Text = CardBack;
                    CCard4.Text = CardBack;
                    CCard5.Text = CardBack;

                    //Bet?
                    double Five = 0;
                    double Twenty = 0;
                    double Fifty = 0;
                    double Eighty = 0;
                    double Ninty = 0;

                    Five = (Math.Round((Money * 0.05) / 5) * 5);
                    Twenty = (Math.Round((Money * 0.2) / 5) * 5);
                    Fifty = (Math.Round((Money * 0.5) / 5) * 5);
                    Eighty = (Math.Round((Money * 0.8) / 5) * 5);
                    Ninty = (Math.Round((Money * 0.9) / 5) * 5);

                    List <string> BetS = new List<string>();
                    if (Five > 5)
                    {
                        BetS.Add(Five.ToString("C", US));
                    }
                    if (Twenty > 5)
                    {
                        BetS.Add(Twenty.ToString("C", US));
                    }
                    if (Fifty > 5)
                    {
                        BetS.Add(Fifty.ToString("C", US));
                    }
                    if (Eighty > 5)
                    {
                        BetS.Add(Eighty.ToString("C", US));
                    }
                    if (Ninty > 5)
                    {
                        BetS.Add(Ninty.ToString("C", US));
                    }
                    else
                    {
                        BetS.Add(Money.ToString("C", US));
                    }
                   ArrayAdapter adapter = new ArrayAdapter(this, Resource.Layout.spinner_item, BetS);
                   BetSpinner.Adapter = adapter;

                    Bottomtext.Text = "";
                    Bottomtext.Append((Char)10 + "Your Money " + Money.ToString("C", US));
                    Bottomtext.Append((Char)10 + "Bet? ");
                };

                //First Round Bets
                BetR1.Click += delegate
                {

                    //reset
                    Bet = 0;
                    BetStringG = "0";

                    NumberString = "";
                    if (string.IsNullOrEmpty(Numbers))
                    {

                        Bet = int.Parse(BetSpinner.SelectedItem.ToString(), NumberStyles.Currency);

                        NumberString = Convert.ToString(Bet);
                    }
                    else
                    {
                        NumberString = Convert.ToString(Numbers);
                    }

                    BetStringG = NumberString;
                    Bet = SetBetting();
                    Bottomtext.Append(Bet.ToString("C", US));

                    //Fold?
                    double PFold = (Convert.ToDouble(Bet) / Convert.ToDouble(Money) * 100);
                    PFold = Math.Round(PFold);
                    PFold = (PFold * .5) + (Difficulty * Difficulty);
                    int Chance = NextRandom(1, 101);

                    if (Chance <= PFold)
                    {
                        Bottomtext.Append((Char)10 + "Computer Folds");

                        // Button Status
                        Deal.Enabled = true;
                        BetR1.Enabled = false;
                        Draw.Enabled = false;
                        BetR2.Enabled = false;
                        Fold.Enabled = false;
                        Deal.SetTextColor(cGreen);
                        BetR1.SetTextColor(cOrange);
                        Draw.SetTextColor(cOrange);
                        BetR2.SetTextColor(cOrange);
                        Fold.SetTextColor(cOrange);

                        //Draw Card Backs
                        Card1.Text = CardBack;
                        Card1.Append(" ");
                        Card2.Text = CardBack;
                        Card2.Append(" ");
                        Card3.Text = CardBack;
                        Card3.Append(" ");
                        Card4.Text = CardBack;
                        Card4.Append(" ");
                        Card5.Text = CardBack;
                        Card5.Append(" ");

                        //Money
                        Money = Money + 5;
                        System.IO.File.WriteAllText(filePath, Money.ToString());
                        if (Money < 5)
                        {

                            OnCreate(savedInstanceState);
                        }

                        //Beep
                        if (Sound == true)
                        {
                            Beep1.Start();
                        }

                        //Reset
                        TopD = "";
                        MiddleD = "";
                        BottomD = "";
                        Top1D = "";
                        Middle1D = "";
                        Bottom1D = "";
                        Top2D = "";
                        Middle2D = "";
                        Bottom2D = "";
                        Top3D = "";
                        Middle3D = "";
                        Bottom3D = "";
                        Top4D = "";
                        Middle4D = "";
                        Bottom4D = "";
                        Top5D = "";
                        Middle5D = "";
                        Bottom5D = "";
                        MyDrawStringG = "";
                        DiffSettingStringG = "";
                        BetStringG = "";
                    }
                    else
                    {
                        //Beep
                        if (Sound == true)
                        {
                            Beep4.Start();
                        }

                        //Button Status
                        Deal.Enabled = false;
                        BetR1.Enabled = false;
                        Draw.Enabled = true;
                        BetR2.Enabled = false;
                        BetSpinner.Enabled = false;
                        Deal.SetTextColor(cOrange);
                        BetR1.SetTextColor(cOrange);
                        Draw.SetTextColor(cGreen);
                        BetR2.SetTextColor(cOrange);
                        Card1.Enabled = true;
                        Card2.Enabled = true;
                        Card3.Enabled = true;
                        Card4.Enabled = true;
                        Card5.Enabled = true;

                    }
                };

                //Draw cards
                Draw.Click += delegate
                {
                    //Beep
                    if (Sound == true)
                    {
                        Beep4.Start();
                    }

                    NumberString = "";

                    if (string.IsNullOrEmpty(Numbers))
                    {

                        if (Card1B == true)
                        { NumberString = NumberString + "1"; }
                        if (Card2B == true)
                        { NumberString = NumberString + "2"; }
                        if (Card3B == true)
                        { NumberString = NumberString + "3"; }
                        if (Card4B == true)
                        { NumberString = NumberString + "4"; }
                        if (Card5B == true)
                        { NumberString = NumberString + "5"; }
                    }
                    else
                    {
                        NumberString = Convert.ToString(Numbers);
                        consoleView.Append(MyDrawStringG);
                    }

                    MyDrawStringG = NumberString;
                    consoleView.Append(MyDrawStringG);
                    SetTrades();

                    //Button Status
                    Deal.Enabled = false;
                    BetR1.Enabled = false;
                    Draw.Enabled = false;
                    BetR2.Enabled = true;
                    BetSpinner.Enabled = true;
                    Deal.SetTextColor(cOrange);
                    BetR1.SetTextColor(cOrange);
                    Draw.SetTextColor(cOrange);
                    BetR2.SetTextColor(cGreen);
                    Card1.Enabled = false;
                    Card2.Enabled = false;
                    Card3.Enabled = false;
                    Card4.Enabled = false;
                    Card5.Enabled = false;

                    //Deal
                    for (int i = 0; MyHand.Count < 5; i++)
                    {
                        string RndCard = Convert.ToString(NextRandom(0, 52));
                        string Card = GetCard(RndCard);
                        bool Check = UsedCard(Card);

                        if (Check == false)
                        {
                            MyHand.Add(Card);
                        }
                    }

                    //Display My New Hand
                    consoleView.Text = "";
                    bool DrawMyFinalHand = DisplayHand("MyHand");

                    //Display Cards
                    Card1.Text = "";
                    Card1.Append((Char)10 + " " + TL + H + H + H + H + TR + "");
                    Card1.Append((Char)10 + " " + Top1D.ToString() + "");
                    Card1.Append((Char)10 + " " + Middle1D.ToString() + "");
                    Card1.Append((Char)10 + " " + Bottom1D.ToString() + "");
                    Card1.Append((Char)10 + " " + BL + H + H + H + H + BR + "");

                    Card2.Text = "";
                    Card2.Append((Char)10 + " " + TL + H + H + H + H + TR + "");
                    Card2.Append((Char)10 + " " + Top2D.ToString() + "");
                    Card2.Append((Char)10 + " " + Middle2D.ToString() + "");
                    Card2.Append((Char)10 + " " + Bottom2D.ToString() + "");
                    Card2.Append((Char)10 + " " + BL + H + H + H + H + BR + "");

                    Card3.Text = "";
                    Card3.Append((Char)10 + " " + TL + H + H + H + H + TR + "");
                    Card3.Append((Char)10 + " " + Top3D.ToString() + "");
                    Card3.Append((Char)10 + " " + Middle3D.ToString() + "");
                    Card3.Append((Char)10 + " " + Bottom3D.ToString() + "");
                    Card3.Append((Char)10 + " " + BL + H + H + H + H + BR + "");

                    Card4.Text = "";
                    Card4.Append((Char)10 + " " + TL + H + H + H + H + TR + "");
                    Card4.Append((Char)10 + " " + Top4D.ToString() + "");
                    Card4.Append((Char)10 + " " + Middle4D.ToString() + "");
                    Card4.Append((Char)10 + " " + Bottom4D.ToString() + "");
                    Card4.Append((Char)10 + " " + BL + H + H + H + H + BR + "");

                    Card5.Text = "";
                    Card5.Append((Char)10 + " " + TL + H + H + H + H + TR + "");
                    Card5.Append((Char)10 + " " + Top5D.ToString() + "");
                    Card5.Append((Char)10 + " " + Middle5D.ToString() + "");
                    Card5.Append((Char)10 + " " + Bottom5D.ToString() + "");
                    Card5.Append((Char)10 + " " + BL + H + H + H + H + BR + "");

                    //Evaluate My Hand
                    string MyHandName = EvaluateHand("MyHand");
                    consoleView.Append((Char)10 + MyHandName);
                    long MyHandValue = HandValue;

                    //Display Hidden Cards
                    consoleView.Append((Char)10 + "");
                    consoleView.Append((Char)10 + "");
                    consoleView.Append((Char)10 + "Computer's Hand");
                    
                    //Reset Selected Cards
                    Card1.SetTextColor(cGreen);
                    Card1B = false;
                    Card2.SetTextColor(cGreen);
                    Card2B = false;
                    Card3.SetTextColor(cGreen);
                    Card3B = false;
                    Card4.SetTextColor(cGreen);
                    Card4B = false;
                    Card5.SetTextColor(cGreen);
                    Card5B = false;

                    //Last Round Bets
                    int cMoney = Money - Bet;

                    //Bet?
                    double Five = 0;
                    double Twenty = 0;
                    double Fifty = 0;
                    double Eighty = 0;
                    double Ninty = 0;

                    Five = (Math.Round((cMoney * 0.05) / 5) * 5);
                    Twenty = (Math.Round((cMoney * 0.2) / 5) * 5);
                    Fifty = (Math.Round((cMoney * 0.5) / 5) * 5);
                    Eighty = (Math.Round((cMoney * 0.8) / 5) * 5);
                    Ninty = (Math.Round((cMoney * 0.9) / 5) * 5);

                    List<string> BetS2 = new List<string>();
                    if (Five > 5)
                    {
                        BetS2.Add(Five.ToString("C", US));
                    }
                    if (Twenty > 5)
                    {
                        BetS2.Add(Twenty.ToString("C", US));
                    }
                    if (Fifty > 5)
                    {
                        BetS2.Add(Fifty.ToString("C", US));
                    }
                    if (Eighty < 5)
                    {
                        BetS2.Add(Eighty.ToString("C", US));
                    }
                    if (Ninty > 5)
                    {
                        BetS2.Add(Ninty.ToString("C", US));
                    }
                    else
                    {
                        BetS2.Add(cMoney.ToString("C", US));
                    }
                    ArrayAdapter adapter = new ArrayAdapter(this, Resource.Layout.spinner_item, BetS2);
                    BetSpinner.Adapter = adapter;

                    Bottomtext.Text = "";
                    Bottomtext.Append((Char)10 + "Current Money " + cMoney.ToString("C", US));
                    Bottomtext.Append((Char)10 + "Current Bet " + Bet.ToString("C", US));
                    Bottomtext.Append((Char)10 + "Bet? ");

                };

                BetR2.Click += delegate
                {

                    int bet1v = Bet;
                    int bet2v = 0;
                    NumberString = "";
                    if (string.IsNullOrEmpty(Numbers))
                    {

                        Bet = Bet + int.Parse(BetSpinner.SelectedItem.ToString(), NumberStyles.Currency);
                        bet2v = int.Parse(BetSpinner.SelectedItem.ToString(), NumberStyles.Currency);

                        NumberString = Convert.ToString(Bet);
                    }
                    else
                    {
                        NumberString = Convert.ToString(Numbers);
                        consoleView.Append(NumberString);
                    }
                    BetStringG = NumberString;
                    int displaybet = int.Parse(BetStringG);
                    Bottomtext.Append(displaybet.ToString("C", US));
                    Bet = SetBetting();

                        //Button Status
                        Deal.Enabled = true;
                        BetR1.Enabled = false;
                        Draw.Enabled = false;
                        BetR2.Enabled = false;
                        Fold.Enabled = false;
                        Deal.SetTextColor(cGreen);
                        BetR1.SetTextColor(cOrange);
                        Draw.SetTextColor(cOrange);
                        BetR2.SetTextColor(cOrange);
                        Fold.SetTextColor(cOrange);

                        //Deturmin if Computer takes new hand
                        long MyHandValue = HandValue;
                        string ComputerHandName;
                        long ComputerHandValue;

                        for (int C = 0; C < Difficulty; C++)
                        {
                            ComputerHandName = EvaluateHand("ComputerHand");
                            ComputerHandValue = HandValue;

                            if (MyHandValue > ComputerHandValue)
                            {
                                ComputerHand.Clear();

                                for (int i = 0; ComputerHand.Count < 5; i++)
                                {
                                    string RndCard = Convert.ToString(NextRandom(0, 52));
                                    string Card = GetCard(RndCard);
                                    bool Check = UsedCard(Card);

                                    if (Check == false)
                                    {
                                        ComputerHand.Add(Card);
                                    }
                                }
                            }
                        }

                    //Fold?
                    double PFold = (Convert.ToDouble(bet2v) / (Convert.ToDouble(Money - bet1v) * 100));
                    PFold = Math.Round(PFold);
                    PFold = (PFold * .5) + (Difficulty * Difficulty);
                    int Chance = NextRandom(1, 101);

                    ComputerHandName = EvaluateHand("ComputerHand");
                    ComputerHandValue = HandValue;

                    if (Chance <= PFold && MyHandValue > ComputerHandValue)
                    {
                        Bottomtext.Append((Char)10 + "Computer Folds");

                        // Button Status
                        Deal.Enabled = true;
                        BetR1.Enabled = false;
                        Draw.Enabled = false;
                        BetR2.Enabled = false;
                        Fold.Enabled = false;
                        Deal.SetTextColor(cGreen);
                        BetR1.SetTextColor(cOrange);
                        Draw.SetTextColor(cOrange);
                        BetR2.SetTextColor(cOrange);
                        Fold.SetTextColor(cOrange);

                        //Money
                        Money = Money + bet1v;
                        System.IO.File.WriteAllText(filePath, Money.ToString());
                        if (Money < 5)
                        {
                            OnCreate(savedInstanceState);
                        }

                        //Sound
                        if (Sound == true)
                        {
                            Beep1.Start();
                        }

                        //Draw Card Backs
                        Card1.Text = CardBack;
                        Card1.Append(" ");
                        Card2.Text = CardBack;
                        Card2.Append(" ");
                        Card3.Text = CardBack;
                        Card3.Append(" ");
                        Card4.Text = CardBack;
                        Card4.Append(" ");
                        Card5.Text = CardBack;
                        Card5.Append(" ");

                    }
                    else
                    {

                        //Display My New Hand
                        consoleView.Text = "";
                        bool DrawMyFinalHand = DisplayHand("MyHand");

                        //Evaluate My Hand
                        string MyHandName = EvaluateHand("MyHand");
                        MyHandValue = HandValue;
                        consoleView.Append((Char)10 + MyHandName);

                        //Display Computers Hand
                        consoleView.Append((Char)10 + "");
                        consoleView.Append((Char)10 + "");
                        consoleView.Append((Char)10 + "Computer's Hand");
                        bool DrawComputerFinalHand = DisplayHand("ComputerHand");

                        //Evaluate Computer Final Hand
                        string ComputerFinalHandName = EvaluateHand("ComputerHand");
                        consoleView.Append((Char)10 + ComputerFinalHandName);
                        long ComputerFinlaHandValue = HandValue;

                        //Display Computer Cards
                        CCard1.Text = "";
                        CCard1.Append((Char)10 + " " + TL + H + H + H + H + TR + "");
                        CCard1.Append((Char)10 + " " + Top1D.ToString() + "");
                        CCard1.Append((Char)10 + " " + Middle1D.ToString() + "");
                        CCard1.Append((Char)10 + " " + Bottom1D.ToString() + "");
                        CCard1.Append((Char)10 + " " + BL + H + H + H + H + BR + "");

                        CCard2.Text = "";
                        CCard2.Append((Char)10 + " " + TL + H + H + H + H + TR + "");
                        CCard2.Append((Char)10 + " " + Top2D.ToString() + "");
                        CCard2.Append((Char)10 + " " + Middle2D.ToString() + "");
                        CCard2.Append((Char)10 + " " + Bottom2D.ToString() + "");
                        CCard2.Append((Char)10 + " " + BL + H + H + H + H + BR + "");

                        CCard3.Text = "";
                        CCard3.Append((Char)10 + " " + TL + H + H + H + H + TR + "");
                        CCard3.Append((Char)10 + " " + Top3D.ToString() + "");
                        CCard3.Append((Char)10 + " " + Middle3D.ToString() + "");
                        CCard3.Append((Char)10 + " " + Bottom3D.ToString() + "");
                        CCard3.Append((Char)10 + " " + BL + H + H + H + H + BR + "");

                        CCard4.Text = "";
                        CCard4.Append((Char)10 + " " + TL + H + H + H + H + TR + "");
                        CCard4.Append((Char)10 + " " + Top4D.ToString() + "");
                        CCard4.Append((Char)10 + " " + Middle4D.ToString() + "");
                        CCard4.Append((Char)10 + " " + Bottom4D.ToString() + "");
                        CCard4.Append((Char)10 + " " + BL + H + H + H + H + BR + "");

                        CCard5.Text = "";
                        CCard5.Append((Char)10 + " " + TL + H + H + H + H + TR + "");
                        CCard5.Append((Char)10 + " " + Top5D.ToString() + "");
                        CCard5.Append((Char)10 + " " + Middle5D.ToString() + "");
                        CCard5.Append((Char)10 + " " + Bottom5D.ToString() + "");
                        CCard5.Append((Char)10 + " " + BL + H + H + H + H + BR + "");

                        //Deturmin Winner
                        if (MyHandValue > ComputerFinlaHandValue)
                        {
                            Bottomtext.Append((Char)10 + "You Win!");
                            Money = Money + Bet;

                            if (Sound == true)
                            {
                                Beep1.Start();
                            }

                        }
                        else if (MyHandValue == ComputerFinlaHandValue)
                        {
                            Bottomtext.Append((Char)10 + "Draw!");
                            // Equal hands: no money won or lost.
                        }
                        else
                        {
                            Bottomtext.Append((Char)10 + "Computer Wins");
                            Money = Money - Bet;

                            if (Sound == true)
                            {
                                Beep2.Start();
                            }

                        }
                    }
                       // Numbers.Text = "";
                        System.IO.File.WriteAllText(filePath, Money.ToString());

                        //Reset
                        TopD = "";
                        MiddleD = "";
                        BottomD = "";
                        Top1D = "";
                        Middle1D = "";
                        Bottom1D = "";
                        Top2D = "";
                        Middle2D = "";
                        Bottom2D = "";
                        Top3D = "";
                        Middle3D = "";
                        Bottom3D = "";
                        Top4D = "";
                        Middle4D = "";
                        Bottom4D = "";
                        Top5D = "";
                        Middle5D = "";
                        Bottom5D = "";
                        MyDrawStringG = "";
                        DiffSettingStringG = "";
                        BetStringG = "";
                    
                    if (Money < 5)
                    {
                        OnCreate(savedInstanceState);
                    }

                };
            }
            catch (Exception ex)
            {
                consoleView.Append(ex.Message.ToString());
            }

            //switch
            //switch1.CheckedChange += delegate (object sender, CompoundButton.CheckedChangeEventArgs e) {

            //    if (switch1B == false)
            //    { switch1B = true; }
            //    else
            //    { switch1B = false; }
            //};
 
            Card1.Click += delegate
            {
                if (Card1B == false)
                {
                    Card1.SetTextColor(Color.ParseColor("#fb7E00"));
                    Card1B = true;
                    if (Sound == true)
                    {
                        Beep3.Start();
                    }

                    if (Top1D.Length < 1)
                    {
                        Card1.Text = "";
                        Card1.Append((Char)10 + " " + TL + H + H + H + H + TR + " ");
                        Card1.Append((Char)10 + " " + V + AP + " " + "1" + V + " ");
                        Card1.Append((Char)10 + " " + V + "    " + V + " ");
                        Card1.Append((Char)10 + " " + V + "1" + " " + AP + V + " ");
                        Card1.Append((Char)10 + " " + BL + H + H + H + H + BR + " ");
                    }
                }
                else
                {
                    Card1.SetTextColor(Color.ParseColor("#00fb00"));
                    Card1B = false;
                    if (Sound == true)
                    {
                        Beep1.Start();
                    }

                    if (Top1D.Length < 1)
                    {
                        Card1.Text = CardBack;
                        Card1.Append(" ");
                    }
                };

            };

            Card2.Click += delegate
            {
                if (Card2B == false)
                {
                    Card2.SetTextColor(Color.ParseColor("#fb7E00"));
                    Card2B = true;
                    if (Sound == true)
                    {
                        Beep3.Start();
                    }

                    if (Top2D.Length < 1)
                    {
                        Card2.Text = "";
                        Card2.Append((Char)10 + " " + TL + H + H + H + H + TR + " ");
                        Card2.Append((Char)10 + " " + V + AP + " " + "2" + V + " ");
                        Card2.Append((Char)10 + " " + V + "    " + V + " ");
                        Card2.Append((Char)10 + " " + V + "2" + " " + AP + V + " ");
                        Card2.Append((Char)10 + " " + BL + H + H + H + H + BR + " ");
                    }
                }
                else
                {
                    Card2.SetTextColor(Color.ParseColor("#00fb00"));
                    Card2B = false;
                    if (Sound == true)
                    {
                        Beep1.Start();
                    }

                    if (Top2D.Length < 1)
                    {
                        Card2.Text = CardBack;
                        Card2.Append(" ");
                    }
                }

            };

            Card3.Click += delegate
            {
                if (Card3B == false)
                {
                    Card3.SetTextColor(Color.ParseColor("#fb7E00"));
                    Card3B = true;
                    if (Sound == true)
                    {
                        Beep3.Start();
                    }

                    if (Top3D.Length < 1)
                    {
                        Card3.Text = "";
                        Card3.Append((Char)10 + " " + TL + H + H + H + H + TR + " ");
                        Card3.Append((Char)10 + " " + V + AP + " " + "3" + V + " ");
                        Card3.Append((Char)10 + " " + V + "    " + V + " ");
                        Card3.Append((Char)10 + " " + V + "3" + " " + AP + V + " ");
                        Card3.Append((Char)10 + " " + BL + H + H + H + H + BR + " ");
                    }
                }
                else
                {
                    Card3.SetTextColor(Color.ParseColor("#00fb00"));
                    Card3B = false;
                    if (Sound == true)
                    {
                        Beep1.Start();
                    }

                    if (Top3D.Length < 1)
                    {
                        Card3.Text = CardBack;
                        Card3.Append(" ");
                    }
                }

            };

            Card4.Click += delegate
            {
                if (Card4B == false)
                {
                    Card4.SetTextColor(Color.ParseColor("#fb7E00"));
                    Card4B = true;
                    if (Sound == true)
                    {
                        Beep3.Start();
                    }

                    if (Top4D.Length < 1)
                    {
                        Card4.Text = "";
                        Card4.Append((Char)10 + " " + TL + H + H + H + H + TR + " ");
                        Card4.Append((Char)10 + " " + V + AP + " " + "4" + V + " ");
                        Card4.Append((Char)10 + " " + V + "    " + V + " ");
                        Card4.Append((Char)10 + " " + V + "4" + " " + AP + V + " ");
                        Card4.Append((Char)10 + " " + BL + H + H + H + H + BR + " ");
                    }
                }
                else
                {
                    Card4.SetTextColor(Color.ParseColor("#00fb00"));
                    Card4B = false;
                    if (Sound == true)
                    {
                        Beep1.Start();
                    }

                    if (Top4D.Length < 1)
                    {
                        Card4.Text = CardBack;
                        Card4.Append(" ");
                    }
                }

            };

            Card5.Click += delegate
            {
                if (Card5B == false)
                {
                    Card5.SetTextColor(Color.ParseColor("#fb7E00"));
                    Card5B = true;
                    if (Sound == true)
                    {
                        Beep3.Start();
                    }

                    if (Top5D.Length < 1)
                    {
                        Card5.Text = "";
                        Card5.Append((Char)10 + " " + TL + H + H + H + H + TR + " ");
                        Card5.Append((Char)10 + " " + V + AP + " " + "5" + V + " ");
                        Card5.Append((Char)10 + " " + V + "    " + V + " ");
                        Card5.Append((Char)10 + " " + V + "5" + " " + AP + V + " ");
                        Card5.Append((Char)10 + " " + BL + H + H + H + H + BR + " ");
                    }
                }
                else
                {
                    Card5.SetTextColor(Color.ParseColor("#00fb00"));
                    Card5B = false;
                    if (Sound == true)
                    {
                        Beep1.Start();
                    }

                    if (Top5D.Length < 1)
                    {
                        Card5.Text = CardBack;
                        Card5.Append(" ");
                    }
                }

            };

        }

        public static string GetCard(string cardvalue)
        {
            //Create Card Names
            NameValueCollection Cards = new NameValueCollection()
            {
             { "0", "AC" },{ "1", "AD" },{ "2", "AH" },{ "3", "AS" },
             { "4", "2C" },{ "5", "2D" },{ "6", "2H" },{ "7", "2S" },
             { "8", "3C" },{ "9", "3D" },{ "10", "3H" },{ "11", "3S" },
             { "12", "4C" },{ "13", "4D" },{ "14", "4H" },{ "15", "4S" },
             { "16", "5C" },{ "17", "5D" },{ "18", "5H" },{ "19", "5S" },
             { "20", "6C" },{ "21", "6D" },{ "22", "6H" },{ "23", "6S" },
             { "24", "7C" },{ "25", "7D" },{ "26", "7H" },{ "27", "7S" },
             { "28", "8C" },{ "29", "8D" },{ "30", "8H" },{ "31", "8S" },
             { "32", "9C" },{ "33", "9D" },{ "34", "9H" },{ "35", "9S" },
             { "36", "TC" },{ "37", "TD" },{ "38", "TH" },{ "39", "TS" },
             { "40", "JC" },{ "41", "JD" },{ "42", "JH" },{ "43", "JS" },
             { "44", "QC" },{ "45", "QD" },{ "46", "QH" },{ "47", "QS" },
             { "48", "KC" },{ "49", "KD" },{ "50", "KH" },{ "51", "KS" }
            };
            return Cards[cardvalue];
        }

        public static bool UsedCard(string Card)
        {
            //Check if card is in use
            bool Check = true;
            if (Used.Contains(Card))
            {
                Check = true;
            }
            else
            {
                Used.Add(Card);
                Check = false;
            }
            return Check;
        }

        public static string GetSuit(string Card)
        {
            //Display Card Suits
            string Suit = "";
            string SuitID = "";
            SuitID = Convert.ToString(Card[1]);
            if (SuitID == "C")
            { Suit = "\u2663"; }
            else if (SuitID == "D")
            { Suit = "\u2666"; }
            else if (SuitID == "H")
            { Suit = "\u2665"; }
            else if (SuitID == "S")
            { Suit = "\u2660"; }
            return Suit;
        }

        public static string GetFace(string Card)
        {
            //Display Card Suits
            string Face = "";
            string FaceID = "";
            string Suit = GetSuit(Card);
            FaceID = Convert.ToString(Card[0]);

            if (Suit == "\u2666" || Suit == "\u2665")
            {
                if (FaceID == "K" || FaceID == "Q" || FaceID == "J")
                { Face = "\u263B"; }
                else
                { Face = FaceID; }
            }
            else if (Suit == "\u2663" || Suit == "\u2660")
            {
                if (FaceID == "K" || FaceID == "Q" || FaceID == "J")
                { Face = "\u263A"; }
                else
                { Face = FaceID; }
            }

            return Face;
        }

        public static bool DisplayHand(string Hand)
        {

            bool Check = true;
            string[] HandArray = { "" };

            //Check which Hand 
            if (Hand == "MyHand")
            { HandArray = MyHand.ToArray(); }
            else if (Hand == "ComputerHand")
            { HandArray = ComputerHand.ToArray(); }

            string Suit = "";
            string Face = "";

            //Build Cards
            StringBuilder Top = new StringBuilder();
            StringBuilder Middle = new StringBuilder();
            StringBuilder Bottom = new StringBuilder();
            StringBuilder Top1 = new StringBuilder();
            StringBuilder Middle1 = new StringBuilder();
            StringBuilder Bottom1 = new StringBuilder();
            StringBuilder Top2 = new StringBuilder();
            StringBuilder Middle2 = new StringBuilder();
            StringBuilder Bottom2 = new StringBuilder();
            StringBuilder Top3 = new StringBuilder();
            StringBuilder Middle3 = new StringBuilder();
            StringBuilder Bottom3 = new StringBuilder();
            StringBuilder Top4 = new StringBuilder();
            StringBuilder Middle4 = new StringBuilder();
            StringBuilder Bottom4 = new StringBuilder();
            StringBuilder Top5 = new StringBuilder();
            StringBuilder Middle5 = new StringBuilder();
            StringBuilder Bottom5 = new StringBuilder();

            foreach (string value in HandArray)
            {

                Suit = GetSuit(value);
                Face = GetFace(value);
                bool cTen = value.Contains("T");
                Top.Append(" " + V + Suit + "  " + Face + V + " ");
                if (cTen == true)
                {
                    Middle.Append(" " + V + " " + "10" + " " + V + " ");
                }
                else
                {
                    Middle.Append(" " + V + " " + value + " " + V + " ");
                }
                Bottom.Append(" " + V + Face + "  " + Suit + V + " ");

            }

            bool Ten = false;

            //Card1
            Suit = GetSuit(HandArray[0]);
            Face = GetFace(HandArray[0]);
            Top1.Append(V + Suit + "  " + Face + V);
            Ten = HandArray[0].Contains("T");
            if (Ten == true)
            {
                Middle1.Append(V + " " + "10" + " " + V);
            }
            else
            {
                Middle1.Append(V + " " + HandArray[0] + " " + V);
            }
            Bottom1.Append(V + Face + "  " + Suit + V);

            //Card2
            Suit = GetSuit(HandArray[1]);
            Face = GetFace(HandArray[1]);
            Top2.Append(V + Suit + "  " + Face + V);
            Ten = HandArray[1].Contains("T");
            if (Ten == true)
            {
                Middle2.Append(V + " " + "10" + " " + V);
            }
            else
            {
                Middle2.Append(V + " " + HandArray[1] + " " + V);
            }
            Bottom2.Append(V + Face + "  " + Suit + V);

            //Card3
            Suit = GetSuit(HandArray[2]);
            Face = GetFace(HandArray[2]);
            Top3.Append(V + Suit + "  " + Face + V);
            Ten = HandArray[2].Contains("T");
            if (Ten == true)
            {
                Middle3.Append(V + " " + "10" + " " + V);
            }
            else
            {
                Middle3.Append(V + " " + HandArray[2] + " " + V);
            }
            Bottom3.Append(V + Face + "  " + Suit + V);

            //Card4
            Suit = GetSuit(HandArray[3]);
            Face = GetFace(HandArray[3]);
            Top4.Append(V + Suit + "  " + Face + V);
            Ten = HandArray[3].Contains("T");
            if (Ten == true)
            {
                Middle4.Append(V + " " + "10" + " " + V);
            }
            else
            {
                Middle4.Append(V + " " + HandArray[3] + " " + V);
            }
            Bottom4.Append(V + Face + "  " + Suit + V);

            //Card5
            Suit = GetSuit(HandArray[4]);
            Face = GetFace(HandArray[4]);
            Top5.Append(V + Suit + "  " + Face + V);
            Ten = HandArray[4].Contains("T");
            if (Ten == true)
            {
                Middle5.Append(V + " " + "10" + " " + V);
            }
            else
            {
                Middle5.Append(V + " " + HandArray[4] + " " + V);
            }
            Bottom5.Append(V + Face + "  " + Suit + V);

            TopD = Top.ToString();
            MiddleD = Middle.ToString();
            BottomD = Bottom.ToString();
            Top1D = Top1.ToString();
            Middle1D = Middle1.ToString();
            Bottom1D = Bottom1.ToString();
            Top2D = Top2.ToString();
            Middle2D = Middle2.ToString();
            Bottom2D = Bottom2.ToString();
            Top3D = Top3.ToString();
            Middle3D = Middle3.ToString();
            Bottom3D = Bottom3.ToString();
            Top4D = Top4.ToString();
            Middle4D = Middle4.ToString();
            Bottom4D = Bottom4.ToString();
            Top5D = Top5.ToString();
            Middle5D = Middle5.ToString();
            Bottom5D = Bottom5.ToString();

            return Check;
        }

        public static string EvaluateHand(string Hand)
        {

            //Which Hand
            string[] HandArray = { "" };
            if (Hand == "MyHand")
            { HandArray = MyHand.ToArray(); }
            else if (Hand == "ComputerHand")
            { HandArray = ComputerHand.ToArray(); }
            return EvaluateHand(HandArray);
        }

        private static string EvaluateHand(string[] HandArray)
        {
            string HandName = "";
            HandValue = 0;
            long Bonus = 0;
            bool IsFlush = false;

            //Check number of each card and Suit
            int CA = 0; int C2 = 0; int C3 = 0; int C4 = 0; int C5 = 0;
            int C6 = 0; int C7 = 0; int C8 = 0; int C9 = 0; int CT = 0;
            int CJ = 0; int CQ = 0; int CK = 0; int CC = 0; int CD = 0;
            int CH = 0; int CS = 0;

            foreach (string value in HandArray)
            {
                bool containsA = value.Contains("A");
                if (containsA == true) { CA = (CA + 1); }
                bool contains2 = value.Contains("2");
                if (contains2 == true) { C2 = (C2 + 1); }
                bool contains3 = value.Contains("3");
                if (contains3 == true) { C3 = (C3 + 1); }
                bool contains4 = value.Contains("4");
                if (contains4 == true) { C4 = (C4 + 1); }
                bool contains5 = value.Contains("5");
                if (contains5 == true) { C5 = (C5 + 1); }
                bool contains6 = value.Contains("6");
                if (contains6 == true) { C6 = (C6 + 1); }
                bool contains7 = value.Contains("7");
                if (contains7 == true) { C7 = (C7 + 1); }
                bool contains8 = value.Contains("8");
                if (contains8 == true) { C8 = (C8 + 1); }
                bool contains9 = value.Contains("9");
                if (contains9 == true) { C9 = (C9 + 1); }
                bool containsT = value.Contains("T");
                if (containsT == true) { CT = (CT + 1); }
                bool containsJ = value.Contains("J");
                if (containsJ == true) { CJ = (CJ + 1); }
                bool containsQ = value.Contains("Q");
                if (containsQ == true) { CQ = (CQ + 1); }
                bool containsK = value.Contains("K");
                if (containsK == true) { CK = (CK + 1); }
                bool containsC = value.Contains("C");
                if (containsC == true) { CC = (CC + 1); }
                bool containsD = value.Contains("D");
                if (containsD == true) { CD = (CD + 1); }
                bool containsH = value.Contains("H");
                if (containsH == true) { CH = (CH + 1); }
                bool containsS = value.Contains("S");
                if (containsS == true) { CS = (CS + 1); }

            }

            // Pair bonuses grow exponentially so the higher pair always wins.
            // Trip bonuses dominate the pair in a full house; quad bonuses dominate the kicker.
            //Check Pairs, Three and Four of a kind
            if (C2 > 1)
            { if (C2 == 2) { HandName = " Pair of 2s" + HandName; Bonus = Bonus + 200500000000; } if (C2 == 3) { HandName = " Three of a Kind 2s" + HandName; Bonus = Bonus + 20000000000000; } if (C2 == 4) { HandName = HandName + " Four of a Kind 2s"; Bonus = Bonus + 500000000; } }
            if (C3 > 1)
            { if (C3 == 2) { HandName = " Pair of 3s" + HandName; Bonus = Bonus + 201000000000; } if (C3 == 3) { HandName = " Three of a Kind 3s" + HandName; Bonus = Bonus + 25000000000000; } if (C3 == 4) { HandName = HandName + " Four of a Kind 3s"; Bonus = Bonus + 1000000000; } }
            if (C4 > 1)
            { if (C4 == 2) { HandName = " Pair of 4s" + HandName; Bonus = Bonus + 202000000000; } if (C4 == 3) { HandName = " Three of a Kind 4s" + HandName; Bonus = Bonus + 30000000000000; } if (C4 == 4) { HandName = HandName + " Four of a Kind 4s"; Bonus = Bonus + 1500000000; } }
            if (C5 > 1)
            { if (C5 == 2) { HandName = " Pair of 5s" + HandName; Bonus = Bonus + 204000000000; } if (C5 == 3) { HandName = " Three of a Kind 5s" + HandName; Bonus = Bonus + 35000000000000; } if (C5 == 4) { HandName = HandName + " Four of a Kind 5s"; Bonus = Bonus + 2000000000; } }
            if (C6 > 1)
            { if (C6 == 2) { HandName = " Pair of 6s" + HandName; Bonus = Bonus + 208000000000; } if (C6 == 3) { HandName = " Three of a Kind 6s" + HandName; Bonus = Bonus + 40000000000000; } if (C6 == 4) { HandName = HandName + " Four of a Kind 6s"; Bonus = Bonus + 2500000000; } }
            if (C7 > 1)
            { if (C7 == 2) { HandName = " Pair of 7s" + HandName; Bonus = Bonus + 216000000000; } if (C7 == 3) { HandName = " Three of a Kind 7s" + HandName; Bonus = Bonus + 45000000000000; } if (C7 == 4) { HandName = HandName + " Four of a Kind 7s"; Bonus = Bonus + 3000000000; } }
            if (C8 > 1)
            { if (C8 == 2) { HandName = " Pair of 8s" + HandName; Bonus = Bonus + 232000000000; } if (C8 == 3) { HandName = " Three of a Kind 8s" + HandName; Bonus = Bonus + 50000000000000; } if (C8 == 4) { HandName = HandName + " Four of a Kind 8s"; Bonus = Bonus + 3500000000; } }
            if (C9 > 1)
            { if (C9 == 2) { HandName = " Pair of 9s" + HandName; Bonus = Bonus + 264000000000; } if (C9 == 3) { HandName = " Three of a Kind 9s" + HandName; Bonus = Bonus + 55000000000000; } if (C9 == 4) { HandName = HandName + " Four of a Kind 9s"; Bonus = Bonus + 4000000000; } }
            if (CT > 1)
            { if (CT == 2) { HandName = " Pair of 10s" + HandName; Bonus = Bonus + 328000000000; } if (CT == 3) { HandName = " Three of a Kind 10s" + HandName; Bonus = Bonus + 60000000000000; } if (CT == 4) { HandName = HandName + " Four of a Kind 10s"; Bonus = Bonus + 4500000000; } }
            if (CJ > 1)
            { if (CJ == 2) { HandName = " Pair of Jacks" + HandName; Bonus = Bonus + 456000000000; } if (CJ == 3) { HandName = " Three of a Kind Jacks" + HandName; Bonus = Bonus + 65000000000000; } if (CJ == 4) { HandName = HandName + "Four of a Kind Jacks"; Bonus = Bonus + 5000000000; } }
            if (CQ > 1)
            { if (CQ == 2) { HandName = " Pair of Queens" + HandName; Bonus = Bonus + 712000000000; } if (CQ == 3) { HandName = " Three of a Kind Queens" + HandName; Bonus = Bonus + 70000000000000; } if (CQ == 4) { HandName = HandName + " Four of a Kind Queens"; Bonus = Bonus + 5500000000; } }
            if (CK > 1)
            { if (CK == 2) { HandName = " Pair of Kings" + HandName; Bonus = Bonus + 1224000000000; } if (CK == 3) { HandName = " Three of a Kind Kings" + HandName; Bonus = Bonus + 75000000000000; } if (CK == 4) { HandName = HandName + " Four of a Kind Kings"; Bonus = Bonus + 6000000000; } }
            if (CA > 1)
            { if (CA == 2) { HandName = " Pair of Aces" + HandName; Bonus = Bonus + 2248000000000; } if (CA == 3) { HandName = " Three of a Kind Aces" + HandName; Bonus = Bonus + 80000000000000; } if (CA == 4) { HandName = HandName + " Four of a Kind Aces"; Bonus = Bonus + 6500000000; } }

            //High Cards
            if (HandName == "")
            {
                if (C2 == 1) { HandName = " 2 High"; }
                if (C3 == 1) { HandName = " 3 High"; }
                if (C4 == 1) { HandName = " 4 High"; }
                if (C5 == 1) { HandName = " 5 High"; }
                if (C6 == 1) { HandName = " 6 High"; }
                if (C7 == 1) { HandName = " 7 High"; }
                if (C8 == 1) { HandName = " 8 High"; }
                if (C9 == 1) { HandName = " 9 High"; }
                if (CT == 1) { HandName = " 10 High"; }
                if (CJ == 1) { HandName = " Jack High"; }
                if (CQ == 1) { HandName = " Queen High"; }
                if (CK == 1) { HandName = " King High"; }
                if (CA == 1) { HandName = " Ace High"; }
            }

            if (C2 == 1) { HandValue = HandValue + 1; }
            if (C3 == 1) { HandValue = HandValue + 5; }
            if (C4 == 1) { HandValue = HandValue + 30; }
            if (C5 == 1) { HandValue = HandValue + 200; }
            if (C6 == 1) { HandValue = HandValue + 700; }
            if (C7 == 1) { HandValue = HandValue + 4000; }
            if (C8 == 1) { HandValue = HandValue + 20000; }
            if (C9 == 1) { HandValue = HandValue + 80000; }
            if (CT == 1) { HandValue = HandValue + 400000; }
            if (CJ == 1) { HandValue = HandValue + 2000000; }
            if (CQ == 1) { HandValue = HandValue + 10000000; }
            if (CK == 1) { HandValue = HandValue + 50000000; }
            if (CA == 1) { HandValue = HandValue + 300000000; }

            //Full House
            string PairPattern = @"Pair of";
            int NumOfPairs = Regex.Matches(HandName, PairPattern).Count;
            string ThreeKindPattern = @"Three of a";
            int NumOfThreeKind = Regex.Matches(HandName, ThreeKindPattern).Count;
            if (NumOfPairs == 1 && NumOfThreeKind == 1)
            {
                HandName = " Full House," + HandName; HandValue = HandValue + 700000000000000000 + Bonus;
            }

            //Four of a kind
            string FourPattern = @"Four of a";
            int FourOfKind = Regex.Matches(HandName, FourPattern).Count;
            if (FourOfKind == 1)
            {
                HandValue = HandValue + 800000000000000000 + Bonus;
            }

            //Check for Straight
            string Stright = Convert.ToString(CA) + Convert.ToString(CK) + Convert.ToString(CQ) + Convert.ToString(CJ) + Convert.ToString(CT) + Convert.ToString(C9) + Convert.ToString(C8) + Convert.ToString(C7) + Convert.ToString(C6) + Convert.ToString(C5) + Convert.ToString(C4) + Convert.ToString(C3) + Convert.ToString(C2) + Convert.ToString(CA) + "00000";
            bool IsStright = Stright.Contains("11111");
            if (IsStright == true)
            {
                // A-2-3-4-5 is a five-high straight, not an ace-high straight.
                if (CA == 1 && C2 == 1 && C3 == 1 && C4 == 1 && C5 == 1)
                {
                    HandName = " 5 High";
                    HandValue = HandValue - 300000000;
                }
                HandName = HandName + " Straight"; HandValue = HandValue + 500000000000000000 + Bonus;
            }

            //Check for Flush
            if (CC == 5 || CD == 5 || CH == 5 || CS == 5)
            { IsFlush = true; }
            if (IsFlush == true)
            {
                HandName = HandName + " Flush"; HandValue = HandValue + 600000000000000000 + Bonus;
            }

            // Three of a Kind
            if (NumOfThreeKind == 1 && NumOfPairs == 0)
            {
                HandValue = HandValue + 400000000000000000 + Bonus;
            }

            //Two Pair
            if (NumOfPairs == 2)
            {
                HandName = " Two Pair," + HandName; HandValue = HandValue + 300000000000000000 + Bonus;
            }

            //Pair
            if (NumOfPairs == 1 && NumOfThreeKind == 0)
            {
                HandValue = HandValue + 200000000000000000 + Bonus;
            }

            //Royal Flush
            HandName = HandName.Trim();
            if (HandName == "Ace High Straight Flush")
            {
                HandName = "Royal Flush";
            }

            HandName = HandName.Trim();
            return HandName;
        }

        // Hold'em: reuse the original five-card evaluator for every combination.
        public static (long Score, string Name) BestHoldemHand(IEnumerable<string> cards)
        {
            var hand = cards.ToArray();
            if (hand.Length < 5 || hand.Length > 7 || hand.Distinct().Count() != hand.Length)
                throw new ArgumentException("Expected five to seven distinct cards.", nameof(cards));
            long previous = HandValue;
            long best = -1;
            string name = "";
            string[] bestCards = Array.Empty<string>();
            try
            {
                for (int a = 0; a < hand.Length - 4; a++)
                for (int b = a + 1; b < hand.Length - 3; b++)
                for (int c = b + 1; c < hand.Length - 2; c++)
                for (int d = c + 1; d < hand.Length - 1; d++)
                for (int e = d + 1; e < hand.Length; e++)
                {
                    string[] five = { hand[a], hand[b], hand[c], hand[d], hand[e] };
                    string candidate = EvaluateHand(five);
                    if (HandValue > best)
                    {
                        best = HandValue;
                        name = candidate;
                        bestCards = five;
                    }
                }
                return (best, DescribeHoldemKickers(name, bestCards));
            }
            finally { HandValue = previous; }
        }

        // Describe only the actual best five cards, without changing their score.
        private static string DescribeHoldemKickers(string name, string[] five)
        {
            if (name.Contains("Straight") || name.Contains("Full House") || name == "Royal Flush")
                return name;
            const string ranks = "23456789TJQKA";
            var groups = five.GroupBy(card => card[0]).ToArray();
            var singles = groups.Where(group => group.Count() == 1)
                .Select(group => group.Key).OrderByDescending(rank => ranks.IndexOf(rank)).ToArray();
            bool highCardOrFlush = groups.Length == 5;
            if (highCardOrFlush) singles = singles.Skip(1).ToArray();
            if (singles.Length == 0) return name;
            string detail = string.Join(", ", singles.Select(rank => rank == 'T' ? "10" : rank.ToString()));
            // Lower flush cards are tie-break ranks, rather than kickers.
            return name + " (" + detail + (name.Contains("Flush") ? " ranks" :
                singles.Length == 1 ? " kicker" : " kickers") + ")";
        }

        public static int SetDifficulty()
        {
            try
            {
                string DiffSettingString = DiffSettingStringG;
                DiffSettingString = Regex.Match(DiffSettingString, @"\d+").Value;

                Difficulty = Convert.ToInt32(DiffSettingString);

            }
            catch { }

            return Difficulty;

        }

        public static int SetBetting()
        {
            try
            {
                string BetString = BetStringG;
                BetString = Regex.Match(BetString, @"\d+").Value;

                if (BetString == "")
                {
                    Bet = 5;
                }
                else
                {
                    Bet = Convert.ToInt32(BetString);
                }

                if (Bet > 0 && Bet <= Money)
                {
                    //Bet = Bet;
                }
                else
                {
                    Bet = 5;
                }
            }
            catch { }

            return Bet;
        }

        public static string SetTrades()
        {

            string MyDrawString = MyDrawStringG;

            try
            {
                MyDrawString = Regex.Match(MyDrawString, @"\d+").Value;
                string MyDrawR = "";

                for (int i = 1; i <= 5; i++)
                {
                    foreach (char Draw in MyDrawString)
                    {
                        int val = ((int)Char.GetNumericValue(Draw));
                        if (i == val)
                        {
                            MyDrawR = MyDrawR + Draw;
                        }
                    }
                }

                MyDrawR = new string(MyDrawR.ToCharArray().Reverse().ToArray());

                foreach (char Draw in MyDrawR)
                {
                    int val = ((int)Char.GetNumericValue(Draw) - 1);
                    if (val >= 0 && val <= 4)
                    {
                        MyHand.RemoveAt(val);
                    }
                    else
                    {
                        //consoleView.Append("No Trade");
                    }
                }
            }
            catch { }

            return MyDrawString;
        }

        public static string SetTrophies()
        {
            return SetTrophies(Money);
        }

        public static string SetTrophies(int money)
        {

            string Trophies = " \u263B";

            if (money > 10000)
            {
                Trophies = Trophies + " \u00A2";
            }
            if (money > 50000)
            {
                Trophies = Trophies + " \u0024";
            }
            if (money > 100000)
            {
                Trophies = Trophies + " \u00A3";
            }
            if (money > 1000000)
            {
                Trophies = Trophies + " \u00A5";
            }
            if (money > 1000000000)
            {
                Trophies = Trophies + " \u00A7";
            }

            return Trophies;
        }

        public static int NextRandom(int min, int max)
        {

            String SeedString = "";

            RNGCryptoServiceProvider Rand = new RNGCryptoServiceProvider();

            Byte[] Number = new Byte[sizeof(long)];

            Rand.GetBytes(Number);

            Rand.Dispose();

            for (int i = 0; i < Number.Length; i++) { SeedString = Number[i] + SeedString; };

            int Seed = (int)Int64.Parse(SeedString.Substring(0, 10));

            int Random = new Random(Seed).Next(min, max);

            return Random;
        }
    }

}


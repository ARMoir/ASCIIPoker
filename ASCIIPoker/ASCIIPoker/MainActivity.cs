using Android.App;
using Android.Widget;
using Android.OS;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Android.Content.PM;
using System.Threading.Tasks;
using Android.Graphics;
using System.IO;
using Xamarin.Forms.Platform.Android;
using Android.Views;
using Android.Accounts;
using Android.Media;
using Android.Support.V7.App;

namespace ASCIIPoker
{


    [Activity(Label = "ASCIIPoker", MainLauncher = true, Icon = "@drawable/ic_launcher", ScreenOrientation = ScreenOrientation.Portrait)]


    public class MainActivity : Activity
    {

        public static List<string> Used = new List<string>();
        public static List<string> MyHand = new List<string>();
        public static List<string> ComputerHand = new List<string>();
        public static Random rnd = new Random();
        public static long HandValue;
        public static int Money;
        public static int Difficulty;
        public static int Bet;
        public static string TopD = "";
        public static string MiddleD = "";
        public static string BottomD = "";
        public static string Top1D = "";
        public static string Middle1D = "";
        public static string Bottom1D = "";
        public static string Top2D = "";
        public static string Middle2D = "";
        public static string Bottom2D = "";
        public static string Top3D = "";
        public static string Middle3D = "";
        public static string Bottom3D = "";
        public static string Top4D = "";
        public static string Middle4D = "";
        public static string Bottom4D = "";
        public static string Top5D = "";
        public static string Middle5D = "";
        public static string Bottom5D = "";
        public static string MyDrawStringG = "";
        public static string DiffSettingStringG = "";
        public static string BetStringG = "";
        public static string CardBack = "";
        public static string V = "\u2551";
        public static string H = "\u2550";
        public static string TL = "\u2554";
        public static string TR = "\u2557";
        public static string BL = "\u255A";
        public static string BR = "\u255D";
        public static string S = "\u2591";
        public static string AP = "\u00C6\u00DE";
        public static bool switch1B = false;
        public static bool switch2B = false;
        public static bool switch3B = false;
        public static bool switch4B = false;
        public static bool switch5B = false;
        public static bool Card1B = false;
        public static bool Card2B = false;
        public static bool Card3B = false;
        public static bool Card4B = false;
        public static bool Card5B = false;
        public static bool Sound = false;

        //Top Menu
        public override bool OnCreateOptionsMenu(IMenu menu)
        {
            MenuInflater.Inflate(Resource.Menu.top_menus, menu);
            return base.OnCreateOptionsMenu(menu);
        }

        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            //Toast.MakeText(this, "Action selected: " + item.TitleFormatted,
            //  ToastLength.Short).Show();
            string MenuItem = item.ToString();

            if (MenuItem == "About")
            {
                Android.App.AlertDialog.Builder builder = new Android.App.AlertDialog.Builder(this);
                builder.SetTitle("About ASCIIPoker");
                builder.SetMessage("Created by Alex Moir" + (Char)10 + "AlexRMoir@Gmail.com" + (Char)10 + (Char)10 + "ASCII American Standard Code for Information Interchange.");
                Android.App.AlertDialog dialog = builder.Create();
                dialog.Show();
            }

            if (MenuItem == "Exit")
            {
                for (int i = 0; i < 5; i++)
                {
                    Android.OS.Process.KillProcess(Android.OS.Process.MyPid());
                }    
            }

            if (MenuItem == "Sound")
            {
                if (Sound == false)
                { Sound = true; }
                else
                { Sound = false; }
            }

            return base.OnOptionsItemSelected(item);
        }

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Set our view from the "main" layout resource
            SetContentView(Resource.Layout.Main);
            TextView consoleView = FindViewById<TextView>(Resource.Id.consoleView);
            TextView Trophies = FindViewById<TextView>(Resource.Id.Trophies);
            TextView Card1 = FindViewById<TextView>(Resource.Id.Card1);
            TextView Card2 = FindViewById<TextView>(Resource.Id.Card2);
            TextView Card3 = FindViewById<TextView>(Resource.Id.Card3);
            TextView Card4 = FindViewById<TextView>(Resource.Id.Card4);
            TextView Card5 = FindViewById<TextView>(Resource.Id.Card5);
            EditText Numbers = FindViewById<EditText>(Resource.Id.Numbers);
            Button Deal = FindViewById<Button>(Resource.Id.Deal);
            Button BetR1 = FindViewById<Button>(Resource.Id.BetR1);
            Button Draw = FindViewById<Button>(Resource.Id.Draw);
            Button BetR2 = FindViewById<Button>(Resource.Id.BetR2);
            Button Fold = FindViewById<Button>(Resource.Id.Fold);
            Switch switch1 = FindViewById<Switch>(Resource.Id.switch1);
            Switch switch2 = FindViewById<Switch>(Resource.Id.switch2);
            Switch switch3 = FindViewById<Switch>(Resource.Id.switch3);
            Switch switch4 = FindViewById<Switch>(Resource.Id.switch4);
            Switch switch5 = FindViewById<Switch>(Resource.Id.switch5);
            Spinner BetSpinner = FindViewById<Spinner>(Resource.Id.BetSpinner);

            //set sound
            MediaPlayer Beep1;
            Beep1 = MediaPlayer.Create(this, Resource.Raw.PCBeepTandy1);
            MediaPlayer Beep2;
            Beep2 = MediaPlayer.Create(this, Resource.Raw.PCBeepTandy2);
            MediaPlayer Beep3;
            Beep3 = MediaPlayer.Create(this, Resource.Raw.PCBeepTandy3);
            MediaPlayer Beep4;
            Beep4 = MediaPlayer.Create(this, Resource.Raw.PCBeepTandy4);

            //Set Font
            Android.Graphics.Typeface Font = Android.Graphics.Typeface.CreateFromAsset(Assets, "PxPlus_TandyNew_225-2y.ttf");
            Android.Graphics.Color cGreen = Color.ParseColor("#00fb00");
            Android.Graphics.Color cOrange = Color.ParseColor("#fb7e00");
            Android.Graphics.Color cGray = Color.ParseColor("#bfbfbf");
            consoleView.SetTextColor(cGreen);
            Trophies.SetTextColor(cGreen);
            Card1.SetTextColor(cGreen);
            Card2.SetTextColor(cGreen);
            Card3.SetTextColor(cGreen);
            Card4.SetTextColor(cGreen);
            Card5.SetTextColor(cGreen);
            Numbers.SetTextColor(cGray);
            switch1.SetTextColor(cGray);
            switch2.SetTextColor(cGray);
            switch3.SetTextColor(cGray);
            switch4.SetTextColor(cGray);
            switch5.SetTextColor(cGray);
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
            Numbers.Typeface = Font;
            Deal.Typeface = Font;
            BetR1.Typeface = Font;
            Draw.Typeface = Font;
            BetR2.Typeface = Font;
            Fold.Typeface = Font;
            switch1.Typeface = Font;
            switch2.Typeface = Font;
            switch3.Typeface = Font;
            switch4.Typeface = Font;
            switch5.Typeface = Font;

            try
            {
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

                

                //Get Username
                //AccountManager manager = AccountManager.Get(this);
                //Account[] accounts = manager.GetAccountsByType("com.google");
                string Username = "";
                //if (accounts.Length > 0)
                //{
                //    string account = accounts[0].ToString();
                //    string[] email = account.Split('@');
                //    string[] user = email[0].Split('=');
                //    Username = user[1];
                //}
                //else
                //{
                //    Username = System.Environment.UserName;
                //}
                Username = "Your";//Username.ToUpper() + "'S";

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
                Trophies.Text = "";
                Trophies.Append((Char)10 + "Choose Difficulty (1-5)");

                Card1.Text = CardBack;
                Card2.Text = CardBack;
                Card3.Text = CardBack;
                Card4.Text = CardBack;
                Card5.Text = CardBack;


                consoleView.Append((Char)10 + "Welcome to ASCIIPoker");
                consoleView.Append((Char)10 + "5 Card Draw");
                consoleView.Append((Char)10 + "");
                consoleView.Append((Char)10 + Username + " Trophies {" + SetTrophies() + " }");
                consoleView.Append((Char)10 + "");
                consoleView.Append((Char)10 + "* DEAL -- Initial cards are distributed.");
                consoleView.Append((Char)10 + "* BET1 -- Open the pot, pre draw bets.");
                consoleView.Append((Char)10 + "* DRAW -- Select cards to discard.");
                consoleView.Append((Char)10 + "* BET2 -- Final betting round.");
                consoleView.Append((Char)10 + "* FOLD -- You may fold at anytime.");

                List<string> Diff = new List<string>();
                Diff.Add("1");
                Diff.Add("2");
                Diff.Add("3");
                Diff.Add("4");
                Diff.Add("5");
                ArrayAdapter Diffset = new ArrayAdapter(this, Resource.Menu.spinner_item, Diff);
                BetSpinner.Adapter = Diffset;

                Fold.Click += delegate
                {

                    consoleView.Append((Char)10 + "You Fold");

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

                    //Beep
                    if (Sound == true)
                    {
                        Beep4.Start();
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

                    
                    NumberString = "";
                    if (string.IsNullOrEmpty(Numbers.Text))
                    {
                        
                        NumberString = BetSpinner.SelectedItem.ToString();

                        if (switch1B == true)
                        { NumberString = "1"; switch1.Toggle(); }
                        if (switch2B == true)
                        { NumberString = "2"; switch2.Toggle(); }
                        if (switch3B == true)
                        { NumberString = "3"; switch3.Toggle(); }
                        if (switch4B == true)
                        { NumberString = "4"; switch4.Toggle(); }
                        if (switch5B == true)
                        { NumberString = "5"; switch5.Toggle(); }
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
                    }
                    else
                    {
                        NumberString = Convert.ToString(Numbers.Text);
                        consoleView.Append(NumberString);
                    }
                    DiffSettingStringG = NumberString;
                    Difficulty = SetDifficulty();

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

                        string RndCard = Convert.ToString(rnd.Next(52));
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
                    Trophies.Append((Char)10 + Username + " Trophies {" + SetTrophies() + " }");
                    bool DrawMyHand = DisplayHand("MyHand");

                    //Display Cards
                    Card1.Text = "";
                    Card1.Append((Char)10 + " " + TL + H + H + H + H + TR + " ");
                    Card1.Append((Char)10 + " " + Top1D.ToString() + " ");
                    Card1.Append((Char)10 + " " + Middle1D.ToString() + " ");
                    Card1.Append((Char)10 + " " + Bottom1D.ToString() + " ");
                    Card1.Append((Char)10 + " " + BL + H + H + H + H + BR + " ");

                    Card2.Text = "";
                    Card2.Append((Char)10 + TL + H + H + H + H + TR + " ");
                    Card2.Append((Char)10 + Top2D.ToString() + " ");
                    Card2.Append((Char)10 + Middle2D.ToString() + " ");
                    Card2.Append((Char)10 + Bottom2D.ToString() + " ");
                    Card2.Append((Char)10 + BL + H + H + H + H + BR + " ");

                    Card3.Text = "";
                    Card3.Append((Char)10 + TL + H + H + H + H + TR + " ");
                    Card3.Append((Char)10 + Top3D.ToString() + " ");
                    Card3.Append((Char)10 + Middle3D.ToString() + " ");
                    Card3.Append((Char)10 + Bottom3D.ToString() + " ");
                    Card3.Append((Char)10 + BL + H + H + H + H + BR + " ");

                    Card4.Text = "";
                    Card4.Append((Char)10 + TL + H + H + H + H + TR + " ");
                    Card4.Append((Char)10 + Top4D.ToString() + " ");
                    Card4.Append((Char)10 + Middle4D.ToString() + " ");
                    Card4.Append((Char)10 + Bottom4D.ToString() + " ");
                    Card4.Append((Char)10 + BL + H + H + H + H + BR + " ");

                    Card5.Text = "";
                    Card5.Append((Char)10 + TL + H + H + H + H + TR + " ");
                    Card5.Append((Char)10 + Top5D.ToString() + " ");
                    Card5.Append((Char)10 + Middle5D.ToString() + " ");
                    Card5.Append((Char)10 + Bottom5D.ToString() + " ");
                    Card5.Append((Char)10 + BL + H + H + H + H + BR + " ");


                    string MyFirstHandName = EvaluateHand("MyHand");
                    consoleView.Append((Char)10 + MyFirstHandName);

                    //Display Hidden Cards
                    consoleView.Append((Char)10 + "");
                    consoleView.Append((Char)10 + "Computer's Hand");
                    consoleView.Append((Char)10 + " " + TL + H + H + H + H + TR + "  " + TL + H + H + H + H + TR + "  " + TL + H + H + H + H + TR + "  " + TL + H + H + H + H + TR + "  " + TL + H + H + H + H + TR);
                    consoleView.Append((Char)10 + " " + V + S + S + S + S + V + "  " + V + S + S + S + S + V + "  " + V + S + S + S + S + V + "  " + V + S + S + S + S + V + "  " + V + S + S + S + S + V);
                    consoleView.Append((Char)10 + " " + V + S + AP + S + V + "  " + V + S + AP + S + V + "  " + V + S + AP + S + V + "  " + V + S + AP + S + V + "  " + V + S + AP + S + V);
                    consoleView.Append((Char)10 + " " + V + S + S + S + S + V + "  " + V + S + S + S + S + V + "  " + V + S + S + S + S + V + "  " + V + S + S + S + S + V + "  " + V + S + S + S + S + V);
                    consoleView.Append((Char)10 + " " + BL + H + H + H + H + BR + "  " + BL + H + H + H + H + BR + "  " + BL + H + H + H + H + BR + "  " + BL + H + H + H + H + BR + "  " + BL + H + H + H + H + BR);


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
                        BetS.Add(Five.ToString());
                    }
                    if (Twenty > 5)
                    {
                        BetS.Add(Twenty.ToString());
                    }
                    if (Fifty > 5)
                    {
                        BetS.Add(Fifty.ToString());
                    }
                    if (Eighty > 5)
                    {
                        BetS.Add(Eighty.ToString());
                    }
                    if (Ninty > 5)
                    {
                        BetS.Add(Ninty.ToString());
                    }
                    else
                    {
                        BetS.Add(Money.ToString());
                    }
                    ArrayAdapter adapter = new ArrayAdapter(this, Resource.Menu.spinner_item, BetS);
                    BetSpinner.Adapter = adapter;

                    switch1.Text = "5";
                    switch2.Text = "10";
                    switch3.Text = "25";
                    switch4.Text = "50";
                    switch5.Text = "75";
                    Numbers.Text = "";
                    consoleView.Append((Char)10 + "");
                    consoleView.Append((Char)10 + "Your Money $" + Money);
                    consoleView.Append((Char)10 + "Bet?");
                };

                //First Round Bets
                BetR1.Click += delegate
                {

                    //reset
                    Bet = 0;
                    BetStringG = "0";

                    NumberString = "";
                    if (string.IsNullOrEmpty(Numbers.Text))
                    {
                        if (switch1B == true)
                        { Bet = Bet + 5; switch1.Toggle(); }
                        if (switch2B == true)
                        { Bet = Bet + 10; switch2.Toggle(); }
                        if (switch3B == true)
                        { Bet = Bet + 25; switch3.Toggle(); }
                        if (switch4B == true)
                        { Bet = Bet + 50; switch4.Toggle(); }
                        if (switch5B == true)
                        { Bet = Bet + 75; switch5.Toggle(); }

                        Bet = Convert.ToInt32(BetSpinner.SelectedItem.ToString());

                        NumberString = Convert.ToString(Bet);
                    }
                    else
                    {
                        NumberString = Convert.ToString(Numbers.Text);
                    }

                    BetStringG = NumberString;
                    Bet = SetBetting();
                    consoleView.Append(Bet.ToString());

                    //Fold?
                    double PFold = (Convert.ToDouble(Bet) / Convert.ToDouble(Money) * 100);
                    PFold = Math.Round(PFold);
                    PFold = (PFold * .5) + (Difficulty * 2);
                    int Chance = rnd.Next(1, 101);
                    if (Chance <= PFold)
                    {
                        consoleView.Append((Char)10 + "Computer Folds");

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

                        Numbers.Text = "";
                        switch1.Text = "1";
                        switch2.Text = "2";
                        switch3.Text = "3";
                        switch4.Text = "4";
                        switch5.Text = "5";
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

                    if (string.IsNullOrEmpty(Numbers.Text))
                    {
                        if (switch1B == true)
                        { NumberString = NumberString + "1"; switch1.Toggle(); }
                        if (switch2B == true)
                        { NumberString = NumberString + "2"; switch2.Toggle(); }
                        if (switch3B == true)
                        { NumberString = NumberString + "3"; switch3.Toggle(); }
                        if (switch4B == true)
                        { NumberString = NumberString + "4"; switch4.Toggle(); }
                        if (switch5B == true)
                        { NumberString = NumberString + "5"; switch5.Toggle(); }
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
                        NumberString = Convert.ToString(Numbers.Text);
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
                        string RndCard = Convert.ToString(rnd.Next(52));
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
                    Card1.Append((Char)10 + " " + TL + H + H + H + H + TR + " ");
                    Card1.Append((Char)10 + " " + Top1D.ToString() + " ");
                    Card1.Append((Char)10 + " " + Middle1D.ToString() + " ");
                    Card1.Append((Char)10 + " " + Bottom1D.ToString() + " ");
                    Card1.Append((Char)10 + " " + BL + H + H + H + H + BR + " ");

                    Card2.Text = "";
                    Card2.Append((Char)10 + TL + H + H + H + H + TR + " ");
                    Card2.Append((Char)10 + Top2D.ToString() + " ");
                    Card2.Append((Char)10 + Middle2D.ToString() + " ");
                    Card2.Append((Char)10 + Bottom2D.ToString() + " ");
                    Card2.Append((Char)10 + BL + H + H + H + H + BR + " ");

                    Card3.Text = "";
                    Card3.Append((Char)10 + TL + H + H + H + H + TR + " ");
                    Card3.Append((Char)10 + Top3D.ToString() + " ");
                    Card3.Append((Char)10 + Middle3D.ToString() + " ");
                    Card3.Append((Char)10 + Bottom3D.ToString() + " ");
                    Card3.Append((Char)10 + BL + H + H + H + H + BR + " ");

                    Card4.Text = "";
                    Card4.Append((Char)10 + TL + H + H + H + H + TR + " ");
                    Card4.Append((Char)10 + Top4D.ToString() + " ");
                    Card4.Append((Char)10 + Middle4D.ToString() + " ");
                    Card4.Append((Char)10 + Bottom4D.ToString() + " ");
                    Card4.Append((Char)10 + BL + H + H + H + H + BR + " ");

                    Card5.Text = "";
                    Card5.Append((Char)10 + TL + H + H + H + H + TR + " ");
                    Card5.Append((Char)10 + Top5D.ToString() + " ");
                    Card5.Append((Char)10 + Middle5D.ToString() + " ");
                    Card5.Append((Char)10 + Bottom5D.ToString() + " ");
                    Card5.Append((Char)10 + BL + H + H + H + H + BR + " ");

                    //Evaluate My Hand
                    string MyHandName = EvaluateHand("MyHand");
                    consoleView.Append((Char)10 + MyHandName);
                    long MyHandValue = HandValue;

                    //Display Hidden Cards
                    consoleView.Append((Char)10 + "");
                    consoleView.Append((Char)10 + "Computer's Hand");
                    consoleView.Append((Char)10 + " " + TL + H + H + H + H + TR + "  " + TL + H + H + H + H + TR + "  " + TL + H + H + H + H + TR + "  " + TL + H + H + H + H + TR + "  " + TL + H + H + H + H + TR);
                    consoleView.Append((Char)10 + " " + V + S + S + S + S + V + "  " + V + S + S + S + S + V + "  " + V + S + S + S + S + V + "  " + V + S + S + S + S + V + "  " + V + S + S + S + S + V);
                    consoleView.Append((Char)10 + " " + V + S + AP + S + V + "  " + V + S + AP + S + V + "  " + V + S + AP + S + V + "  " + V + S + AP + S + V + "  " + V + S + AP + S + V);
                    consoleView.Append((Char)10 + " " + V + S + S + S + S + V + "  " + V + S + S + S + S + V + "  " + V + S + S + S + S + V + "  " + V + S + S + S + S + V + "  " + V + S + S + S + S + V);
                    consoleView.Append((Char)10 + " " + BL + H + H + H + H + BR + "  " + BL + H + H + H + H + BR + "  " + BL + H + H + H + H + BR + "  " + BL + H + H + H + H + BR + "  " + BL + H + H + H + H + BR);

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
                    switch1.Text = "5";
                    switch2.Text = "25";
                    switch3.Text = "75";
                    switch4.Text = "90";
                    switch5.Text = "AI";
                    Numbers.Text = "";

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
                        BetS2.Add(Five.ToString());
                    }
                    if (Twenty > 5)
                    {
                        BetS2.Add(Twenty.ToString());
                    }
                    if (Fifty > 5)
                    {
                        BetS2.Add(Fifty.ToString());
                    }
                    if (Eighty < 5)
                    {
                        BetS2.Add(Eighty.ToString());
                    }
                    if (Ninty > 5)
                    {
                        BetS2.Add(Ninty.ToString());
                    }
                    else
                    {
                        BetS2.Add(cMoney.ToString());
                    }
                    ArrayAdapter adapter = new ArrayAdapter(this, Resource.Menu.spinner_item, BetS2);
                    BetSpinner.Adapter = adapter;

                    consoleView.Append((Char)10 + "");
                    consoleView.Append((Char)10 + "Current Money $" + cMoney);
                    consoleView.Append((Char)10 + "Current Bet $" + Bet);
                    consoleView.Append((Char)10 + "Bet?");

                };

                BetR2.Click += delegate
                {

                    int bet1v = Bet;
                    int bet2v = 0;
                    NumberString = "";
                    if (string.IsNullOrEmpty(Numbers.Text))
                    {
                        if (switch1B == true)
                        { Bet = Bet + 5; switch1.Toggle(); }
                        if (switch2B == true)
                        { Bet = Bet + 25; switch2.Toggle(); }
                        if (switch3B == true)
                        { Bet = Bet + 75; switch3.Toggle(); }
                        if (switch4B == true)
                        { Bet = Bet + 90; switch4.Toggle(); }
                        if (switch5B == true)
                        { Bet = Money; switch5.Toggle(); }

                        Bet = Bet + Convert.ToInt32(BetSpinner.SelectedItem.ToString());
                        bet2v = Convert.ToInt32(BetSpinner.SelectedItem.ToString());

                        NumberString = Convert.ToString(Bet);
                    }
                    else
                    {
                        NumberString = Convert.ToString(Numbers.Text);
                        consoleView.Append(NumberString);
                    }
                    BetStringG = NumberString;
                    consoleView.Append(BetStringG);
                    Bet = SetBetting();

                    //Fold?
                    double PFold = (Convert.ToDouble(bet2v) / (Convert.ToDouble(Money - bet1v) * 100));
                    PFold = Math.Round(PFold);
                    PFold = (PFold * .5) + (Difficulty * 2);
                    int Chance = rnd.Next(1, 101);
                    if (Chance <= PFold)
                    {
                        consoleView.Append((Char)10 + "Computer Folds");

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
                                    string RndCard = Convert.ToString(rnd.Next(52));
                                    string Card = GetCard(RndCard);
                                    bool Check = UsedCard(Card);

                                    if (Check == false)
                                    {
                                        ComputerHand.Add(Card);
                                    }
                                }
                            }
                        }

                        //Display My New Hand
                        consoleView.Text = "";
                        bool DrawMyFinalHand = DisplayHand("MyHand");

                        //Evaluate My Hand
                        string MyHandName = EvaluateHand("MyHand");
                        consoleView.Append((Char)10 + MyHandName);

                        //Display Computers Hand
                        consoleView.Append((Char)10 + "");
                        consoleView.Append((Char)10 + "Computer's Hand");
                        bool DrawComputerFinalHand = DisplayHand("ComputerHand");

                        //Display Cards
                        consoleView.Append((Char)10 + " " + TL + H + H + H + H + TR + "  " + TL + H + H + H + H + TR + "  " + TL + H + H + H + H + TR + "  " + TL + H + H + H + H + TR + "  " + TL + H + H + H + H + TR);
                        consoleView.Append((Char)10 + "" + TopD.ToString());
                        consoleView.Append((Char)10 + "" + MiddleD.ToString());
                        consoleView.Append((Char)10 + "" + BottomD.ToString());
                        consoleView.Append((Char)10 + " " + BL + H + H + H + H + BR + "  " + BL + H + H + H + H + BR + "  " + BL + H + H + H + H + BR + "  " + BL + H + H + H + H + BR + "  " + BL + H + H + H + H + BR);

                        //Evaluate Computer Final Hand
                        string ComputerFinalHandName = EvaluateHand("ComputerHand");
                        consoleView.Append((Char)10 + ComputerFinalHandName);
                        long ComputerFinlaHandValue = HandValue;

                        //Deturmin Winner
                        if (MyHandValue > ComputerFinlaHandValue)
                        {
                            consoleView.Append((Char)10 + "");
                            consoleView.Append((Char)10 + "You Win!");
                            Money = Money + Bet;

                            if (Sound == true)
                            {
                                Beep1.Start();
                            }

                        }
                        else
                        {
                            consoleView.Append((Char)10 + "");
                            consoleView.Append((Char)10 + "Computer Wins");
                            Money = Money - Bet;

                            if (Sound == true)
                            {
                                Beep2.Start();
                            }

                        }
                    }
                        Numbers.Text = "";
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
            switch1.CheckedChange += delegate (object sender, CompoundButton.CheckedChangeEventArgs e) {

                if (switch1B == false)
                { switch1B = true; }
                else
                { switch1B = false; }
            };

            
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


            // switch1.Toggle();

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

        public static bool CheckButtons(string Card)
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
            Top1.Append(V + Suit + "  " + Face + V + " ");
            Ten = HandArray[0].Contains("T");
            if (Ten == true)
            {
                Middle1.Append(V + " " + "10" + " " + V + " ");
            }
            else
            {
                Middle1.Append(V + " " + HandArray[0] + " " + V + " ");
            }
            Bottom1.Append(V + Face + "  " + Suit + V + " ");

            //Card2
            Suit = GetSuit(HandArray[1]);
            Face = GetFace(HandArray[1]);
            Top2.Append(V + Suit + "  " + Face + V + " ");
            Ten = HandArray[1].Contains("T");
            if (Ten == true)
            {
                Middle2.Append(V + " " + "10" + " " + V + " ");
            }
            else
            {
                Middle2.Append(V + " " + HandArray[1] + " " + V + " ");
            }
            Bottom2.Append(V + Face + "  " + Suit + V + " ");

            //Card3
            Suit = GetSuit(HandArray[2]);
            Face = GetFace(HandArray[2]);
            Top3.Append(V + Suit + "  " + Face + V + " ");
            Ten = HandArray[2].Contains("T");
            if (Ten == true)
            {
                Middle3.Append(V + " " + "10" + " " + V + " ");
            }
            else
            {
                Middle3.Append(V + " " + HandArray[2] + " " + V + " ");
            }
            Bottom3.Append(V + Face + "  " + Suit + V + " ");

            //Card4
            Suit = GetSuit(HandArray[3]);
            Face = GetFace(HandArray[3]);
            Top4.Append(V + Suit + "  " + Face + V + " ");
            Ten = HandArray[3].Contains("T");
            if (Ten == true)
            {
                Middle4.Append(V + " " + "10" + " " + V + " ");
            }
            else
            {
                Middle4.Append(V + " " + HandArray[3] + " " + V + " ");
            }
            Bottom4.Append(V + Face + "  " + Suit + V + " ");

            //Card5
            Suit = GetSuit(HandArray[4]);
            Face = GetFace(HandArray[4]);
            Top5.Append(V + Suit + "  " + Face + V + " ");
            Ten = HandArray[4].Contains("T");
            if (Ten == true)
            {
                Middle5.Append(V + " " + "10" + " " + V + " ");
            }
            else
            {
                Middle5.Append(V + " " + HandArray[4] + " " + V + " ");
            }
            Bottom5.Append(V + Face + "  " + Suit + V + " ");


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

            string HandName = "";
            HandValue = 0;
            long Bonus = 0;
            string[] HandArray = { "" };
            bool IsFlush = false;

            //Which Hand
            if (Hand == "MyHand")
            { HandArray = MyHand.ToArray(); }
            else if (Hand == "ComputerHand")
            { HandArray = ComputerHand.ToArray(); }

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


            //Check Pairs, Three and Four of a kind
            if (C2 > 1)
            { if (C2 == 2) { HandName = " Pair of 2s" + HandName; Bonus = 200000000000; } if (C2 == 3) { HandName = " Three of a Kind 2s" + HandName; Bonus = 20000000000000; } if (C2 == 4) { HandName = HandName + " Four of a Kind 2s"; } }
            if (C3 > 1)
            { if (C3 == 2) { HandName = " Pair of 3s" + HandName; Bonus = 200500000000; } if (C3 == 3) { HandName = " Three of a Kind 3s" + HandName; Bonus = 20050000000000; } if (C3 == 4) { HandName = HandName + " Four of a Kind 3s"; } }
            if (C4 > 1)
            { if (C4 == 2) { HandName = " Pair of 4s" + HandName; Bonus = 201000000000; } if (C4 == 3) { HandName = " Three of a Kind 4s" + HandName; Bonus = 20100000000000; } if (C4 == 4) { HandName = HandName + " Four of a Kind 4s"; } }
            if (C5 > 1)
            { if (C5 == 2) { HandName = " Pair of 5s" + HandName; Bonus = 201500000000; } if (C5 == 3) { HandName = " Three of a Kind 5s" + HandName; Bonus = 20150000000000; } if (C5 == 4) { HandName = HandName + " Four of a Kind 5s"; } }
            if (C6 > 1)
            { if (C6 == 2) { HandName = " Pair of 6s" + HandName; Bonus = 202000000000; } if (C6 == 3) { HandName = " Three of a Kind 6s" + HandName; Bonus = 20200000000000; } if (C6 == 4) { HandName = HandName + " Four of a Kind 6s"; } }
            if (C7 > 1)
            { if (C7 == 2) { HandName = " Pair of 7s" + HandName; Bonus = 202500000000; } if (C7 == 3) { HandName = " Three of a Kind 7s" + HandName; Bonus = 20250000000000; } if (C7 == 4) { HandName = HandName + " Four of a Kind 7s"; } }
            if (C8 > 1)
            { if (C8 == 2) { HandName = " Pair of 8s" + HandName; Bonus = 203000000000; } if (C8 == 3) { HandName = " Three of a Kind 8s" + HandName; Bonus = 20300000000000; } if (C8 == 4) { HandName = HandName + " Four of a Kind 8s"; } }
            if (C9 > 1)
            { if (C9 == 2) { HandName = " Pair of 9s" + HandName; Bonus = 203500000000; } if (C9 == 3) { HandName = " Three of a Kind 9s" + HandName; Bonus = 20350000000000; } if (C9 == 4) { HandName = HandName + " Four of a Kind 9s"; } }
            if (CT > 1)
            { if (CT == 2) { HandName = " Pair of 10s" + HandName; Bonus = 204000000000; } if (CT == 3) { HandName = " Three of a Kind 10s" + HandName; Bonus = 20400000000000; } if (CT == 4) { HandName = HandName + " Four of a Kind 10s"; } }
            if (CJ > 1)
            { if (CJ == 2) { HandName = " Pair of Jacks" + HandName; Bonus = 204500000000; } if (CJ == 3) { HandName = " Three of a Kind Jacks" + HandName; Bonus = 20450000000000; } if (CJ == 4) { HandName = HandName + "Four of a Kind Jacks"; } }
            if (CQ > 1)
            { if (CQ == 2) { HandName = " Pair of Queens" + HandName; Bonus = 205000000000; } if (CQ == 3) { HandName = " Three of a Kind Queens" + HandName; Bonus = 20500000000000; } if (CQ == 4) { HandName = HandName + " Four of a Kind Queens"; } }
            if (CK > 1)
            { if (CK == 2) { HandName = " Pair of Kings" + HandName; Bonus = 205500000000; } if (CK == 3) { HandName = " Three of a Kind Kings" + HandName; Bonus = 20550000000000; } if (CK == 4) { HandName = HandName + " Four of a Kind Kings"; } }
            if (CA > 1)
            { if (CA == 2) { HandName = " Pair of Aces" + HandName; Bonus = 206000000000; } if (CA == 3) { HandName = " Three of a Kind Aces" + HandName; Bonus = 20600000000000; } if (CA == 4) { HandName = HandName + " Four of a Kind Aces"; } }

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
                HandName = " Full House," + HandName; HandValue = HandValue + 700000000000000000;
            }

            //Full House
            string FourPattern = @"Four of a";
            int FourOfKind = Regex.Matches(HandName, FourPattern).Count;
            if (FourOfKind == 1)
            {
                HandValue = HandValue + 800000000000000000 + Bonus;
            }

            //Check for Flush
            if (CC == 5 || CD == 5 || CH == 5 || CS == 5)
            { IsFlush = true; }
            if (IsFlush == true)
            { HandName = HandName + " Flush"; HandValue = HandValue + 600000000000000000; }

            //Check for Stright
            string Stright = Convert.ToString(CA) + Convert.ToString(CK) + Convert.ToString(CQ) + Convert.ToString(CJ) + Convert.ToString(CT) + Convert.ToString(C9) + Convert.ToString(C8) + Convert.ToString(C7) + Convert.ToString(C6) + Convert.ToString(C5) + Convert.ToString(C4) + Convert.ToString(C3) + Convert.ToString(C2) + Convert.ToString(CA) + "00000";
            bool IsStright = Stright.Contains("11111");
            if (IsStright == true)
            { HandName = HandName + " Stright"; HandValue = HandValue = HandValue + 500000000000000000; }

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

            HandName = HandName.Trim();
            return HandName;
        }

        public static int SetDifficulty()
        {
            try
            {
                string DiffSettingString = DiffSettingStringG;
                DiffSettingString = Regex.Match(DiffSettingString, @"\d+").Value;

                if (DiffSettingString == "")
                {
                    Difficulty = 0;
                }
                else
                {
                    Difficulty = Convert.ToInt32(DiffSettingString);
                }

                if (Difficulty > 0 && Difficulty <= 5)
                {
                    // Difficulty = Difficulty + 1;
                }
                else
                {
                    Difficulty = 0;
                }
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

            string Trophies = " \u263B";

            if (Money > 10000)
            {
                Trophies = Trophies + " \u00A2";
            }
            if (Money > 50000)
            {
                Trophies = Trophies + " \u0024";
            }
            if (Money > 100000)
            {
                Trophies = Trophies + " \u00A3";
            }
            if (Money > 1000000)
            {
                Trophies = Trophies + " \u00A5";
            }
            if (Money > 1000000000)
            {
                Trophies = Trophies + " \u00A7";
            }

            return Trophies;
        }
    }

}


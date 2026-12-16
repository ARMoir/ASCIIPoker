# ASCIIPoker — modern Android

Native .NET 10 for Android port of the original Xamarin.Android application.
The original project and APK are unchanged. This project preserves the existing
C# poker implementation, Tandy typeface, sound effects and launcher artwork.
Legacy Google ads and Xamarin.Essentials were removed; sound preferences use
Android shared preferences. No network permissions are requested.

- Android 6.0+ (API 23), target Android 16 (API 36).
- ARM64 APK, version 2.3.9 (68).
- Package ID: com.asciipoker.asciipoker.
- Download `ASCIIPoker.apk` from [the latest GitHub release](https://github.com/ARMoir/ASCIIPoker/releases/latest) (sign in if required). The Actions artifact ZIP remains available as a fallback.
- CI uses a debug signing key for testing. It is not a durable release key;
  uninstall an older differently signed build before installing (this erases
  its local game data). For future releases use a dedicated signing key stored
  in Actions secrets, not the historical keystore committed to this repository.

Local build: install .NET 10, Android workload, Android API 36 SDK and JDK 21,
then run `dotnet build ASCIIPoker.Android/ASCIIPoker.Android.csproj -c Release -t:SignAndroidPackage -r android-arm64`.
The APK is under bin/Release. Device testing remains necessary (layout, audio,
deal/bet/draw/fold, preferences and balance persistence).

## 2.2.1 layout update

Replace display-height allocations with measured-width/height font fitting, equal-weight card rows, intrinsic text heights and a scrollable game area. Betting and action controls stay visible below the game content. The layout recalculates when window size changes. Device validation is still required.

## Rolling GitHub releases

Each successful master build publishes a new release using a stable asset name
(`ASCIIPoker.apk`) and `SHA256SUMS`. CI stages a draft, verifies both uploaded
assets byte-for-byte, publishes it as latest, verifies the download, then
prunes only previous automated `asciipoker-build-*` releases and their tags.
Manual releases and historical source/APK files are retained. The repository
is private, so downloads require authorized GitHub access. Builds continue
using CI test signing; a persistent signing key is needed for seamless updates.

## 2.2.2 card alignment

Keep the original Tandy text cards and game logic. Face-up card lines now
have the same visible column count as their borders, with redundant trailing
spaces removed; all ten card views align text from the same left edge. Font
fitting measures representative face and back lines with additional margin,
while keeping the 2.2.1 controls and message sizes. Verify face-up and hidden
cards, selection colors, and welcome text on an Android device.

## 2.2.3 poker scoring corrections

Keep the original EvaluateHand count, name, regex and numeric category logic. Pair bonuses double their rank component (500 million × 2^rank index) so the higher pair always dominates the lower pair; trip bonuses increase by 5 trillion per rank, more than the entire pair-bonus range; quad bonuses increase by 500 million per rank, more than any kicker. A-2-3-4-5 loses its ace-high bonus and is named five-high, including when suited. Equal scores produce a draw with no balance change, and showdown explicitly saves the evaluated player's score before evaluating the computer. No change to the original source tree or pre-ai archive. No change to computer difficulty or betting rules otherwise.

Run `python3 tests/test_hand_ranking.py` with .NET 10 installed. It extracts the actual C# evaluator into a temporary console project, independently ranks every valid five-card rank multiset and flush variant, and checks all 7,462 distinct strengths for strictly increasing scores, correct labels for ace-low/royal flushes and order/suit invariance. CI runs this before building the APK. Device testing remains necessary.

## 2.3.0 Texas Hold'em

Open **Texas Hold'em** in the overflow menu. Back returns to the original five-card Draw game without changing its hand or saved balance. Hold'em is an offline heads-up fixed-limit game with separate play credits (persistent as of 2.3.9), rotating dealer, 5/10 blinds, 10/20 bets, one raise per street, and automatic credit refill when fewer than 120 credits remain at the next deal. No all-ins, side pots, real money, or multiplayer. CPU uses only its own cards and visible community cards. Flop, turn and river are dealt from one shuffled deck; the original evaluator compares all five-card combinations, including board-only ties. The new mode reuses the original layout, Tandy font and card art; it does not yet use the Draw sound effects. Existing CI tests now also cover the Hold'em evaluator and betting flow. Device validation is still required.

## 2.3.1 Live Hold'em hand names

The bottom text shows the player's current made hand from the dealt hole cards and revealed board. Pre-flop displays a pair or high card; flop through river use the existing best-five evaluator. At the end both hands and the winner (or split pot) are displayed. As of 2.3.5, after a fold the CPU cards and hand name remain hidden; the winner is determined by the fold, not by comparing hand strength. No undealt community cards are exposed.

## 2.3.2 Hold'em menu and sound

Hold'em now inflates the existing action-bar menu, with 5 Card Draw to return to the original game, About, Exit, and the original sound action. The Sound preference is shared with Draw and persisted in the existing preferences. Deal, street changes, betting and hand endings use the bundled Tandy beeps. Audio is paused when leaving the activity and released on destruction. Device validation of the menu and audio remains necessary.

## 2.3.3 Hold'em table layout

The player's two cards stay at the top, the community cards remain in the middle, and the CPU's cards now have their own row near the bottom above the hand descriptions. A Tandy-font ASCII dealer button marked D moves between the two rows as the dealer rotates. The scroll area fills available height, with an expandable spacer on tall displays and scrolling on smaller screens. Existing Draw layout and game rules are unchanged. Device testing remains necessary.

## 2.3.4 Compact Hold'em table

Remove the expandable middle spacer and use a fixed 8dp gap before the CPU label. Preserve the three separate card rows and scrolling. Replace the dealer marker with a five-line, nine-column ASCII chip with patterned edges and a central D; size it independently to prevent wrapping. No poker logic or Draw layout changes. Android device validation is still required.

## 2.3.5 Hold'em fold privacy

Reveal CPU cards and hand name only at showdown. A fold by either side keeps the CPU cards face down and preserves the player's current hand description and winner message. Regression tests cover either player folding on all four streets and the existing showdown behavior. No changes to Draw or betting rules.

## 2.3.6 Simple dealer marker

Replace the multiline ASCII chip with a single orange `(D)` in the existing Tandy typeface, slightly enlarged and centered beside the current dealer's cards. Dealer rotation, table spacing and game logic are unchanged.

## 2.3.7 Hold'em kicker descriptions

Live and showdown names now include the relevant kicker ranks from the best five cards in descending order. Pre-flop unpaired cards show the lower hole card; flushes list their lower tie-break ranks, and straights, full houses and straight flushes have no kicker suffix. No scoring or Draw changes. Tests cover the reported queen-high showdown and other hand categories.

## 2.3.8 Showdown-only kicker descriptions

Keep live and folded hand names concise. Both hands show the relevant kicker or flush tie-break ranks only at showdown. Scoring and the original Draw game are unchanged; the regression test covers the same queen-high river before and after showdown.

## 2.3.9 Persistent Hold'em credits and trophies

Save available play credits and the last dealer position in separate Android shared preferences after each deal or action, including CPU responses. Reopening starts a fresh hand with the saved balance; leaving an unfinished hand forfeits committed credits. The first launch starts with 1,000 credits and the existing refill rule is unchanged. The header shows the original cumulative trophy symbols using the current Hold'em balance and the exact original Draw thresholds. Draw's money.txt and behavior are unchanged. Tests cover reconstructed sessions, zero balance/refill, abandoned hands, dealer rotation and trophy boundaries; Android preference persistence requires device validation.

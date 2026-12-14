namespace RCDragManagerProd.WPF.ViewModels
{
    /// <summary>A row in the pairings (bracket) list — either a round header or a match.</summary>
    public sealed class PairingDisplayRow
    {
        public bool IsHeader { get; set; }
        public string HeaderText { get; set; }
        public string MatchLabel { get; set; }
        public string Driver1 { get; set; }
        public string Driver2 { get; set; }
        public bool Bye1 { get; set; }
        public bool Bye2 { get; set; }
    }

    /// <summary>A row in the winners (results) list — either a round header or a result.</summary>
    public sealed class WinnerDisplayRow
    {
        public bool IsHeader { get; set; }
        public string HeaderText { get; set; }
        public string MatchLabel { get; set; }
        public string Winner { get; set; }
        public string Loser { get; set; }
        public int MatchId { get; set; }
    }

    /// <summary>A row in the console driver list.</summary>
    public sealed class ConsoleDriverRow
    {
        public int DriverId { get; set; }
        public string Name { get; set; }
        public string DriverName { get; set; }
        public string CarName { get; set; }
        public string QualText { get; set; }

        /// <summary>Display form — an em dash when the driver has no dial-in.</summary>
        public string DialInText { get; set; }

        /// <summary>
        /// Edit form of the same value: the bare number, or empty when unset, so the
        /// operator isn't editing around a "—" placeholder (#416).
        /// </summary>
        public string DialInEdit { get; set; }
    }
}

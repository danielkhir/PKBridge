using System.Text.RegularExpressions;

using PKHeX.Core;

namespace PKBridge;


public class SaveSummary
{
    private readonly GameStrings Strings;
    public Guid ID { get; set; }
    public string Version { get; set; }
    public byte Generation { get; set; }
    public byte Gender { get; set; }
    public string OT { get; set; }
    public uint TID { get; set; }
    public uint SID { get; set; }
    public int PlayedHours { get; set; }
    public int PlayedMinutes { get; set; }
    public int PlayedSeconds { get; set; }
    public uint SecondsToStart { get; set; }
    public uint SecondsToFame { get; set; }
    public uint Money { get; set; }
    public int SeenCount { get; set; }
    public int CaughtCount { get; set; }
    public ushort MaxSpeciesID { get; set; }
    public decimal PercentSeen { get; set; }
    public decimal PercentCaught { get; set; }

    public SaveSummary(SaveFile saveFile, GameStrings Strings)
    {
        this.ID = Guid.NewGuid();
        this.Strings = Strings;

        #region Metadata
        this.Version = Get(Strings.gamelist, (int)saveFile.Version);
        this.Generation = saveFile.Generation;
        #endregion

        #region Player Info
        this.Gender = saveFile.Gender;
        this.OT = saveFile.OT;
        this.TID = saveFile.DisplayTID;
        this.SID = saveFile.DisplaySID;
        this.PlayedHours = saveFile.PlayedHours;
        this.PlayedMinutes = saveFile.PlayedMinutes;
        this.PlayedSeconds = saveFile.PlayedSeconds;
        this.SecondsToStart = saveFile.SecondsToStart;
        this.SecondsToFame = saveFile.SecondsToFame;
        this.Money = saveFile.Money;
        #endregion

        #region Pokedex
        this.CaughtCount = saveFile.CaughtCount;
        this.SeenCount = saveFile.SeenCount;
        this.MaxSpeciesID = saveFile.MaxSpeciesID;
        this.PercentCaught = saveFile.PercentCaught;
        this.PercentSeen = saveFile.PercentSeen;
        #endregion
    }

    /// <summary>
    /// Safely fetches the string from the array.
    /// </summary>
    /// <param name="arr">Array of strings</param>
    /// <param name="val">Index to fetch</param>
    /// <returns>Null if array is null</returns>
    private static string Get(IReadOnlyList<string> arr, int val) => (uint)val < arr.Count ? arr[val] : string.Empty;
}

public record SaveRecord(SaveSummary s)
{
    public Guid ID => s.ID;
    public string Version => s.Version;
    public byte Generation => s.Generation;
    public byte Gender => s.Gender;
    public string OT => s.OT;
    public uint TID => s.TID;
    public uint SID => s.SID;
    public int PlayedHours => s.PlayedHours;
    public int PlayedMinutes => s.PlayedMinutes;
    public int PlayedSeconds => s.PlayedSeconds;
    public uint SecondsToStart => s.SecondsToStart;
    public uint SecondsToFame => s.SecondsToFame;
    public uint Money => s.Money;
    public int SeenCount => s.SeenCount;
    public int CaughtCount => s.CaughtCount;
    public ushort MaxSpeciesID => s.MaxSpeciesID;
    public decimal PercentSeen => s.PercentSeen;
    public decimal PercentCaught => s.PercentCaught;

}
public class PKMSummary : EntitySummary
{
    public new string Species { get; set; }
    public new string Nature { get; set; }
    public new string Ability { get; set; }
    public new string Move1 { get; set; }
    public new string Move2 { get; set; }
    public new string Move3 { get; set; }
    public new string Move4 { get; set; }
    public new string HeldItem { get; set; }
    public new string Ball { get; set; }
    public new string Form { get; set; }
    public byte FormID { get; set; }
    public ushort SpeciesID { get; set; }
    public string FullSlug { get; set; }
    public int IVTotal { get; set; }
    public int EVTotal { get; set; }
    public Guid SaveID { get; set; }

    public PKMSummary(PKM pk, GameStrings strings, Guid saveID) : base(pk, strings)
    {
        this.Species = ToSlug(base.Species);
        this.SpeciesID = base.Entity.Species;
        this.Nature = ToSlug(base.Nature);
        this.Ability = ToSlug(base.Ability);
        this.Move1 = ToSlug(base.Move1);
        this.Move2 = ToSlug(base.Move2);
        this.Move3 = ToSlug(base.Move3);
        this.Move4 = ToSlug(base.Move4);
        this.HeldItem = ToSlug(base.HeldItem);
        this.Ball = ToSlug(base.Ball, "Ball");
        this.Form = ToSlug(ShowdownParsing.GetStringFromForm(base.Form, strings, base.Entity.Species, base.Entity.Context), "Form");
        this.FormID = base.Form;
        this.FullSlug = ToSlug($"{this.Species}-{this.Form}");
        this.EVTotal = base.Entity.EVTotal;
        this.IVTotal = base.Entity.IVTotal;
        this.SaveID = saveID;
    }
    static string ToSlug(string input, string attr = "")
    {
        if (string.IsNullOrWhiteSpace(input)) return "none";
        string str = input.ToLower().Trim();

        // replace invalid chars with a space
        str = Regex.Replace(str, @"é", "e");
        str = Regex.Replace(str, @"[^a-z0-9\s-]", "");

        // convert whitespace
        str = Regex.Replace(str, @"\s+", "-").Trim();

        // handle multiple dashes
        str = Regex.Replace(str, @"-+", "-");

        // remove suffixes
        str = Regex.Replace(str, @"-(none)$", "");

        // extra cleaning
        // if (attr == "Ball")
        // {
        //     str = Regex.Replace(str, @"-(ball)$", "");
        // }
        if (attr == "Form")
        {
            str = Regex.Replace(str, @"-(wings|mane)$", "");
            str = Regex.Replace(str, @"\?$", "question");
            str = Regex.Replace(str, @"\!$", "exclamation");
            str = Regex.Replace(str, @"^f$", "-female");
            str = Regex.Replace(str, @"(totem)$", "none");
            str = Regex.Replace(str, @"(pokeball)$", "poke-ball");
        }
        return str;
    }

}

public record PKMRecord(PKMSummary s)
{
    #region IDs
    public string Species => s.Species;
    public ushort SpeciesID => s.SpeciesID;
    public string Form => s.Form;
    public ushort FormID => s.FormID;
    public string FullSlug => s.FullSlug;
    public Guid SaveID => s.SaveID;
    #endregion

    #region Info
    public string Nickname => s.Nickname;
    public string Nature => s.Nature;
    public string Gender => s.Gender;
    public string Ability => s.Ability;
    public string Move1 => s.Move1;
    public string Move2 => s.Move2;
    public string Move3 => s.Move3;
    public string Move4 => s.Move4;
    public string HeldItem => s.HeldItem;
    public string HP => s.HP;
    public string ATK => s.ATK;
    public string DEF => s.DEF;
    public string SPA => s.SPA;
    public string SPD => s.SPD;
    public string SPE => s.SPE;
    public string MetLoc => s.MetLoc;
    public string EggLoc => s.EggLoc;
    public string Ball => s.Ball;
    public string OT => s.OT;
    public string Version => s.Version;
    public string OTLang => s.OTLang;
    public string Legal => s.Legal;
    public string EncounterType => s.EncounterType;
    #endregion

    #region Extraneous
    public string PID => s.PID;
    public int IV_HP => s.IV_HP;
    public int IV_ATK => s.IV_ATK;
    public int IV_DEF => s.IV_DEF;
    public int IV_SPA => s.IV_SPA;
    public int IV_SPD => s.IV_SPD;
    public int IV_SPE => s.IV_SPE;
    public byte Level => s.Level;
    public int EV_HP => s.EV_HP;
    public int EV_ATK => s.EV_ATK;
    public int EV_DEF => s.EV_DEF;
    public int EV_SPA => s.EV_SPA;
    public int EV_SPD => s.EV_SPD;
    public int EV_SPE => s.EV_SPE;
    public int EVTotal => s.EVTotal;
    public int IVTotal => s.IVTotal;
    public bool IsShiny => s.IsShiny;
    public bool IsNicknamed => s.IsNicknamed;
    public int Friendship => s.Friendship;
    public int MetYear => s.MetYear;
    public int MetMonth => s.MetMonth;
    public int MetDay => s.MetDay;
    #endregion

}

namespace Game.Data
{
    /// <summary>The ID and name that every asset made from a sheet entry has.</summary>
    public interface ISheetAsset
    {
        string SheetId { get; set; }

        string SheetName { get; set; }
    }
}

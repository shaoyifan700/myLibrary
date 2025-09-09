class TextBook : LibraryItem
{
    private string publisher;
    public string Publisher { get { return publisher; } }
    public TextBook(int id, string title, string publisher)
        : base(id, title, ItemType.TextBook)
    {
        this.publisher = publisher;
    }
    public override string GetDetails()
    {
        return $"TextBook [Title: {Title}, Publisher: {publisher}]";
    }


}

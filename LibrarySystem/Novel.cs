class Novel : LibraryItem
{
    private string author;


    public string Author { get { return author; } }

    public Novel(int id, string title, string author)
        : base(id, title, ItemType.Novels)
    {
        this.author = author;

    }

    public override string GetDetails()
    {
        return $"Novel [Title: {Title}, Author: {author}]";
    }

}

class Magazine : LibraryItem
{
    private int issueNumber;


    public int IssueNumber { get { return issueNumber; } }

    public Magazine(int id, string title, int issueNumber)
        : base(id, title, ItemType.Magazine)
    {
        this.issueNumber = issueNumber;
    }

    public override string GetDetails()
    {
        return $"Magazine [Title: {Title}, Issue Number: {issueNumber}]";
    }
}
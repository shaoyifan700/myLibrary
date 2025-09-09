class LibraryManager
{
    private List<LibraryItem> catalog = new List<LibraryItem>();
    private List<Member> members = new List<Member>();

    public LibraryItem AddItem(LibraryItem item)
    {
        catalog.Add(item);
        Console.WriteLine("item has been added to the catalog.");
        return null;
    }

    public Member RegisterMember(Member member)
    {
        members.Add(member);
        Console.WriteLine("member has been registered.");
        return null;
    }
    public void ShowCatalog()
    {
        Console.WriteLine("Catalog:");
        foreach (var item in catalog)
        {
            Console.WriteLine(item.GetDetails());
        }
    }

    public LibraryItem? FindItemById(int id)
    => catalog.Find(i => i.Id == id);
    
    public Member? FindMemberByName(string name)
    => members.Find(m => m.Name == name);
}
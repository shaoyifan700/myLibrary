abstract class  LibraryItem
{

    private int id;
    private string title;

    private ItemType type;
    //private static int itemCount = 0;
    public int Id { get { return id; } }
    public string Title { get { return title; } }
    public ItemType Type { get { return type; } }


    public LibraryItem(int id, string title, ItemType type)
    {
        //itemCount++;
        this.id = id;
        this.title = title;
        this.type = type;
    }
    
    public abstract string GetDetails();
}


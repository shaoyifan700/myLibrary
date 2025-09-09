using System;
class Member
{

    private string name;
    public string Name { get { return name; } }

    private List<LibraryItem> borrowedItems = new List<LibraryItem>();
    public List<LibraryItem> BorrowedItems { get { return borrowedItems; } }
    public Member(string name)
    {
        this.name = name;
    }

    public LibraryItem BorrowItem(LibraryItem item)
    {

        if (borrowedItems.Count() >= 3)
        {
            Console.WriteLine("you Cannot borrow more than 3 items.");
            return null;
        }
        else
        {
            borrowedItems.Add(item);
            Console.WriteLine("item has been added to the  list of borrowed books");
            return item;


        }
    }

    public LibraryItem RetrunItems(LibraryItem item)
    {
        if (borrowedItems.Contains(item))
        {
            borrowedItems.Remove(item);
            Console.WriteLine("item has been successfully returned.");
        }
        else
        {
            Console.WriteLine("item not found in the list of borrowed books");
        }
        return item;
    }

    public List<LibraryItem> GetBorrowedItems()
    {
        return borrowedItems;
   }
    
}
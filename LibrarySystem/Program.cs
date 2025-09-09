// See https://aka.ms/new-console-template for more information
using System;
enum ItemType { Novels, Magazine, TextBook }


class Program
{
    static void Main(string[] args)
    {
        LibraryManager library = new LibraryManager();
        library.AddItem(new Novel(1, "To Kill a Mockingbird", "Harper Lee"));
        library.AddItem(new TextBook(2, "Introduction to Algorithms", "MIT Press"));
        library.AddItem(new Magazine(3, "The man is a cake", 207));

        Member member1 = new Member("alice");
        Member member2 = new Member("bob");
        library.RegisterMember(member1);
        library.RegisterMember(member2);

        library.ShowCatalog();

        var item = library.FindItemById(1);
        member1.BorrowItem(item);
        var item2 = library.FindItemById(2);
        member1.BorrowItem(item2);
        var item3 = library.FindItemById(3);
        member1.BorrowItem(item3);

        new Novel(4, "1984", "George Orwell");
        var item4 = library.FindItemById(4);
        member1.BorrowItem(item4);



    }
}

    
    



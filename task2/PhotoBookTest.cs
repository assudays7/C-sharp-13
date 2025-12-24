using System;

namespace task2;



public class PhotoBookTest
{
    public void PhotoBookMain()
    {

        PhotoBook book = new PhotoBook();

        Console.WriteLine(book.GetNumberPages());


        PhotoBook book2 = new PhotoBook(24);

        Console.WriteLine(book2.GetNumberPages());


        BigPhotoBook bgBook = new BigPhotoBook();

        Console.WriteLine(bgBook.GetNumberPages());

    }
}

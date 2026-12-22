// 1. Test constructor mặc định
using bai3_2;

var defaultBook = new Book();
Console.WriteLine($"Default book CurrentPage: {defaultBook.CurrentPage}"); // 1
Console.WriteLine($"Lui tu trang 1: {defaultBook.FlipPageBackward()}");     // False

// 2. Test constructor đầy đủ tham số
var book = new Book(
    author: "Robert C. Martin",
    pages: 3,
    isbn: "978-0132350884",
    title: "Clean Code",
    currentPage: 1
);
Console.WriteLine(book);

// 3. Lật tới liên tục & chặn ở trang cuối
Console.WriteLine($"Lat toi (1->2): {book.FlipPageForward()} | {book}");
Console.WriteLine($"Lat toi (2->3): {book.FlipPageForward()} | {book}");
Console.WriteLine($"Lat toi (3->4 - chan): {book.FlipPageForward()} | {book}"); // False

// 4. Lật lùi liên tục & chặn ở trang 1
Console.WriteLine($"Lat lui (3->2): {book.FlipPageBackward()} | {book}");
Console.WriteLine($"Lat lui (2->1): {book.FlipPageBackward()} | {book}");
Console.WriteLine($"Lat lui (1->0 - chan): {book.FlipPageBackward()} | {book}"); // False

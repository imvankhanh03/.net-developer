using System;
using System.Collections.Generic;
using System.Text;

namespace bai3_2
{
    internal class Book
    {
        public string Author { get; private set; } = string.Empty;
        public int Pages { get; private set; }
        public string Isbn { get; private set; } = string.Empty;
        public string Title { get; private set; } = string.Empty;
        public int CurrentPage { get; private set; }

        // Constructor mặc định: thiết kế lập trang hiện tại là 1
        public Book()
        {
            CurrentPage = 1;
        }

        // Constructor đầy đủ tham số
        public Book(string author, int pages, string isbn, string title, int currentPage = 1)
        {
            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException("Tac gia khong duoc de trong.", nameof(author));
            if (pages <= 0)
                throw new ArgumentException(nameof(pages), "So trang phai lon hon 0.");
            if (string.IsNullOrWhiteSpace(isbn))
                throw new ArgumentException("ISBN khong duoc de trong.", nameof(isbn));
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Tieu de khong duoc de trong.", nameof(title));

            Author = author.Trim();
            Pages = pages;
            Isbn = isbn.Trim();
            Title = title.Trim();

            SetCurrentPage(currentPage);
        }

        public void SetCurrentPage(int page)
        {
            if(Pages <= 0)
            {
                CurrentPage = Math.Max(1, page);
                return;
            }
            if (page < 1 || page > Pages)
                throw new ArgumentOutOfRangeException(nameof(page), $"Trang phai nam trong khoang 1...{Pages}.");
            CurrentPage = page;
        }

        // Lật sang trang kế tiếp (tiến)
        public bool FlipPageForward()
        {
            if (Pages <= 0 || CurrentPage >= Pages)
                return false;

            CurrentPage++;
            return true;
        }

        // Lật sang trang trước đó (lùi)
        public bool FlipPageBackward()
        {
            if (CurrentPage <= 1)
                return false;

            CurrentPage--;
            return true;
        }

        public override string ToString()
         => $"\"{Title}\" - {Author} (ISBN: {Isbn}) | Trang {CurrentPage}/{Pages}";
    }
}

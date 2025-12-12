var library = new Library
{
    // Создаём библиотеку с массивом из 5 книг
    books = new Book[5],
};

// Заполнение массива книгами
library.books[0] = new Book { name = "test",      year = 1929, status = true };
library.books[1] = new Book { name = "testBook2", year = 1930, status = true };
library.books[2] = new Book { name = "testBook3", year = 1931, status = true };
library.books[3] = new Book { name = "testBook4", year = 1932, status = true };
library.books[4] = new Book { name = "testBook5", year = 1933, status = false }; // книга занята

// Вывод длины названия каждой книги (пример использования данных)
foreach (var b in library.books)
{
    Console.WriteLine(b.name.Length);
}

// Показ всех книг в библиотеке
library.ShowAllBook();

// Попытка взять книгу
library.TakeBook("testBook3");
library.ShowAllBook();

// Показать все занятые книги
library.BusyBook();

// Вернуть книгу обратно в библиотеку
library.ReturnBook("testBook3");
library.ShowAllBook();

// Ещё раз проверить занятые книги
library.BusyBook();


// -------------------- Класс Library (Библиотека) --------------------

class Library
{
    // Обязательное поле — массив книг
    public required Book[] books;

    // Метод выводит список всех книг с их статусом
    public void ShowAllBook()
    {
        foreach (var book in books)
        {
            // Определяем текст статуса
            string statusInfo = book.status ? "В наличии" : "Занято";

            Console.WriteLine($"{book.name} ({book.year} - Статус: {statusInfo})");
        }
    }

    // Метод для "взятия" книги по названию
    public void TakeBook(string name)
    {
        foreach (var book in books)
        {
            // Если название совпало
            if (book.name == name)
            {
                // Проверяем, не занята ли книга
                if (!book.status)
                {
                    Console.WriteLine("Книга занята");
                    return;
                }

                // Меняем статус — теперь книга занята
                book.status = false;
                Console.WriteLine($"Ты взял книгу {book.name}");
                return;
            }
        }

        // Если книга не найдена
        Console.WriteLine("Книга не найдена");
        return;
    }

    // Метод возврата книги
    public void ReturnBook(string name)
    {
        foreach (var book in books)
        {
            if (book.name == name)
            {
                // Если книга уже была возвращена ранее
                if (book.status)
                {
                    Console.WriteLine("Книга уже в библиотеке");
                    return;
                }

                // Меняем статус — книга снова доступна
                book.status = true;
                Console.WriteLine($"Вы вернули книгу {book.name}");
                return;
            }
        }

        Console.WriteLine("Книга не найдена");
        return;
    }

    // Метод вывода всех занятых книг
    public void BusyBook()
    {
        var busyBook = new List<string>();

        // Сохраняем названия всех занятых книг в список
        foreach (var book in books)
        {
            if (book.status == false) // если книга занята
            {
                busyBook.Add(book.name);
            }
        }

        Console.WriteLine("Занятые книги:");

        // Вывод всех названий занятых книг
        foreach (var busy in busyBook)
        {
            Console.WriteLine(busy);
        }
    }
}


// -------------------- Класс Book (Книга) --------------------

class Book
{
    // Название книги
    public required string name;

    // Год издания
    public int year;

    // Статус: true — книга доступна, false — занята
    public bool status;
}

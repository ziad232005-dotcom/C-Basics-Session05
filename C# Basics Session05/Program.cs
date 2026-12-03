using C__Basics_Session05;
using System;

namespace C__Basics_Session02
{
   

    internal class Program
    {
        static void Main(string[] args)
        {

            Book book = new Book();


            #region Question 01

            // 01. Private Access Modifier =>  بتسمح الوصول للمتغير من جوه الـ Class بس مش من بره الـ Class

           // Console.WriteLine(book.password); // This line will cause a compilation error because 'password' is a private field and cannot be accessed from outside the 'Book' class.

            #endregion


            #region Question 02

            // 02. Internal Access Modifier  => بتسمح الوصول للمتغير من اي  مكان داخل ال assembly  بس مش من بره ال assembly

            Console.WriteLine(book.copiesInStock); // This line will work because 'copiesInStock' is an internal field and can be accessed within the same assembly.

            #endregion


            #region Question 03

            // 03. Public Access Modifier =>متاح من خارج الـ Class والـ Assembly أيضاً

            book.Title = "Clean Code";

            Console.WriteLine(book.Title);// This line will work because 'Title' is a public field and can be accessed from anywhere.

            #endregion


            #region Question 04

            // 04. Enum and Property

            book.Genre = Genre.Science;

            Console.WriteLine(book.Genre);

            #endregion


            #region Question 05

            // 05. Enum to Integer

            Console.WriteLine((int)Genre.Fiction);

            Console.WriteLine((int)Genre.NonFiction);

            Console.WriteLine((int)Genre.Science);

            #endregion


            #region Question 06

            // 06. Integer to Enum

            int genreNumber = 1;

            Genre convertedGenre = (Genre)genreNumber;

            Console.WriteLine(convertedGenre);

            #endregion


            #region Question 07

            // 07. Enum to String

            Genre genreValue = Genre.Fiction;

            string genreString = genreValue.ToString();

            Console.WriteLine(genreString);

            #endregion


            #region Question 08

            // 08. String to Enum using Enum.Parse()

            string genreText = "Science";

            Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);

            Console.WriteLine(parsedGenre);

            #endregion


            #region Question 09

            // 09. Enum.TryParse()

            string invalidGenreText = "Mystery";

            if (Enum.TryParse<Genre>(invalidGenreText, out Genre tryGenre))
            {
                Console.WriteLine(tryGenre);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }

            #endregion

        }
    }
}
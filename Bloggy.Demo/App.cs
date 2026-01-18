using System;
using System.Collections.Generic;
using System.Data;
using Bloggy.Demo.Domain;

namespace Bloggy.Demo
{
    public class App
    {
        DataAccess _dataAccess = new DataAccess();

        public void Run()
        {
            PageMainMenu();
        }

        private void PageMainMenu()
        {
            bool running = true;

            while (running)
            {
                Header("Main menu");
                ShowAllBlogPostsBrief();
                Console.WriteLine("Select task?");
                Console.WriteLine("a) Main menu.");
                Console.WriteLine("b) Update a blog post.");
                Console.WriteLine("c) Add a blog post.");
                Console.WriteLine("d) Delete a post.");

                Console.Write("Type your command: ");
                //ConsoleKey command = Console.ReadKey(true).Key;
                string command = Console.ReadLine();

                switch (command)
                {
                    case "a":
                        ShowAllBlogPostsBrief();
                        break;

                    case "b":
                        PageUpdatePost();
                        break;

                    case "c":
                        PageAddPost();
                        break;

                    case "d":
                        PageDeletePost();
                        break;

                    case "e":
                        running = false;
                        break;
                }
            }

            
        }

        private void PageUpdatePost()
        {
            Header("Update");

            ShowAllBlogPostsBrief();

            Write("Which blog post do you want to update? Write the id of the post: ");

            int postId = int.Parse(Console.ReadLine());

            BlogPost blogpost = _dataAccess.GetPostById(postId);

            WriteLine("Current title is: " + blogpost.Title);

            Write("Enter new title: ");

            string newTitle = Console.ReadLine();

            blogpost.Title = newTitle;

            _dataAccess.UpdateBlogPost(blogpost);

            Write("Blog post is updated.");
            Console.ReadKey();
            PageMainMenu();
        }

        private void ShowAllBlogPostsBrief()
        {
            List<BlogPost> list = _dataAccess.GetAllBlogPostsBrief();

            foreach (BlogPost bp in list)
            {
                WriteLine(bp.Id.ToString().PadRight(5) + bp.Title.PadRight(50) + bp.Author.PadRight(20));
            }
            WriteLine();
        }

        private void PageAddPost()
        {
            Console.Write("Type the id: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Type the name of the author: ");
            string Author = Console.ReadLine();
            Console.Write("Type the title: ");
            string Title = Console.ReadLine();

            _dataAccess.AddPost(id, Author, Title);

            Console.WriteLine("Post added!");
            Console.ReadKey();
        }

        private void PageDeletePost()
        {
            Console.Write("Type the id of the post to delete: ");
            int id = int.Parse(Console.ReadLine());

            bool deleted = _dataAccess.DeletePost(id);

            if (deleted)
                Console.WriteLine("Post deleted!");
            else
                Console.WriteLine("No post found with that Id.");

            Console.ReadKey();
        }
        private void Header(string text)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine(text.ToUpper());
            Console.WriteLine();
        }

        private void WriteLine(string text = "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(text);
        }

        private void Write(string text)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(text);
        }
    }
}

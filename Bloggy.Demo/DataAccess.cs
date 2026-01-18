using Bloggy.Demo.Domain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace Bloggy.Demo
{
    public class DataAccess
    {
        private const string connectionString = "Server=(localdb)\\mssqllocaldb; Database=BlogPostDemo; Trusted_Connection=true; Integrated Security=True";
        //private const string connectionString = @"Server=(localdb)\mssqllocaldb; Database=BlogPostDemo";

        //public List<BlogPost> GetAllBlogPostsBrief()
        //{
        //    var sql = @"SELECT [Id], [Author], [Title]
        //                FROM BlogPost";

        //    using (SqlConnection connection = new SqlConnection(conString))
        //    using (SqlCommand command = new SqlCommand(sql, connection))
        //    {
        //        connection.Open();

        //        SqlDataReader reader = command.ExecuteReader();

        //        var list = new List<BlogPost>();

        //        while (reader.Read())
        //        {
        //            var bp = new BlogPost
        //            {
        //                Id = reader.GetSqlInt32(0).Value,
        //                Author = reader.GetSqlString(1).Value,
        //                Title = reader.GetSqlString(2).Value
        //            };
        //            list.Add(bp);
        //        }

        //        return list;

        //    }
        //}

        public List<BlogPost> GetAllBlogPostsBrief()
        {
            string sqlString = "SELECT Id, Author, Title FROM posts";

            //string sqlString = "CREATE TABLE posts(id INT PRIMARY KEY, Author VARCHAR(100), Title VARCHAR(100))";

            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(sqlString, connection);
            connection.Open();

            SqlDataReader reader = command.ExecuteReader();
            List<BlogPost> blogPosts = new List<BlogPost>();

            while (reader.Read())
            {
                BlogPost post = new BlogPost
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Author = reader["Author"].ToString(),
                    Title = reader["Title"].ToString()
                };

                blogPosts.Add(post);
            }

            reader.Close();
            connection.Close();

            return blogPosts;
        }

        public BlogPost GetPostById(int postId)
        {
            string sqlString = "SELECT Id, Author, Title FROM posts WHERE Id = @Id";

            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(sqlString, connection);
            command.Parameters.AddWithValue("@Id", postId);

            connection.Open();
            SqlDataReader reader = command.ExecuteReader();

            BlogPost post = null;

            if (reader.Read())
            {
                post = new BlogPost
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Author = reader["Author"].ToString(),
                    Title = reader["Title"].ToString()
                };
            }

            reader.Close();
            connection.Close();

            return post;
        }

        public void UpdateBlogPost(BlogPost blogPost)
        {
            string sqlString = "UPDATE posts SET Title = @Title WHERE Id = @Id";

            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(sqlString, connection);
            command.Parameters.AddWithValue("@Id", blogPost.Id);
            command.Parameters.AddWithValue("@Title", blogPost.Title);

            connection.Open();
            command.ExecuteNonQuery();
            connection.Close();
        }

        public void AddPost(int id, string Author, string Title)
        {
            string sqlString = "INSERT INTO posts (Id, Author, Title) VALUES (@id, @author, @title)";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sqlString, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@author", Author);
                command.Parameters.AddWithValue("@title", Title);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public bool DeletePost(int id)
        {
            string sqlString = "DELETE FROM posts WHERE id = @id ";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sqlString, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
    }
}

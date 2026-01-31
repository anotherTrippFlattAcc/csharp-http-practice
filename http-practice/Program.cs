using http_practice.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using http_practice.Dto;

namespace http_practice
{
    internal class Program
    {
        private static UserService _userService;
        private static PostService _postService;

        static async Task Main(string[] args)
        {
            _userService = new UserService();

            var users = await _userService.GetAllAsync();

            foreach (var user in users)
            {
                Console.WriteLine($"ID: {user.Id}");
                Console.WriteLine($"Username: {user.Username}");
                Console.WriteLine($"Email: {user.Email}");
            }
            
            _postService = new PostService();

            var posts = await _postService.GetAllAsync();
            
            foreach (var post in posts)
            {
                await _postService.DeletePostAsync(post.Id);
            }

            var newPost = new PostDto 
            {
                Title = "New post!", 
                Content = "New cool post." 
            };
            
            var createResponse = await _postService.CreatePostAsync(newPost);
            
            var editedPost = new PostDto 
            { 
                Title = "Edited post!", 
                Content = "Cool post." 
            };

            var editResponse = await _postService.EditPostAsync(createResponse.Id, editedPost);
            editResponse.EnsureSuccessStatusCode();
            
            posts = await _postService.GetAllAsync();
            
            foreach (var post in posts)
            {
                Console.WriteLine($"ID: {post.Id}");
                Console.WriteLine($"Title: {post.Title}");
                Console.WriteLine($"Content: {post.Content}");
            }
        }
    }
}

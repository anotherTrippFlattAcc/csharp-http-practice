using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using http_practice.Dto;
using http_practice.Infrastructure;

namespace http_practice.Services
{
    internal class PostService
    {
        private readonly HttpClient _http;

        public PostService()
        {
            _http = ApiClient.Instance;
        }
        
        public async Task<List<PostDto>> GetAllAsync()
        {
            try
            {
                return await _http.GetFromJsonAsync<List<PostDto>>("/api/posts");
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error HTTP request: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error get all posts: {ex.Message}");
                throw;
            }
        }

        public async Task<HttpResponseMessage> CreatePostAsync(PostDto post)
        {
            try
            {
                return await _http.PostAsJsonAsync<PostDto>("/api/posts", post);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error HTTP request: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating post: {ex.Message}");
                throw;
            }
        }
    }
}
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

        public async Task<PostDto> CreatePostAsync(PostDto post)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("/api/posts", post);
                response.EnsureSuccessStatusCode();
                
                return await response.Content.ReadFromJsonAsync<PostDto>();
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

        public async Task<HttpResponseMessage> EditPostAsync(int id, PostDto post)
        {
            try
            {
                return await _http.PutAsJsonAsync<PostDto>($"/api/posts/{id}", post);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error HTTP request: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error editing post: {ex.Message}");
                throw;
            }
        }

        public async Task<HttpResponseMessage> DeletePostAsync(int id)
        {
            try
            {
                return await _http.DeleteAsync($"/api/posts/{id}");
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
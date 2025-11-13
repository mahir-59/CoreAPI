using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.TagHelpers.Cache;
using System.Data;
using System.Data.SqlClient;

namespace NetCoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private string connectionString;
        public ItemsController(IConfiguration configuration, HttpClient httpClient)
        {
            _configuration = configuration;
            _httpClient = httpClient;
            connectionString = _configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet]
        [Route("GetItems")]
        public async Task GetItems()
        {
            try
            {
                using var connection = new SqlConnection(connectionString);
                var sql = "select * from items";
                var result = await connection.QueryAsync<object>(sql);
            }
            catch (Exception ex)
            {

            }
        }

        [HttpGet]
        [Route("GetThirdPartyApiData")]
        public async Task GetThirdPartyApiData()
        {
            try
            {
                var result = await _httpClient.GetStringAsync("https://jsonplaceholder.typicode.com/users");  
            }
            catch (Exception ex)
            {

            }
        }
    }
}

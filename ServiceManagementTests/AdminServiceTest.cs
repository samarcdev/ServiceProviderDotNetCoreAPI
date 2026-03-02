using APIServiceManagement.API.Extensions;
using APIServiceManagement.Application.DTOs.Responses;
using APIServiceManagement.Application.Interfaces.Services;
using APIServiceManagement.Domain.Entities;
using APIServiceManagement.Infrastructure.Data;
using APIServiceManagement.Infrastructure.Services;
using EntityFrameworkCoreMock;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Net;

namespace ServiceManagementTests
{
    
    public class AdminServiceTest
    {
        private readonly IAdminService _adminService;
        public AdminServiceTest()
        {

            var userInitialData = new List<User>() { };
            DbContextMock<AppDbContext> dbContextMock = new DbContextMock<AppDbContext>(
                new
                DbContextOptionsBuilder<AppDbContext>().Options
                );
            var dbContext = dbContextMock.Object;
            dbContextMock.CreateDbSetMock(temp => temp.Users, userInitialData);
            _adminService = new AdminService(dbContext);
        }

        [Fact]
        public async Task GetDashboardStatsAsync_AdminIdNull_ReturnsUnauthorized()
        {

            var result = await _adminService.GetDashboardStatsAsync(null);
            Assert.True(result.StatusCode ==HttpStatusCode.Unauthorized && result.Payload == null);
        }
        [Fact]
        public async Task GetDashboardStatsAsync_AdminNotFound_ReturnsNotFound()
        {

            Guid adminId = Guid.NewGuid();
            // Act
            var result = await _adminService.GetDashboardStatsAsync(adminId);

            // Assert
            Assert.Equal(result.StatusCode, HttpStatusCode.NotFound);
        }
        // when apply null , it should throw argumentNullException
    }
}

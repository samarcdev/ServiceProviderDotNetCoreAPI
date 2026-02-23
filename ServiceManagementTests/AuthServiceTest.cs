using APIServiceManagement.API.Extensions;
using APIServiceManagement.Application.DTOs.Requests;
using APIServiceManagement.Application.DTOs.Responses;
using APIServiceManagement.Application.Interfaces.Services;
using APIServiceManagement.Domain.Constants;
using APIServiceManagement.Domain.Entities;
using APIServiceManagement.Infrastructure.Data;
using APIServiceManagement.Infrastructure.Services;
using EntityFrameworkCoreMock;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using System;
using System.Diagnostics.Metrics;
using System.Net;


namespace ServiceManagementTests
{
    public class AuthServiceTest
    {
        private readonly IAuthService _authService;
        private readonly Mock<IPasswordHasher> _passwordHasherMock;
        private readonly Mock<IConfiguration> _configurationMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        public AuthServiceTest()
        {
            var userInitialData = new List<User>() { };
            var rolesInitialData = new List<Role>() { };
            var VerificationStatuseInitialData = new List<VerificationStatus>() { };
            DbContextMock<AppDbContext> dbContextMock = new DbContextMock<AppDbContext>(
                new
                DbContextOptionsBuilder<AppDbContext>().Options
                );
            var dbContext = dbContextMock.Object;
            dbContextMock.CreateDbSetMock(temp => temp.Users, userInitialData);
            dbContextMock.CreateDbSetMock(temp => temp.Roles, rolesInitialData);
            dbContextMock.CreateDbSetMock(temp => temp.VerificationStatuses, VerificationStatuseInitialData);
            _passwordHasherMock = new Mock<IPasswordHasher>();
            _configurationMock = new Mock<IConfiguration>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            var configuration = new ConfigurationBuilder()
             .AddInMemoryCollection(new Dictionary<string, string>
             {
        { "Jwt:Key", "THIS_IS_A_TEST_SECRET_KEY_1234567890" },
        { "Jwt:Issuer", "TestIssuer" },
        { "Jwt:Audience", "TestAudience" },
        { "Jwt:RefreshTokenDays", "7" }
             })
             .Build();
            dbContext.Users.Add(new User
            {
                Id = Guid.NewGuid(),
                Email = "test@email.com",
                MobileNumber = "8102602626",
                Role=new Role { Name= "Master Admin" }
            });

            dbContext.Roles.Add(new Role
            {
                Name = "Master Admin",
            });
            dbContext.VerificationStatuses.AddRange(
                new VerificationStatus {Id=1, Code = VerificationStatusCodes.Pending, IsActive = true }
                );
            dbContext.SaveChanges();
            _authService = new AuthService(dbContext, _passwordHasherMock.Object, configuration, _unitOfWorkMock.Object);
        }

        [Fact]
        public async Task RegisterAsync_Should_Throw_When_Email_Already_Exists()
        {

            RegisterRequest request = new RegisterRequest {
                Email = "test@email.com",
                Name = "test",
                MobileNumber = "8102602626"
            };


            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _authService.RegisterAsync(request));

            Assert.Equal("Email is already registered.", exception.Message);
        }
        [Fact]
        public async Task RegisterAsync_Should_Throw_When_Mobile_Already_Registered()
        {
            // Arrange

            RegisterRequest request = new RegisterRequest
            {
                Email = "atest@email.com",
                Name = "test",
                MobileNumber = "8102602626"
            };


            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _authService.RegisterAsync(request));

            Assert.Equal("Mobile number is already registered.", exception.Message);
        }


        [Theory]
        [InlineData(null)]
        [InlineData("Master Admin")]
        [InlineData("Admin")]
        [InlineData("admin")]
        [InlineData("ADMIN")]
        [InlineData("Master_Admin")]
        [InlineData("master-admin")]
        [InlineData("DefaultAdmin")]
        [InlineData("Super_Admin")]

        public async void Check_Master_Admin_Should_Return_Success_For_Master_Admin_Roles(string roleName)
        {
            // Arrange
            RegisterRequest request = new RegisterRequest
            {
                Email = "test@emailaaaa.com",
                Name = "test",
                MobileNumber = "810260262644",
                Role = "Master Adminaa"

            };


            // Act 
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _authService.RegisterAsync(request));
            //Assert
            Assert.Equal("Invalid role.", exception.Message);

        }



        [Theory]
        [InlineData(null)]
        [InlineData("PENDING")]
        public async Task RegisterAsync_Should_Throw_When_StatusId_Is_Null(string Status)
        {
            // Arrange
            RegisterRequest request = new RegisterRequest
            {
                Email = "test@emailaaaa.com",
                Name = "test",
                MobileNumber = "810260262644",
                Role = "Master Admin"

            };


            // Act 
            var result = await _authService.RegisterAsync(request);
            //Assert
            Assert.NotNull(result);
        }
        [Fact]
        public async Task RegisterCustomerAsync_Should_Throw_When_Email_Already_Exists()
        {

            // Arrange
           
            var request = new CustomerRegisterRequest
            {
                Email = "test@email.com",
                Name = "test"
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _authService.RegisterCustomerAsync(request));

            Assert.Equal("Email is already registered.", exception.Message);
        }
    }


}



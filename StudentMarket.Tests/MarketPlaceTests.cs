using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing;
using Moq;
using StudentMarket.Models;
using StudentMarket.Pages.Items;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace StudentMarket.Tests
{
    public class MarketPlaceTests
    {

        public static Mock<UserManager<TUser>> MockUserManager<TUser>() where TUser : class
        {
            var store = new Mock<IUserStore<TUser>>();
            return new Mock<UserManager<TUser>>(store.Object, null, null, null, null, null, null, null, null);
        }

        [Fact]
        public async Task Details_ReturnsNotFound_WhenIdIsNull()
        {
            var context = DbUtils.GetInMemoryDbContext("Details_NullId_Db");
            var userStore = new Mock<IUserStore<ApplicationUser>>();
            var userManager = new Mock<UserManager<ApplicationUser>>(userStore.Object, null, null, null, null, null, null, null, null);

            var pageModel = new DetailsModel(context, userManager.Object);

            var result = await pageModel.OnGetAsync(null);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Details_ReturnsNotFound_WhenItemDoesNotExist()
        {
            var context = DbUtils.GetInMemoryDbContext("Details_NoItem_Db");
            var userStore = new Mock<IUserStore<ApplicationUser>>();
            var userManager = new Mock<UserManager<ApplicationUser>>(userStore.Object, null, null, null, null, null, null, null, null);

            var pageModel = new DetailsModel(context, userManager.Object);

            var result = await pageModel.OnGetAsync(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Details_ReturnsPage_WhenItemExists()
        {
            var context = DbUtils.GetInMemoryDbContext("Details_Success_Db");

            var userStore = new Mock<IUserStore<ApplicationUser>>();
            var userManager = new Mock<UserManager<ApplicationUser>>(userStore.Object, null, null, null, null, null, null, null, null);

            var pageModel = new DetailsModel(context, userManager.Object);

            var httpContext = new DefaultHttpContext();

            //logged-in user - new ClaimsIdentity("TestAuthType")
            httpContext.User = new ClaimsPrincipal(new ClaimsIdentity());

            pageModel.PageContext = new PageContext(new ActionContext
            {
                HttpContext = httpContext,
                RouteData = new RouteData(),
                ActionDescriptor = new PageActionDescriptor()
            });

            var result = await pageModel.OnGetAsync(1);

            Assert.IsType<PageResult>(result);
            Assert.NotNull(pageModel.Item);
            Assert.Equal("Laptop", pageModel.Item.Title);
        }

        [Fact]
        public async Task Index_ReturnsFilteredItems_WhenSearchStringProvided()
        {
            var context = DbUtils.GetInMemoryDbContext("Index_Search_Db");
            var pageModel = new IndexModel(context);

            pageModel.SearchString = "Book";

            await pageModel.OnGetAsync();

            Assert.Single(pageModel.Items);
            Assert.Equal("Book", pageModel.Items[0].Title);
        }

        [Fact]
        public async Task Create_ReturnsPage_WhenModelIsInvalid()
        {
            var context = DbUtils.GetInMemoryDbContext("Create_Validation_Db");

            var userStore = new Mock<IUserStore<ApplicationUser>>();
            var userManager = new Mock<UserManager<ApplicationUser>>(userStore.Object, null, null, null, null, null, null, null, null);

            var pageModel = new CreateModel(context, userManager.Object);

            pageModel.ModelState.AddModelError("Item.Title", "Required");

            pageModel.Item = new Item();

            var result = await pageModel.OnPostAsync();

            Assert.IsType<PageResult>(result);
        }

    }
}

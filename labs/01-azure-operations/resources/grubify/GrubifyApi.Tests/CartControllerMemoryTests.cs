using GrubifyApi.Controllers;
using GrubifyApi.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace GrubifyApi.Tests;

public class CartControllerMemoryTests
{
    // Regression test for the ca-food-api HTTP 500 incident (alert-food-http-5xx, 2026-12-15):
    // every POST /api/cart/{userId}/items retained a 10 MB buffer in a static list, so after a
    // bounded number of adds every further add threw System.OutOfMemoryException.
    // 200 adds mirrors scripts/verify-cart-resilience.sh and the observed incident traffic.
    private const int CartAdds = 200;

    [Fact]
    public void AddItemToCart_RepeatedAdds_DoNotExhaustMemory()
    {
        var controller = new CartController();
        var userId = $"regression-{Guid.NewGuid():N}";

        for (var i = 0; i < CartAdds; i++)
        {
            var result = controller.AddItemToCart(userId, new AddCartItemRequest
            {
                FoodItemId = (i % 15) + 1,
                Quantity = 1
            });

            Assert.IsType<OkObjectResult>(result.Result);
        }

        var cart = Assert.IsType<Cart>(Assert.IsType<OkObjectResult>(controller.GetCart(userId).Result).Value);
        Assert.Equal(15, cart.Items.Count);
        Assert.Equal(CartAdds, cart.Items.Sum(item => item.Quantity));
    }
}

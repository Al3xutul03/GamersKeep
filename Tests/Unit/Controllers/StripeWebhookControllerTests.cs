using Application.Controllers;
using BusinessLogic.Services.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using System.Reflection;
using System.Text;

namespace Tests.Unit.Controllers;

[TestClass]
[TestCategory("Unit")]
public class StripeWebhookControllerTests
{
    [TestMethod]
    public void StripeWebhookController_AllowsAnonymousAndIgnoresAntiForgery()
    {
        var type = typeof(StripeWebhookController);
        Assert.IsNotNull(type.GetCustomAttribute<AllowAnonymousAttribute>());
        Assert.IsNotNull(type.GetCustomAttribute<IgnoreAntiforgeryTokenAttribute>());
    }

    [TestMethod]
    public async Task Handle_InvalidSignature_Returns400BadRequest()
    {
        var webhookService = Substitute.For<IStripeWebhookService>();
        webhookService.HandleWebhookEventAsync("{}", "bad_sig")
            .Returns(new WebhookHandlingResult(WebhookResultStatus.InvalidSignature, "Bad signature"));

        var controller = CreateController(webhookService, "{}", "bad_sig");

        var result = await controller.Handle();

        Assert.IsInstanceOfType<BadRequestObjectResult>(result);
    }

    [TestMethod]
    public async Task Handle_ProcessingError_Returns500InternalServerError()
    {
        var webhookService = Substitute.For<IStripeWebhookService>();
        webhookService.HandleWebhookEventAsync("{\"id\":\"evt_1\"}", "sig")
            .Returns(new WebhookHandlingResult(WebhookResultStatus.Error, "Unexpected failure"));

        var controller = CreateController(webhookService, "{\"id\":\"evt_1\"}", "sig");

        var result = await controller.Handle() as ObjectResult;

        Assert.IsNotNull(result);
        Assert.AreEqual(StatusCodes.Status500InternalServerError, result!.StatusCode);
    }

    [TestMethod]
    [DataRow(WebhookResultStatus.Success)]
    [DataRow(WebhookResultStatus.AlreadyProcessed)]
    [DataRow(WebhookResultStatus.IgnoredEvent)]
    public async Task Handle_ValidOrIdempotentEvent_Returns200Ok(WebhookResultStatus status)
    {
        const string payload = "{\"id\":\"evt_ok\"}";
        var webhookService = Substitute.For<IStripeWebhookService>();
        webhookService.HandleWebhookEventAsync(payload, "t=1,v1=abc")
            .Returns(new WebhookHandlingResult(status, "Handled"));

        var controller = CreateController(webhookService, payload, "t=1,v1=abc");

        var result = await controller.Handle();

        Assert.IsInstanceOfType<OkObjectResult>(result);
        await webhookService.Received(1).HandleWebhookEventAsync(payload, "t=1,v1=abc");
    }

    private static StripeWebhookController CreateController(
        IStripeWebhookService webhookService,
        string body,
        string? signature)
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(body));
        if (signature != null)
        {
            httpContext.Request.Headers["Stripe-Signature"] = signature;
        }

        return new StripeWebhookController(webhookService, NullLogger<StripeWebhookController>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };
    }
}

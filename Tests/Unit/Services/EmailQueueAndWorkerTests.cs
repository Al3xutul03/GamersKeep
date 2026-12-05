using BusinessLogic.Models.Email;
using BusinessLogic.Services;
using BusinessLogic.Services.Abstractions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;

namespace Tests.Unit.Services;

[TestClass]
[TestCategory("Unit")]
public class EmailQueueAndWorkerTests
{
    [TestMethod]
    public async Task EmailQueue_PreservesFifoOrder_AndRejectsNull()
    {
        var queue = new EmailQueue();
        var msg1 = new EmailMessage("a@test.com", "A", "First", "<p>1</p>");
        var msg2 = new EmailMessage("b@test.com", "B", "Second", "<p>2</p>");

        await Assert.ThrowsExactlyAsync<ArgumentNullException>(async () => await queue.EnqueueAsync(null!));

        await queue.EnqueueAsync(msg1);
        await queue.EnqueueAsync(msg2);

        var out1 = await queue.DequeueAsync(CancellationToken.None);
        var out2 = await queue.DequeueAsync(CancellationToken.None);

        Assert.AreEqual("First", out1.Subject);
        Assert.AreEqual("Second", out2.Subject);
    }

    [TestMethod]
    public async Task EmailDispatchWorker_DispatchesQueuedEmails_AndContinuesAfterSenderFailure()
    {
        var queue = new EmailQueue();
        var sender = Substitute.For<IEmailSender>();

        var secondDelivered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var callCount = 0;

        sender.SendEmailAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>())
            .Returns(callInfo =>
            {
                var msg = callInfo.Arg<EmailMessage>();
                if (Interlocked.Increment(ref callCount) == 1)
                {
                    throw new InvalidOperationException("Simulated SMTP timeout");
                }

                if (msg.Subject == "Second")
                {
                    secondDelivered.TrySetResult();
                }

                return Task.CompletedTask;
            });

        var worker = new EmailDispatchWorker(queue, sender, NullLogger<EmailDispatchWorker>.Instance);

        await queue.EnqueueAsync(new EmailMessage("fail@test.com", "Fail", "First", "<p>1</p>"));
        await queue.EnqueueAsync(new EmailMessage("ok@test.com", "Ok", "Second", "<p>2</p>"));

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await worker.StartAsync(cts.Token);

        var completed = await Task.WhenAny(secondDelivered.Task, Task.Delay(TimeSpan.FromSeconds(3)));
        await worker.StopAsync(CancellationToken.None);

        Assert.AreSame(secondDelivered.Task, completed, "Worker should survive the first failure and deliver the second email.");
        await sender.Received(2).SendEmailAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>());
    }
}

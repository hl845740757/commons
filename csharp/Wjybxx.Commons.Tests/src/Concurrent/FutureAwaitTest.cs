#region LICENSE

// Copyright 2023-2024 wjybxx(845740757@qq.com)
// 
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

#endregion

using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using Wjybxx.Commons.Concurrent;
using Wjybxx.Disruptor;

namespace Commons.Tests.Concurrent;

public class FutureAwaitTest
{
    private static readonly IEventLoop globalEventLoop = new DisruptorEventLoopBuilder<AgentEvent>()
    {
        ThreadFactory = new DefaultThreadFactory("Scheduler", true),
        EventSequencer = new RingBufferEventSequencer<AgentEvent>.Builder(AgentEvent.FACTORY)
            .Build()
    }.Build();
    private static readonly IExecutor executor = ImmediateExecutor.Inst;

    [Test]
    public void TestFutureAwaitable() {
        int v = CountAsync().Get();
        Console.WriteLine("TestFutureAwaitable: " + v);
    }

    /// <summary>
    /// 不启用<see cref="TaskOptions.STAGE_TRY_INLINE"/>，强制回调通过Executor调度；
    /// 用于覆盖ValuePromise以自身作为ITask提交给Executor的分支。
    /// </summary>
    [Test]
    public async Task TestValueFutureAwaitOnExecutor() {
        {
            ValueFuture<int> future = globalEventLoop.ScheduleFunc(() => 1, TimeSpan.FromMilliseconds(100));
            int r = await future.GetAwaitable(globalEventLoop);
            Assert.AreEqual(1, r);
            Assert.IsTrue(globalEventLoop.InEventLoop(), "1. globalEventLoop.InEventLoop() == false");
        }
        {
            ValueFuture future = globalEventLoop.ScheduleAction(() => { }, TimeSpan.FromMilliseconds(100));
            await future.GetAwaitable(globalEventLoop);
            Assert.IsTrue(globalEventLoop.InEventLoop(), "2. globalEventLoop.InEventLoop() == false");
        }
    }

    /// <summary>
    /// 已完成(结果已持久化)的ValueFuture绑定executor时，回调应提交给executor执行，而不是抛异常
    /// </summary>
    [Test]
    public void TestAwaitMemorizedValueFutureOnExecutor() {
        Assert.IsFalse(globalEventLoop.InEventLoop(), "precondition: 当前线程不能是目标eventLoop");

        // 工厂方法创建
        Assert.AreEqual(5, AwaitOnEventLoop(ValueFuture<int>.FromResult(5)).Get());
        // 同步完成的async方法
        Assert.AreEqual(1, AwaitOnEventLoop(SyncCompletedAsync()).Get());
        // 非泛型版本
        AwaitOnEventLoop(ValueFuture.FromResult()).Await();
        // Awaitable2
        TaskResult<int> result = AwaitOnEventLoop2(ValueFuture<int>.FromResult(7)).Get();
        Assert.AreEqual(7, result.Result);

        // 失败：异常应原样传播，而不是被InvalidOperationException掩盖
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
            AwaitOnEventLoop(ValueFuture<int>.FromException(new InvalidOperationException("boom"))).Get());
        Assert.AreEqual("boom", ex.Message);
    }

    private static async IFuture<int> AwaitOnEventLoop(ValueFuture<int> future) {
        Assert.IsTrue(future.IsMemorized, "precondition: future must be memorized");
        int r = await future.GetAwaitable(globalEventLoop);
        Assert.IsTrue(globalEventLoop.InEventLoop(), "continuation should run in target eventLoop");
        return r;
    }

    private static async IFuture<TaskResult<int>> AwaitOnEventLoop2(ValueFuture<int> future) {
        TaskResult<int> result = await future.GetAwaitable2(globalEventLoop);
        Assert.IsTrue(globalEventLoop.InEventLoop(), "continuation should run in target eventLoop");
        return result;
    }

    private static async IFuture AwaitOnEventLoop(ValueFuture future) {
        Assert.IsTrue(future.IsMemorized, "precondition: future must be memorized");
        await future.GetAwaitable(globalEventLoop);
        Assert.IsTrue(globalEventLoop.InEventLoop(), "continuation should run in target eventLoop");
    }

    /// <summary>
    /// 同步完成的async方法 -- 返回的ValueFuture结果已持久化
    /// </summary>
#pragma warning disable CS1998 // 故意不含await
    private static async ValueFuture<int> SyncCompletedAsync() {
        return 1;
    }
#pragma warning restore CS1998

    private static async IFuture<int> CountAsync() {
        IFuture<int> future = ExecutorUtil.SubmitFunc(executor, () => 1).AsFuture();
        Assert.IsFalse(globalEventLoop.InEventLoop(), "0. before globalEventLoop.InEventLoop() == true");

        await future.GetAwaitable(globalEventLoop);
        Assert.IsTrue(globalEventLoop.InEventLoop(), "1. globalEventLoop.InEventLoop() == false");

        await future.GetAwaitable(globalEventLoop, TaskOptions.STAGE_TRY_INLINE);
        Assert.IsTrue(globalEventLoop.InEventLoop(), "2. globalEventLoop.InEventLoop() == false");

        return await future;
    }

    [Test]
    public void TestTaskAwaitable() {
        Console.WriteLine("TestTaskAwaitable: " + CountAsync2().Result);
    }

    private static async Task<int> CountAsync2() {
        Task<int> future = Task.Run(() => 1, CancellationToken.None);
        future.Wait();
        Assert.IsFalse(globalEventLoop.InEventLoop(), "0. before globalEventLoop.InEventLoop() == true");

        await future.GetAwaitable(globalEventLoop);
        Assert.IsTrue(globalEventLoop.InEventLoop(), "1. globalEventLoop.InEventLoop() == false");

        await future.GetAwaitable(globalEventLoop, TaskOptions.STAGE_TRY_INLINE);
        Assert.IsTrue(globalEventLoop.InEventLoop(), "2. globalEventLoop.InEventLoop() == false");

        return await future;
    }

    [Test]
    public void TestExecutorAwait() {
        AwaitExecutor();
    }

    private async void AwaitExecutor() {
        Assert.IsFalse(globalEventLoop.InEventLoop(), "before globalEventLoop.InEventLoop()");
        await globalEventLoop;
        Assert.IsTrue(globalEventLoop.InEventLoop(), "after globalEventLoop.InEventLoop()");
    }

    [Test]
    public async Task TestSuppressCancellation() {
        {
            ValueFuture future = globalEventLoop.ScheduleAction(() => throw new OperationCanceledException(),
                TimeSpan.FromSeconds(1));
            TaskResult result = await future.GetAwaitable2(globalEventLoop,
                TaskOptions.SUPPRESS_CANCELLATION_THROW | TaskOptions.STAGE_TRY_INLINE);
            Assert.IsTrue(result.IsCancelled);
        }
        {
            ValueFuture<string> future2 = globalEventLoop.ScheduleFunc<string>(() => throw new OperationCanceledException(),
                TimeSpan.FromSeconds(1));
            TaskResult<string> result2 = await future2.GetAwaitable2(globalEventLoop,
                TaskOptions.SUPPRESS_CANCELLATION_THROW | TaskOptions.STAGE_TRY_INLINE);
            Assert.IsTrue(result2.IsCancelled);
        }
    }

    [Test]
    public async Task TestSuppressError() {
        {
            ValueFuture future = globalEventLoop.ScheduleAction(() => throw new Exception(),
                TimeSpan.FromSeconds(1));
            TaskResult result = await future.GetAwaitable2(globalEventLoop,
                TaskOptions.SUPPRESS_ERROR_THROW | TaskOptions.STAGE_TRY_INLINE);
            Assert.IsTrue(result.IsFailed);
        }
        {
            ValueFuture<string> future2 = globalEventLoop.ScheduleFunc<string>(() => throw new Exception(),
                TimeSpan.FromSeconds(1));
            TaskResult<string> result2 = await future2.GetAwaitable2(globalEventLoop,
                TaskOptions.SUPPRESS_ERROR_THROW | TaskOptions.STAGE_TRY_INLINE);
            Assert.IsTrue(result2.IsFailed);
        }
    }

    /// <summary>
    /// 测试<see cref="FutureAwaitable2"/>对异常抛出的压制
    /// </summary>
    [Test]
    public async Task TestFutureSuppressThrow() {
        {
            IFuture future = globalEventLoop.ScheduleAction(() => throw new OperationCanceledException(),
                TimeSpan.FromSeconds(1)).AsFuture();
            TaskResult result = await future.GetAwaitable2(globalEventLoop,
                TaskOptions.SUPPRESS_CANCELLATION_THROW | TaskOptions.STAGE_TRY_INLINE);
            Assert.IsTrue(result.IsCancelled);
        }
        {
            IFuture<string> future2 = globalEventLoop.ScheduleFunc<string>(() => throw new Exception(),
                TimeSpan.FromSeconds(1)).AsFuture();
            TaskResult<string> result2 = await future2.GetAwaitable2(globalEventLoop,
                TaskOptions.SUPPRESS_ERROR_THROW | TaskOptions.STAGE_TRY_INLINE);
            Assert.IsTrue(result2.IsFailed);
        }
        // 不指定executor的快捷方法
        {
            IFuture<int> future3 = globalEventLoop.ScheduleFunc(() => 1, TimeSpan.FromMilliseconds(100)).AsFuture();
            TaskResult<int> result3 = await future3.GetAwaitable2(TaskOptions.SUPPRESS_ALL_THROW);
            Assert.IsTrue(result3.IsSucceeded);
            Assert.AreEqual(1, result3.Result);
        }
    }
}
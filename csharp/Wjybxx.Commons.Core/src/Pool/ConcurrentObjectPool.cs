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
using System.Text;
using Wjybxx.Commons.Attributes;

namespace Wjybxx.Commons.Pool
{
/// <summary>
/// 提供全局常量支持
/// </summary>
public abstract class ConcurrentObjectPool
{
    private static readonly int SBP_MAX_CAPACITY = EnvironmentUtil.GetIntVar("Wjybxx.Commons.Pool.SharedStringBuilderPool.MaxCapacity", 64 * 1024);
    private static readonly int SBP_POOL_SIZE = EnvironmentUtil.GetIntVar("Wjybxx.Commons.Pool.SharedStringBuilderPool.PoolSize", 64);

    /** 默认的全局StringBuilderPool */
    public static readonly ConcurrentObjectPool<StringBuilder> SharedStringBuilderPool =
        new(() => new StringBuilder(1024), builder => builder.Clear(), SBP_POOL_SIZE);

    /// <summary>
    /// 提供统一API清理对象池
    /// </summary>
    public abstract void Clear();
}

/// <summary>
/// 高性能固定大小对象池
/// (未鉴定归属，可归还外部对象，适用简单场景)
/// </summary>
/// <typeparam name="T"></typeparam>
[ThreadSafe]
public class ConcurrentObjectPool<T> : ConcurrentObjectPool, IObjectPool<T> where T : class
{
    private readonly Func<T> _factory;
    private readonly Action<T> _cleaner;
    private readonly Action<T>? _destroyer;
    private readonly Action<T>? _activator;
    private readonly MpmcObjectBucket<T> _freeObjects;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="factory">创建方法</param>
    /// <param name="cleaner">重置方法</param>
    /// <param name="poolSize">池大小；0表示不缓存对象</param>
    public ConcurrentObjectPool(Func<T> factory, Action<T> cleaner, int poolSize = 64)
        : this(factory, cleaner, destroyer: null, poolSize) {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="factory">创建方法</param>
    /// <param name="cleaner">重置方法</param>
    /// <param name="destroyer">销毁方法</param>
    /// <param name="poolSize">池大小；0表示不缓存对象</param>
    public ConcurrentObjectPool(Func<T> factory, Action<T> cleaner, Action<T>? destroyer, int poolSize = 64) {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _cleaner = cleaner ?? throw new ArgumentNullException(nameof(cleaner));
        _destroyer = destroyer;
        _freeObjects = new MpmcObjectBucket<T>(poolSize);
    }

    /// <summary>
    /// 对象工厂
    /// </summary>
    public Func<T> Factory {
        get => _factory;
        init => _factory = value ?? throw new ArgumentNullException(nameof(value));
    }
    /// <summary>
    /// 对象清理器
    /// </summary>
    public Action<T> Cleaner {
        get => _cleaner;
        init => _cleaner = value ?? throw new ArgumentNullException(nameof(value));
    }
    /// <summary>
    /// 对象销毁器
    /// </summary>
    public Action<T>? Destroyer {
        get => _destroyer;
        init => _destroyer = value;
    }
    /// <summary>
    /// 对象激活器
    /// </summary>
    public Action<T>? Activator {
        get => _activator;
        init => _activator = value;
    }
    /// <summary>
    /// 对象池大小
    /// </summary>
    public int PoolSize => _freeObjects.Length;

    /// <summary>
    /// 可用对象数
    /// (注意：这只是一个估值，通常仅用于debug和测试用例)
    /// </summary>
    /// <returns></returns>
    public int AvailableCount() => _freeObjects.Count;

    public T Acquire() {
        if (!_freeObjects.Poll(out T result)) {
            result = _factory.Invoke();
        }
        _activator?.Invoke(result);
        return result;
    }

    public void Release(T obj) {
        if (obj == null) throw new ArgumentNullException(nameof(obj));
        _cleaner.Invoke(obj);
        if (_freeObjects.Offer(obj)) {
            return;
        }
        _destroyer?.Invoke(obj);
    }

    public override void Clear() {
        while (_freeObjects.Poll(out T obj)) {
            _destroyer?.Invoke(obj);
        }
    }
}
}
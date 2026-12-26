#region LICENSE

// Copyright 2025 wjybxx(845740757@qq.com)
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

namespace Wjybxx.BTree
{
/// <summary>
/// 轻量行为接口（用户自行处理）
///
/// 注：该抽象的目的在于减少行为节点的开销 —— Task实现条件的成本较高，包含大量的状态维护。
/// </summary>
/// <typeparam name="T"></typeparam>
public interface IAction<in T>
{
    /// <summary>
    /// 执行效果
    /// </summary>
    /// <returns>错误码</returns>
    int Execute(T blackboard);
}
}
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

namespace System.Runtime.CompilerServices
{
#if UNITY_2021_3_OR_NEWER
/// <summary>
/// 用于让 C# 9 的 init-only setter 在 Unity 里通过编译
/// 参考：https://docs.unity3d.com/cn/6000.0/Manual/csharp-compiler.html
/// </summary>
public static class IsExternalInit { }
#endif
}
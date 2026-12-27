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

using NUnit.Framework;
using Wjybxx.Commons;

namespace Commons.Tests.Core;

public class ArrayUtilTest
{
    [Test]
    public void MoveToTest() {
        {
            string[] array = new[] { "A", "B", "C", "D", "E" };
            ArrayUtil.MoveTo(array, 3, 1);
            Assert.IsTrue(ArrayUtil.Equals(array, new[] { "A", "D", "B", "C", "E" }));
        }
        {
            string[] array = new[] { "A", "B", "C", "D", "E" };
            ArrayUtil.MoveTo(array, 1, 3);
            Assert.IsTrue(ArrayUtil.Equals(array, new[] { "A", "C", "D", "B", "E" }));
        }
    }

    /// <summary>
    /// 回归测试：Clear2的四种区间模式清理的元素
    /// </summary>
    [Test]
    public void Clear2Test() {
        // Closed [1, 5]
        Assert.IsTrue(ArrayUtil.Equals(Clear2(RangeMode.Closed, 1, 5), new[] { 1, 0, 0, 0, 0, 0, 7, 8, 9, 10 }));
        // Open (1, 5)
        Assert.IsTrue(ArrayUtil.Equals(Clear2(RangeMode.Open, 1, 5), new[] { 1, 2, 0, 0, 0, 6, 7, 8, 9, 10 }));
        // LeftClosed [1, 5)
        Assert.IsTrue(ArrayUtil.Equals(Clear2(RangeMode.LeftClosed, 1, 5), new[] { 1, 0, 0, 0, 0, 6, 7, 8, 9, 10 }));
        // LeftOpen (1, 5]
        Assert.IsTrue(ArrayUtil.Equals(Clear2(RangeMode.LeftOpen, 1, 5), new[] { 1, 2, 0, 0, 0, 0, 7, 8, 9, 10 }));
    }

    /// <summary>
    /// 区间覆盖到数组边界、空区间与逆向区间
    /// </summary>
    [Test]
    public void Clear2BoundaryTest() {
        int[] unchanged = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        // 整个数组
        Assert.IsTrue(ArrayUtil.Equals(Clear2(RangeMode.Closed, 0, 9), new int[10]));
        Assert.IsTrue(ArrayUtil.Equals(Clear2(RangeMode.LeftClosed, 0, 10), new int[10]));
        // 去掉首尾元素
        Assert.IsTrue(ArrayUtil.Equals(Clear2(RangeMode.Open, 0, 9), new[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 10 }));
        Assert.IsTrue(ArrayUtil.Equals(Clear2(RangeMode.LeftOpen, 0, 9), new[] { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0 }));
        // 末尾元素
        Assert.IsTrue(ArrayUtil.Equals(Clear2(RangeMode.Closed, 9, 9), new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 }));
        Assert.IsTrue(ArrayUtil.Equals(Clear2(RangeMode.LeftOpen, 8, 9), new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 }));
        // 空区间不清理任何元素
        Assert.IsTrue(ArrayUtil.Equals(Clear2(RangeMode.Open, 3, 3), unchanged));
        Assert.IsTrue(ArrayUtil.Equals(Clear2(RangeMode.Open, 2, 3), unchanged));
        Assert.IsTrue(ArrayUtil.Equals(Clear2(RangeMode.LeftClosed, 3, 3), unchanged));
        // 仅一个元素
        Assert.IsTrue(ArrayUtil.Equals(Clear2(RangeMode.Closed, 3, 3), new[] { 1, 2, 3, 0, 5, 6, 7, 8, 9, 10 }));
        Assert.IsTrue(ArrayUtil.Equals(Clear2(RangeMode.LeftOpen, 2, 3), new[] { 1, 2, 3, 0, 5, 6, 7, 8, 9, 10 }));
        // 逆向区间抛异常
        Assert.Throws<IndexOutOfRangeException>(() => ArrayUtil.Clear2(new int[10], 5, 2, RangeMode.Open));
        Assert.Throws<IndexOutOfRangeException>(() => ArrayUtil.Clear2(new int[10], 5, 2, RangeMode.LeftClosed));
        // 非法mode
        Assert.Throws<ArgumentOutOfRangeException>(() => ArrayUtil.Clear2(new int[10], 0, 1, (RangeMode)4));
    }

    private static int[] Clear2(RangeMode mode, int start, int end) {
        int[] array = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        ArrayUtil.Clear2(array, start, end, mode);
        return array;
    }
}